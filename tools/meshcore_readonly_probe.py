#!/usr/bin/env python3
"""Read-only MeshCore companion protocol probe.

This is intentionally conservative: it only sends inventory/query commands and
never asks the radio to transmit over the mesh or change stored settings.
"""

import argparse
import binascii
import socket
import struct
import sys
import time

try:
    sys.stdout.reconfigure(line_buffering=True)
except Exception:
    pass

try:
    import serial
except Exception:
    serial = None


CMD_APP_START = 1
CMD_SEND_TXT_MSG = 2
CMD_SEND_CHANNEL_TXT_MSG = 3
CMD_GET_CONTACTS = 4
CMD_GET_DEVICE_TIME = 5
CMD_SYNC_NEXT_MESSAGE = 10
CMD_GET_BATT_AND_STORAGE = 20
CMD_DEVICE_QUERY = 22
CMD_GET_STATS = 56


RESP_OK = 0
RESP_ERR = 1
RESP_CONTACTS_START = 2
RESP_CONTACT = 3
RESP_END_OF_CONTACTS = 4
RESP_SELF_INFO = 5
RESP_SENT = 6
RESP_CONTACT_MSG = 7
RESP_CHANNEL_MSG = 8
RESP_CURR_TIME = 9
RESP_NO_MORE_MESSAGES = 10
RESP_EXPORT_CONTACT = 11
RESP_BATT_STORAGE = 12
RESP_DEVICE_INFO = 13
RESP_CONTACT_MSG_V3 = 16
RESP_CHANNEL_MSG_V3 = 17
RESP_STATS = 24

PUSH_ADVERT = 0x80
PUSH_PATH_UPDATED = 0x81
PUSH_SEND_CONFIRMED = 0x82
PUSH_MSG_WAITING = 0x83
PUSH_RAW_DATA = 0x84
PUSH_LOGIN_SUCCESS = 0x85
PUSH_LOGIN_FAIL = 0x86
PUSH_STATUS_RESPONSE = 0x87
PUSH_LOG_DATA = 0x88
PUSH_TRACE_DATA = 0x89
PUSH_NEW_ADVERT = 0x8A
PUSH_TELEMETRY_RESPONSE = 0x8B
PUSH_BINARY_RESPONSE = 0x8C
PUSH_PATH_DISCOVERY_RESPONSE = 0x8D
PUSH_CONTROL_DATA = 0x8E
PUSH_CONTACT_DELETED = 0x8F
PUSH_CONTACTS_FULL = 0x90


def hexdump(data):
    return binascii.hexlify(data).decode("ascii")


def ascii_z(data):
    nul = data.find(b"\x00")
    if nul >= 0:
        data = data[:nul]
    return data.decode("utf-8", "replace").strip()


def printable(text):
    return text.encode("ascii", "backslashreplace").decode("ascii")


def u16(data, offset):
    if offset + 2 > len(data):
        return 0
    return struct.unpack_from("<H", data, offset)[0]


def u32(data, offset):
    if offset + 4 > len(data):
        return 0
    return struct.unpack_from("<I", data, offset)[0]


def i32(data, offset):
    if offset + 4 > len(data):
        return 0
    return struct.unpack_from("<i", data, offset)[0]


def signed_byte(value):
    return value - 256 if value > 127 else value


