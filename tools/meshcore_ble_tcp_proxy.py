#!/usr/bin/env python3
"""MeshCore BLE Nordic UART to TCP companion proxy.

MeshCore BLE companion mode uses raw command payloads over Nordic UART. This
proxy exposes a serial-style TCP stream for MeshPDA-CE:

  app -> TCP:  < uint16 length payload
  BLE -> app:  > uint16 length payload

It keeps the PDA/app side transport identical to the USB companion framing while
the PC handles the BLE-specific raw GATT details.
"""

import argparse
import asyncio
import socket
import struct
import sys
import time

from bleak import BleakClient, BleakScanner


UART_SERVICE = "6e400001-b5a3-f393-e0a9-e50e24dcca9e"
UART_RX = "6e400002-b5a3-f393-e0a9-e50e24dcca9e"
UART_TX = "6e400003-b5a3-f393-e0a9-e50e24dcca9e"


def log(message):
    print(time.strftime("%H:%M:%S") + " " + message, flush=True)


async def find_device(args):
    if args.address:
        log("using BLE address " + args.address)
        return args.address
    log("scanning for MeshCore BLE UART")
    devices = await BleakScanner.discover(timeout=args.scan_timeout, return_adv=True)
    visible = []
    for address, (device, adv) in devices.items():
        name = device.name or adv.local_name or ""
        uuids = [u.lower() for u in (adv.service_uuids or [])]
        if name or uuids:
            visible.append(address + " " + (name or "(no name)") + " rssi=" + str(getattr(adv, "rssi", "?")))
        if args.name.lower() in name.lower() or UART_SERVICE in uuids:
            log("found " + address + " " + name)
            return address
    if visible:
        log("BLE visible devices: " + " ; ".join(visible[:8]))
        if len(visible) > 8:
            log("BLE visible devices truncated; total=" + str(len(visible)))
    else:
        log("BLE visible devices: none")
    if args.fallback_address:
        log("scan did not find MeshCore; trying paired/fallback address " + args.fallback_address)
        return args.fallback_address
    raise RuntimeError("MeshCore BLE UART device not found. Wake the MeshCore device, select BLE/mobile companion mode, disconnect the phone/other proxy, then run Detect again.")


async def read_tcp_frame(reader):
    while True:
        prefix = await reader.readexactly(1)
        if prefix in (b"<", b">"):
            break
        log("tcp skipped byte " + prefix.hex())
    size = struct.unpack("<H", await reader.readexactly(2))[0]
    return await reader.readexactly(size)


def tcp_frame(payload, prefix=b">"):
    return prefix + struct.pack("<H", len(payload)) + payload


class Proxy:
    def __init__(self, args, client):
        self.args = args
        self.client = client
        self.writer = None
        self.monitor_writers = []

    async def _send_to_writer(self, writer, frame):
        try:
            writer.write(frame)
            await writer.drain()
            return True
        except Exception:
            return False

    async def _broadcast_monitor_frame(self, frame):
        if not self.monitor_writers:
            return
        live = []
        for writer in self.monitor_writers:
            if await self._send_to_writer(writer, frame):
                live.append(writer)
        self.monitor_writers = live

    async def write_uart(self, payload):
        if not self.client.is_connected:
            raise RuntimeError("BLE GATT is not connected")
        try:
            await self.client.write_gatt_char(UART_RX, payload, response=self.args.write_with_response)
            return
        except Exception as first:
            fallback_response = not self.args.write_with_response
            log("BLE write failed (" + str(first) + "); retrying response=" + str(fallback_response))
            await self.client.write_gatt_char(UART_RX, payload, response=fallback_response)

    async def notify(self, _sender, data):
        frame = tcp_frame(bytes(data))
        if self.writer is not None:
            ok = await self._send_to_writer(self.writer, frame)
            if not ok:
                self.writer = None
        await self._broadcast_monitor_frame(frame)
        if self.args.verbose:
            log("ble->tcp " + str(len(data)) + " bytes monitors=" + str(len(self.monitor_writers)))

    async def handle_client(self, reader, writer):
        peer = writer.get_extra_info("peername")
        log("client connected " + str(peer))
        self.writer = writer
        try:
            while True:
                payload = await read_tcp_frame(reader)
                await self._broadcast_monitor_frame(tcp_frame(payload, b"<"))
                await self.write_uart(payload)
                if self.args.verbose:
                    log("tcp->ble " + str(len(payload)) + " bytes")
        except asyncio.IncompleteReadError:
            pass
        except Exception as exc:
            log("client stopped " + str(exc))
        finally:
            if self.writer is writer:
                self.writer = None
            writer.close()
            try:
                await writer.wait_closed()
            except Exception:
                pass
            log("client disconnected")

    async def handle_monitor_client(self, reader, writer):
        peer = writer.get_extra_info("peername")
        log("monitor connected " + str(peer))
        self.monitor_writers.append(writer)
        try:
            while True:
                data = await reader.read(256)
                if not data:
                    break
                log("monitor write ignored " + str(len(data)) + " bytes")
        except Exception as exc:
            log("monitor stopped " + str(exc))
        finally:
            if writer in self.monitor_writers:
                self.monitor_writers.remove(writer)
            writer.close()
            try:
                await writer.wait_closed()
            except Exception:
                pass
            log("monitor disconnected")


