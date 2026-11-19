#!/usr/bin/env python3
"""Read-only MeshCore probe over BLE Nordic UART.

The MeshCore mobile companion mode advertises the common Nordic UART service.
This probe sends the same conservative inventory/query frames as the serial
probe and listens for structured responses.
"""

import argparse
import asyncio
import struct
import time

from bleak import BleakClient, BleakScanner

from meshcore_readonly_probe import (
    CMD_APP_START,
    CMD_DEVICE_QUERY,
    CMD_GET_BATT_AND_STORAGE,
    CMD_GET_CONTACTS,
    CMD_GET_DEVICE_TIME,
    CMD_GET_STATS,
    CMD_SYNC_NEXT_MESSAGE,
    RESP_BATT_STORAGE,
    RESP_CURR_TIME,
    RESP_DEVICE_INFO,
    RESP_END_OF_CONTACTS,
    RESP_ERR,
    RESP_NO_MORE_MESSAGES,
    RESP_OK,
    RESP_SELF_INFO,
    describe_frame,
    hexdump,
)


UART_SERVICE = "6e400001-b5a3-f393-e0a9-e50e24dcca9e"
UART_RX = "6e400002-b5a3-f393-e0a9-e50e24dcca9e"
UART_TX = "6e400003-b5a3-f393-e0a9-e50e24dcca9e"


class BleUartLink:
    def __init__(self, client, timeout, framed):
        self.client = client
        self.timeout = timeout
        self.framed = framed
        self.buffer = bytearray()
        self.frames = asyncio.Queue()

    async def start(self):
        await self.client.start_notify(UART_TX, self._on_notify)

    async def stop(self):
        try:
            await self.client.stop_notify(UART_TX)
        except Exception:
            pass

    def _on_notify(self, _sender, data):
        if not self.framed:
            self.frames.put_nowait(("?", bytes(data)))
            return
        self.buffer.extend(data)
        self._parse_buffer()

    def _parse_buffer(self):
        while True:
            while self.buffer and self.buffer[0] not in (ord("<"), ord(">")):
                skipped = self.buffer.pop(0)
                print("SKIP", format(skipped, "02x"))
            if len(self.buffer) < 3:
                return
            size = struct.unpack_from("<H", self.buffer, 1)[0]
            if len(self.buffer) < 3 + size:
                return
            prefix = chr(self.buffer[0])
            payload = bytes(self.buffer[3:3 + size])
            del self.buffer[:3 + size]
            self.frames.put_nowait((prefix, payload))

    async def send_frame(self, payload):
        print("TX", hexdump(payload))
        if not self.framed:
            await self.client.write_gatt_char(UART_RX, payload, response=True)
            return
        frame = b"<" + struct.pack("<H", len(payload)) + payload
        # Bleak/WinRT handles chunking for normal GATT writes poorly on some
        # adapters, so keep command frames short and write with response.
        await self.client.write_gatt_char(UART_RX, frame, response=True)

    async def read_frame(self, timeout=None):
        try:
            return await asyncio.wait_for(self.frames.get(), timeout or self.timeout)
        except asyncio.TimeoutError:
            return None


async def find_device(args):
    if args.address:
        return args.address
    print("Scanning BLE for MeshCore/Nordic UART...")
    devices = await BleakScanner.discover(timeout=args.scan_timeout, return_adv=True)
    for address, (device, adv) in devices.items():
        name = device.name or adv.local_name or ""
        uuids = [u.lower() for u in (adv.service_uuids or [])]
        if (args.name.lower() in name.lower()) or (UART_SERVICE in uuids):
            print("Found", address, name, "RSSI", adv.rssi)
            return address
    raise RuntimeError("MeshCore BLE UART device not found")


async def send_query(link, name, payload, wait, max_frames=8):
    print("\n--", name)
    await link.send_frame(payload)
    frames = 0
    end = time.time() + wait
    while time.time() < end and frames < max_frames:
        frame = await link.read_frame(timeout=max(0.2, end - time.time()))
        if frame is None:
            break
        prefix, data = frame
        frames += 1
        describe_frame(prefix.encode("ascii"), data)
        if data and data[0] in (
            RESP_OK,
            RESP_ERR,
            RESP_DEVICE_INFO,
            RESP_SELF_INFO,
            RESP_BATT_STORAGE,
            RESP_CURR_TIME,
            RESP_NO_MORE_MESSAGES,
        ):
            break


async def sync_contacts(link, args):
    print("\n-- GET_CONTACTS")
    payload = bytes([CMD_GET_CONTACTS])
    if args.since:
        payload += struct.pack("<I", args.since)
    await link.send_frame(payload)
    contacts = 0
    end = time.time() + max(args.wait, 8)
    while time.time() < end:
        frame = await link.read_frame(timeout=max(0.2, end - time.time()))
        if frame is None:
            break
        prefix, data = frame
        describe_frame(prefix.encode("ascii"), data)
        if data and data[0] == 3:
            contacts += 1
        if data and data[0] == RESP_END_OF_CONTACTS:
            break
    print("CONTACTS_DECODED", contacts)


async def sync_messages(link, args):
    print("\n-- SYNC_NEXT_MESSAGE")
    count = 0
    for _ in range(args.message_limit):
        await link.send_frame(bytes([CMD_SYNC_NEXT_MESSAGE]))
        frame = await link.read_frame(timeout=args.wait)
        if frame is None:
            break
        prefix, data = frame
        describe_frame(prefix.encode("ascii"), data)
        if data and data[0] == RESP_NO_MORE_MESSAGES:
            break
        count += 1
    print("MESSAGES_DECODED", count)


async def run(args):
    address = await find_device(args)
    async with BleakClient(address, timeout=args.timeout) as client:
        print("Connected", address)
        services = client.services
        if UART_SERVICE not in [service.uuid.lower() for service in services]:
            print("Warning: Nordic UART service was not listed after connect")
        link = BleUartLink(client, args.timeout, args.framed)
        await link.start()
        try:
            await asyncio.sleep(args.passive)
            await send_query(link, "APP_START", bytes([CMD_APP_START, 3]) + b" " * 6 + b"MeshPDA", args.wait)
            await send_query(link, "DEVICE_QUERY", bytes([CMD_DEVICE_QUERY, 3]), args.wait)
            await send_query(link, "GET_DEVICE_TIME", bytes([CMD_GET_DEVICE_TIME]), args.wait)
            await send_query(link, "GET_BATT_AND_STORAGE", bytes([CMD_GET_BATT_AND_STORAGE]), args.wait)
            for subtype in (0, 1, 2):
                await send_query(link, "GET_STATS " + str(subtype), bytes([CMD_GET_STATS, subtype]), args.wait)
            await sync_contacts(link, args)
            await sync_messages(link, args)
        finally:
            await link.stop()


def main():
    parser = argparse.ArgumentParser(description="Read-only MeshCore BLE UART companion probe")
    parser.add_argument("--address", default="", help="Optional BLE address of your own device; otherwise scan by name")
    parser.add_argument("--name", default="MeshCore", help="Name fragment for scan fallback")
    parser.add_argument("--scan-timeout", type=float, default=8)
    parser.add_argument("--timeout", type=float, default=12)
    parser.add_argument("--wait", type=float, default=3)
    parser.add_argument("--passive", type=float, default=0.8)
    parser.add_argument("--since", type=int, default=0)
    parser.add_argument("--message-limit", type=int, default=8)
    parser.add_argument("--framed", action="store_true", help="Use serial-style <len> frames over BLE")
    args = parser.parse_args()
    asyncio.run(run(args))


if __name__ == "__main__":
    main()