class Link:
    def __init__(self, args):
        self.args = args
        self.sock = None
        self.ser = None

    def open(self):
        if self.args.tcp:
            host, port = self.args.tcp.rsplit(":", 1)
            self.sock = socket.create_connection((host, int(port)), timeout=self.args.timeout)
            self.sock.settimeout(self.args.timeout)
            return
        if serial is None:
            raise RuntimeError("pyserial is not installed")
        self.ser = serial.Serial(
            self.args.serial,
            self.args.baud,
            timeout=self.args.timeout,
            write_timeout=self.args.timeout,
            rtscts=False,
            dsrdtr=False,
        )
        try:
            self.ser.dtr = self.args.dtr
            self.ser.rts = self.args.rts
        except Exception:
            pass

    def close(self):
        if self.sock:
            self.sock.close()
        if self.ser:
            self.ser.close()

    def write(self, data):
        if self.sock:
            self.sock.sendall(data)
        else:
            self.ser.write(data)
            self.ser.flush()

    def read_exact(self, size):
        chunks = []
        got = 0
        deadline = time.time() + self.args.timeout
        while got < size and time.time() < deadline:
            if self.sock:
                try:
                    part = self.sock.recv(size - got)
                except socket.timeout:
                    part = b""
            else:
                part = self.ser.read(size - got)
            if not part:
                continue
            chunks.append(part)
            got += len(part)
        if got != size:
            return b""
        return b"".join(chunks)

    def send_frame(self, payload):
        frame = b"<" + struct.pack("<H", len(payload)) + payload
        self.write(frame)
        print("TX", hexdump(payload))

    def read_frame(self):
        deadline = time.time() + self.args.timeout
        while time.time() < deadline:
            prefix = self.read_exact(1)
            if not prefix:
                continue
            if prefix not in (b"<", b">"):
                print("SKIP", hexdump(prefix))
                continue
            size_bytes = self.read_exact(2)
            if len(size_bytes) != 2:
                return None
            size = struct.unpack("<H", size_bytes)[0]
            payload = self.read_exact(size)
            if len(payload) != size:
                return None
            return prefix, payload
        return None


def send_query(link, name, payload, max_frames=8):
    print("\n--", name)
    try:
        link.send_frame(payload)
    except Exception as exc:
        print("TX_ERROR", exc)
        return []
    frames = []
    end = time.time() + link.args.wait
    while time.time() < end and len(frames) < max_frames:
        frame = link.read_frame()
        if frame is None:
            break
        prefix, data = frame
        frames.append(data)
        describe_frame(prefix, data)
        if data and data[0] in (RESP_OK, RESP_ERR, RESP_DEVICE_INFO, RESP_SELF_INFO, RESP_BATT_STORAGE, RESP_CURR_TIME, RESP_NO_MORE_MESSAGES):
            break
    return frames


def sync_contacts(link):
    print("\n-- GET_CONTACTS")
    payload = bytes([CMD_GET_CONTACTS])
    if link.args.since:
        payload += struct.pack("<I", link.args.since)
    try:
        link.send_frame(payload)
    except Exception as exc:
        print("TX_ERROR", exc)
        return
    end = time.time() + max(link.args.wait, 8)
    contacts = 0
    while time.time() < end:
        frame = link.read_frame()
        if frame is None:
            break
        prefix, data = frame
        describe_frame(prefix, data)
        if data and data[0] == RESP_CONTACT:
            contacts += 1
        if data and data[0] == RESP_END_OF_CONTACTS:
            break
    print("CONTACTS_DECODED", contacts)


def sync_messages(link):
    print("\n-- SYNC_NEXT_MESSAGE")
    count = 0
    for _ in range(link.args.message_limit):
        try:
            link.send_frame(bytes([CMD_SYNC_NEXT_MESSAGE]))
        except Exception as exc:
            print("TX_ERROR", exc)
            break
        frame = link.read_frame()
        if frame is None:
            break
        prefix, data = frame
        describe_frame(prefix, data)
        if data and data[0] == RESP_NO_MORE_MESSAGES:
            break
        count += 1
    print("MESSAGES_DECODED", count)


