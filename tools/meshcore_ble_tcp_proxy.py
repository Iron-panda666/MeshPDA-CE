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
import time

from bleak import BleakClient, BleakScanner


UART_SERVICE = "6e400001-b5a3-f393-e0a9-e50e24dcca9e"
UART_RX = "6e400002-b5a3-f393-e0a9-e50e24dcca9e"
UART_TX = "6e400003-b5a3-f393-e0a9-e50e24dcca9e"


def log(message):
    print(time.strftime("%H:%M:%S") + " " + message, flush=True)


async def find_device(args):
    if args.address:
        return args.address
    log("scanning for MeshCore BLE UART")
    devices = await BleakScanner.discover(timeout=args.scan_timeout, return_adv=True)
    for address, (device, adv) in devices.items():
        name = device.name or adv.local_name or ""
        uuids = [u.lower() for u in (adv.service_uuids or [])]
        if args.name.lower() in name.lower() or UART_SERVICE in uuids:
            log("found " + address + " " + name)
            return address
    if args.fallback_address:
        log("scan did not find MeshCore; trying paired/fallback address " + args.fallback_address)
        return args.fallback_address
    raise RuntimeError("MeshCore BLE UART device not found")


async def read_tcp_frame(reader):
    while True:
        prefix = await reader.readexactly(1)
        if prefix in (b"<", b">"):
            break
        log("tcp skipped byte " + prefix.hex())
    size = struct.unpack("<H", await reader.readexactly(2))[0]
    return await reader.readexactly(size)


def tcp_frame(payload):
    return b">" + struct.pack("<H", len(payload)) + payload


class Proxy:
    def __init__(self, args, client):
        self.args = args
        self.client = client
        self.writer = None

    async def notify(self, _sender, data):
        if self.writer is None:
            return
        self.writer.write(tcp_frame(bytes(data)))
        await self.writer.drain()
        if self.args.verbose:
            log("ble->tcp " + str(len(data)) + " bytes")

    async def handle_client(self, reader, writer):
        peer = writer.get_extra_info("peername")
        log("client connected " + str(peer))
        self.writer = writer
        try:
            while True:
                payload = await read_tcp_frame(reader)
                await self.client.write_gatt_char(UART_RX, payload, response=True)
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
        async with server:
            await server.serve_forever()
    finally:
        try:
            if client is not None and client.is_connected:
                await client.disconnect()
        except Exception:
            pass


def main():
    parser = argparse.ArgumentParser(description="MeshCore BLE UART to TCP companion proxy")
    parser.add_argument("--address", default="", help="BLE address, for example FC:A0:10:13:36:88")
    parser.add_argument("--fallback-address", default="FC:A0:10:13:36:88", help="Known paired MeshCore BLE address to try when scan is quiet")
    parser.add_argument("--name", default="MeshCore", help="Name fragment for scan fallback")
    parser.add_argument("--listen", default="127.0.0.1")
    parser.add_argument("--port", type=int, default=4404)
    parser.add_argument("--scan-timeout", type=float, default=8)
    parser.add_argument("--timeout", type=float, default=15)
    parser.add_argument("--retries", type=int, default=3)
    parser.add_argument("--retry-delay", type=float, default=3)
    parser.add_argument("--verbose", action="store_true")
    args = parser.parse_args()
    asyncio.run(run(args))


if __name__ == "__main__":
    main()
