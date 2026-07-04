#!/usr/bin/env python3
"""Raw MeshCore USB/serial to TCP proxy for MeshPDA-CE testing.

This helper intentionally does not parse MeshCore data yet. It only exposes a
selected USB serial port as a local TCP socket so MeshPDA-CE can use the same
PC/USB test shape as the Meshtastic proxy:

    MeshCore client USB COM -> this proxy -> TCP localhost -> MeshPDA-CE

Default Windows test:

    python tools/meshcore_usb_tcp_proxy.py --serial COM4 --listen 127.0.0.1 --port 4404

For a real PDA on the same LAN as the PC, listen on 0.0.0.0 and connect the
PDA to the PC IP on port 4404.
"""

import argparse
import socket
import sys
import threading
import time
import traceback

import serial

LOG_FILE = None


def log(message):
    line = time.strftime("%H:%M:%S") + " " + message
    if LOG_FILE:
        with open(LOG_FILE, "a", encoding="utf-8") as handle:
            handle.write(line + "\n")
    else:
        print(line, flush=True)


def pump(src, dst, label, stop_event):
    try:
        while not stop_event.is_set():
            data = src.recv(1024) if isinstance(src, socket.socket) else src.read(1024)
            if not data:
                if isinstance(src, socket.socket):
                    break
                time.sleep(0.01)
                continue
            if isinstance(dst, socket.socket):
                dst.sendall(data)
            else:
                dst.write(data)
                dst.flush()
            log(label + " " + str(len(data)) + " bytes")
    except Exception as exc:
        log(label + " stopped: " + str(exc))
    finally:
        stop_event.set()


def run(args):
    ser = serial.Serial(
        port=args.serial,
        baudrate=args.baud,
        timeout=0.05,
        write_timeout=1,
        rtscts=False,
        dsrdtr=False,
    )
    try:
        ser.dtr = False
        ser.rts = False
    except Exception:
        pass

    log("serial open " + args.serial + " @" + str(args.baud))

    server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    server.bind((args.listen, args.port))
    server.listen(1)
    log("listening on " + args.listen + ":" + str(args.port))

    try:
        while True:
            client, addr = server.accept()
            log("client connected " + addr[0] + ":" + str(addr[1]))
            stop_event = threading.Event()
            t1 = threading.Thread(target=pump, args=(client, ser, "tcp->serial", stop_event))
            t2 = threading.Thread(target=pump, args=(ser, client, "serial->tcp", stop_event))
            t1.daemon = True
            t2.daemon = True
            t1.start()
            t2.start()
            while not stop_event.is_set():
                time.sleep(0.1)
            try:
                client.close()
            except Exception:
                pass
            log("client disconnected")
    finally:
        try:
            server.close()
        finally:
            ser.close()


def main(argv):
    parser = argparse.ArgumentParser(description="MeshCore USB/serial to TCP proxy for MeshPDA-CE")
    parser.add_argument("--serial", default="COM4", help="Serial port, for example COM4")
    parser.add_argument("--baud", type=int, default=115200, help="Serial baud rate")
    parser.add_argument("--listen", default="127.0.0.1", help="TCP bind address")
    parser.add_argument("--port", type=int, default=4404, help="TCP listen port")
    parser.add_argument("--log-file", default="", help="Optional log file for background use")
    args = parser.parse_args(argv)
    global LOG_FILE
    LOG_FILE = args.log_file or None
    run(args)


if __name__ == "__main__":
    try:
        main(sys.argv[1:])
    except Exception:
        if LOG_FILE:
            with open(LOG_FILE, "a", encoding="utf-8") as handle:
                handle.write(traceback.format_exc() + "\n")
        else:
            raise