def describe_frame(prefix, data):
    if not data:
        print("RX", prefix.decode("ascii"), "empty")
        return
    if prefix == b"<":
        describe_command(data)
        return
    code = data[0]
    print("RX", prefix.decode("ascii"), "code", code, "len", len(data), hexdump(data[:48]) + ("..." if len(data) > 48 else ""))
    try:
        if code == RESP_OK:
            print("  OK")
        elif code == RESP_ERR:
            print("  ERR code=" + str(data[1] if len(data) > 1 else "?"))
        elif code == RESP_DEVICE_INFO:
            print("  DEVICE firmware=" + str(data[1] if len(data) > 1 else "?") +
                  " maxContacts=" + str((data[2] if len(data) > 2 else 0) * 2) +
                  " maxChannels=" + str(data[3] if len(data) > 3 else 0) +
                  " build=" + printable(ascii_z(data[8:20])) +
                  " model=" + printable(ascii_z(data[20:60])) +
                  " semver=" + printable(ascii_z(data[60:80])))
        elif code == RESP_SELF_INFO:
            name = ascii_z(data[56:]) if len(data) > 56 else ""
            print("  SELF type=" + adv_type_name(data[1] if len(data) > 1 else 0) +
                  " tx=" + str(data[2] if len(data) > 2 else 0) +
                  " key=" + hexdump(data[4:36]) +
                  " lat=" + format_coord(i32(data, 36)) +
                  " lon=" + format_coord(i32(data, 40)) +
                  " name=" + printable(name))
        elif code == RESP_CONTACTS_START:
            print("  CONTACTS_START count=" + str(u32(data, 1)))
        elif code == RESP_CONTACT:
            describe_contact(data)
        elif code == RESP_END_OF_CONTACTS:
            print("  END_CONTACTS most_recent_lastmod=" + str(u32(data, 1)))
        elif code == RESP_BATT_STORAGE:
            print("  BATT mV=" + str(u16(data, 1)) +
                  " usedKB=" + str(u32(data, 3)) +
                  " totalKB=" + str(u32(data, 7)))
        elif code == RESP_CURR_TIME:
            print("  TIME epoch=" + str(u32(data, 1)))
        elif code in (RESP_CONTACT_MSG, RESP_CONTACT_MSG_V3):
            describe_contact_msg(data)
        elif code in (RESP_CHANNEL_MSG, RESP_CHANNEL_MSG_V3):
            describe_channel_msg(data)
        elif code == RESP_NO_MORE_MESSAGES:
            print("  NO_MORE_MESSAGES")
        elif code == RESP_STATS:
            describe_stats(data)
        elif code == PUSH_LOG_DATA:
            print("  PUSH LOG_DATA ignored len=" + str(len(data) - 1))
        elif code in (PUSH_ADVERT, PUSH_PATH_UPDATED, PUSH_SEND_CONFIRMED, PUSH_MSG_WAITING, PUSH_RAW_DATA,
                      PUSH_LOGIN_SUCCESS, PUSH_LOGIN_FAIL, PUSH_STATUS_RESPONSE, PUSH_TRACE_DATA, PUSH_NEW_ADVERT,
                      PUSH_TELEMETRY_RESPONSE, PUSH_BINARY_RESPONSE, PUSH_PATH_DISCOVERY_RESPONSE, PUSH_CONTROL_DATA,
                      PUSH_CONTACT_DELETED, PUSH_CONTACTS_FULL):
            print("  PUSH " + push_name(code))
    except Exception as exc:
        print("  DECODE_ERROR", exc)


def describe_command(data):
    code = data[0] if data else -1
    print("TX < cmd", code, "len", len(data), hexdump(data[:48]) + ("..." if len(data) > 48 else ""))
    try:
        if code == CMD_SEND_CHANNEL_TXT_MSG:
            channel = data[2] if len(data) > 2 else -1
            stamp = u32(data, 3)
            text = data[7:].decode("utf-8", "replace") if len(data) > 7 else ""
            print("  CMD SEND_CHANNEL_TEXT ch=" + str(channel) +
                  " time=" + str(stamp) +
                  " text=" + printable(text))
        elif code == CMD_SEND_TXT_MSG:
            prefix = hexdump(data[7:13]) if len(data) >= 13 else ""
            stamp = u32(data, 3)
            text = data[13:].decode("utf-8", "replace") if len(data) > 13 else ""
            print("  CMD SEND_DIRECT_TEXT prefix=" + prefix +
                  " time=" + str(stamp) +
                  " text=" + printable(text))
        elif code == CMD_SYNC_NEXT_MESSAGE:
            print("  CMD SYNC_NEXT_MESSAGE")
        elif code == CMD_GET_CONTACTS:
            print("  CMD GET_CONTACTS")
        elif code == CMD_DEVICE_QUERY:
            print("  CMD DEVICE_QUERY")
        elif code == CMD_GET_BATT_AND_STORAGE:
            print("  CMD GET_BATT_AND_STORAGE")
        elif code == CMD_GET_STATS:
            print("  CMD GET_STATS type=" + str(data[1] if len(data) > 1 else "?"))
    except Exception as exc:
        print("  COMMAND_DECODE_ERROR", exc)