async def run(args):
    client = None
    last_error = None
    for attempt in range(1, args.retries + 1):
        try:
            address = await find_device(args)
            log("connecting BLE attempt " + str(attempt) + "/" + str(args.retries) + " " + address)
            client = BleakClient(address, timeout=args.timeout)
            await client.connect()
            break
        except Exception as exc:
            last_error = exc
            log("BLE connect failed: " + str(exc))
            if attempt < args.retries:
                log("retrying; wake the MeshCore device or reopen its BLE/mobile mode")
                await asyncio.sleep(args.retry_delay)
    if client is None or not client.is_connected:
        raise RuntimeError("MeshCore BLE UART device not reachable. Make sure the device is awake, paired, and in BLE/mobile companion mode. Last error: " + str(last_error))

    try:
        log("BLE connected " + address)
        proxy = Proxy(args, client)
        await client.start_notify(UART_TX, proxy.notify)
        server = await asyncio.start_server(proxy.handle_client, args.listen, args.port)
        log("listening on " + args.listen + ":" + str(args.port))
        monitor_server = None
        if args.monitor_port:
            monitor_server = await asyncio.start_server(proxy.handle_monitor_client, args.listen, args.monitor_port)
            log("monitor listening on " + args.listen + ":" + str(args.monitor_port))
        async with server:
            if monitor_server is not None:
                async with monitor_server:
                    await asyncio.gather(server.serve_forever(), monitor_server.serve_forever())
            else:
                await server.serve_forever()
    finally:
        try:
            if client is not None and client.is_connected:
                await client.disconnect()
        except Exception:
            pass


def main():
    parser = argparse.ArgumentParser(description="MeshCore BLE UART to TCP companion proxy")
    parser.add_argument("--address", default="", help="Optional BLE address of your own device; otherwise scan by name")
    parser.add_argument("--fallback-address", default="", help="Known paired MeshCore BLE address to try when scan is quiet")
    parser.add_argument("--name", default="MeshCore", help="Name fragment for scan fallback")
    parser.add_argument("--listen", default="127.0.0.1")
    parser.add_argument("--port", type=int, default=4404)
    parser.add_argument("--monitor-port", type=int, default=0, help="Optional read-only TCP monitor port")
    parser.add_argument("--scan-timeout", type=float, default=8)
    parser.add_argument("--timeout", type=float, default=15)
    parser.add_argument("--retries", type=int, default=3)
    parser.add_argument("--retry-delay", type=float, default=3)
    parser.add_argument("--write-with-response", action="store_true", help="Use BLE writes with response first")
    parser.add_argument("--verbose", action="store_true")
    args = parser.parse_args()
    try:
        asyncio.run(run(args))
    except Exception as exc:
        log("ERROR: " + str(exc))
        sys.exit(1)


if __name__ == "__main__":
    main()