def describe_contact(data):
    key = data[1:33]
    adv_type = data[33] if len(data) > 33 else 0
    flags = data[34] if len(data) > 34 else 0
    path_len = signed_byte(data[35]) if len(data) > 35 else 0
    name = ascii_z(data[100:132]) if len(data) >= 132 else ""
    last_advert = u32(data, 132)
    lat = i32(data, 136)
    lon = i32(data, 140)
    lastmod = u32(data, 144)
    path = data[36:36 + max(0, min(path_len, 64))]
    print("  CONTACT name=" + printable(name) +
          " type=" + adv_type_name(adv_type) +
          " flags=0x" + format(flags, "02x") +
          " key=" + hexdump(key[:6]) + "..." +
          " pathLen=" + str(path_len) +
          " path=" + hexdump(path) +
          " lastAdvert=" + str(last_advert) +
          " lastmod=" + str(lastmod) +
          " lat=" + format_coord(lat) +
          " lon=" + format_coord(lon))


def describe_contact_msg(data):
    offset = 1
    if data[0] == RESP_CONTACT_MSG_V3:
        snr = signed_byte(data[1]) / 4.0
        offset = 4
    else:
        snr = None
    prefix = hexdump(data[offset:offset + 6])
    path_len = data[offset + 6] if len(data) > offset + 6 else 0
    txt_type = data[offset + 7] if len(data) > offset + 7 else 0
    stamp = u32(data, offset + 8)
    text = data[offset + 12:].decode("utf-8", "replace")
    print("  CONTACT_MSG fromPrefix=" + prefix +
          " pathLen=" + str(path_len) +
          (" snr=" + str(snr) if snr is not None else "") +
          " type=" + str(txt_type) +
          " time=" + str(stamp) +
          " text=" + printable(text))


def describe_channel_msg(data):
    offset = 1
    if data[0] == RESP_CHANNEL_MSG_V3:
        snr = signed_byte(data[1]) / 4.0
        offset = 4
    else:
        snr = None
    channel = data[offset] if len(data) > offset else 0
    path_len = data[offset + 1] if len(data) > offset + 1 else 0
    txt_type = data[offset + 2] if len(data) > offset + 2 else 0
    stamp = u32(data, offset + 3)
    text = data[offset + 7:].decode("utf-8", "replace")
    print("  CHANNEL_MSG channel=" + str(channel) +
          " pathLen=" + str(path_len) +
          (" snr=" + str(snr) if snr is not None else "") +
          " type=" + str(txt_type) +
          " time=" + str(stamp) +
          " text=" + printable(text))


def describe_stats(data):
    subtype = data[1] if len(data) > 1 else 0
    if subtype == 0:
        print("  STATS core battMv=" + str(u16(data, 2)) +
              " uptime=" + str(u32(data, 4)) +
              " errFlags=0x" + format(u16(data, 8), "04x") +
              " queueLen=" + str(data[10] if len(data) > 10 else 0))
    elif subtype == 1:
        noise = struct.unpack_from("<h", data + b"\x00\x00", 2)[0] if len(data) >= 4 else 0
        last_rssi = signed_byte(data[4]) if len(data) > 4 else 0
        last_snr = signed_byte(data[5]) / 4.0 if len(data) > 5 else 0
        print("  STATS radio noise=" + str(noise) +
              " lastRssi=" + str(last_rssi) +
              " lastSnr=" + str(last_snr) +
              " txAir=" + str(u32(data, 6)) +
              " rxAir=" + str(u32(data, 10)))
    else:
        print("  STATS subtype=" + str(subtype) + " raw=" + hexdump(data[2:]))


def adv_type_name(value):
    names = {
        0: "default",
        1: "flood",
        2: "repeater",
        3: "room-server",
        4: "sensor",
    }
    return names.get(value, str(value))


def push_name(code):
    names = {
        PUSH_ADVERT: "ADVERT",
        PUSH_PATH_UPDATED: "PATH_UPDATED",
        PUSH_SEND_CONFIRMED: "SEND_CONFIRMED",
        PUSH_MSG_WAITING: "MSG_WAITING",
        PUSH_RAW_DATA: "RAW_DATA",
        PUSH_LOGIN_SUCCESS: "LOGIN_SUCCESS",
        PUSH_LOGIN_FAIL: "LOGIN_FAIL",
        PUSH_STATUS_RESPONSE: "STATUS_RESPONSE",
        PUSH_LOG_DATA: "LOG_DATA",
        PUSH_TRACE_DATA: "TRACE_DATA",
        PUSH_NEW_ADVERT: "NEW_ADVERT",
        PUSH_TELEMETRY_RESPONSE: "TELEMETRY_RESPONSE",
        PUSH_BINARY_RESPONSE: "BINARY_RESPONSE",
        PUSH_PATH_DISCOVERY_RESPONSE: "PATH_DISCOVERY_RESPONSE",
        PUSH_CONTROL_DATA: "CONTROL_DATA",
        PUSH_CONTACT_DELETED: "CONTACT_DELETED",
        PUSH_CONTACTS_FULL: "CONTACTS_FULL",
    }
    return names.get(code, hex(code))


def format_coord(raw):
    if raw == 0:
        return "-"
    return "{:.6f}".format(raw / 1000000.0)


def main(argv):
    parser = argparse.ArgumentParser(description="Read-only MeshCore companion protocol probe")
    parser.add_argument("--serial", default="COM4", help="Serial port, for example COM4")
    parser.add_argument("--baud", type=int, default=115200)
    parser.add_argument("--tcp", default="", help="Use existing proxy, for example 127.0.0.1:4404")
    parser.add_argument("--dtr", action="store_true", help="Enable serial DTR after opening the port")
    parser.add_argument("--rts", action="store_true", help="Enable serial RTS after opening the port")
    parser.add_argument("--timeout", type=float, default=1.2)
    parser.add_argument("--wait", type=float, default=2.5)
    parser.add_argument("--since", type=int, default=0, help="Optional contact lastmod since value")
    parser.add_argument("--message-limit", type=int, default=8)
    parser.add_argument("--passive", type=float, default=2.0, help="Seconds to listen for push frames first")
    parser.add_argument("--passive-only", action="store_true", help="Only listen; do not send any frames")
    args = parser.parse_args(argv)

    link = Link(args)
    link.open()
    try:
        print("MeshCore read-only probe started")
        if args.tcp:
            print("Link TCP", args.tcp)
        else:
            print("Link serial", args.serial, "@", args.baud)

        passive_until = time.time() + args.passive
        while time.time() < passive_until:
            frame = link.read_frame()
            if frame is None:
                continue
            describe_frame(frame[0], frame[1])
        if args.passive_only:
            return

        send_query(link, "APP_START", bytes([CMD_APP_START, 3]) + b" " * 6 + b"MeshPDA")
        send_query(link, "DEVICE_QUERY", bytes([CMD_DEVICE_QUERY, 3]))
        send_query(link, "GET_DEVICE_TIME", bytes([CMD_GET_DEVICE_TIME]))
        send_query(link, "GET_BATT_AND_STORAGE", bytes([CMD_GET_BATT_AND_STORAGE]))
        for subtype in (0, 1, 2):
            send_query(link, "GET_STATS " + str(subtype), bytes([CMD_GET_STATS, subtype]))
        sync_contacts(link)
        sync_messages(link)
    finally:
        link.close()


if __name__ == "__main__":
    main(sys.argv[1:])
