#!/usr/bin/env python3
"""Unified USB/serial to TCP proxy for MeshPDA-CE.

The proxy is intentionally protocol-neutral. It forwards raw bytes between one
serial COM port and one TCP client. MeshPDA-CE or a future adapter decides what
the bytes mean.

Examples:

    python tools/meshpda_usb_tcp_proxy.py --profile meshtastic --serial COM3
    python tools/meshpda_usb_tcp_proxy.py --profile meshcore --serial COM4
"""

import argparse
import socket
import sys
import threading
import time
import traceback

import serial
from serial import SerialException

try:
    from serial.tools import list_ports
except Exception:
    list_ports = None

LOG_FILE = None
MONITOR_CLIENTS = []
MONITOR_LOCK = threading.Lock()

PROFILES = {
    "meshtastic": {
        "label": "Meshtastic",
        "serial": "COM3",
        "port": 4403,
    },
    "meshcore": {
        "label": "MeshCore",
        "serial": "COM4",
        "port": 4404,
    },
}


class ProxyConfigError(Exception):
    pass


def log(message):
    line = time.strftime("%H:%M:%S") + " " + message
    if LOG_FILE:
        with open(LOG_FILE, "a", encoding="utf-8") as handle:
            handle.write(line + "\n")
    else:
        print(line, flush=True)


def get_available_ports():
    if not list_ports:
        return []
    ports = []
    for port in list_ports.comports():
        text = port.device
        description = getattr(port, "description", "")
        if description and description != "n/a":
            text += " - " + description
        ports.append(text)
    return ports


def format_available_ports():
    ports = get_available_ports()
    if not ports:
        return "No COM ports detected."
    return "Available COM ports:\n" + "\n".join("  " + port for port in ports)


def print_available_ports():
    print(format_available_ports())


def pump(src, dst, label, stop_event, verbose):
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
            broadcast_monitors(data)
            if verbose:
                log(label + " " + str(len(data)) + " bytes")
    except Exception as exc:
        log(label + " stopped: " + str(exc))
    finally:
        stop_event.set()


def monitor_accept_loop(server):
    while True:
        try:
            client, addr = server.accept()
        except Exception:
            break
        with MONITOR_LOCK:
            MONITOR_CLIENTS.append(client)
        log("monitor connected " + addr[0] + ":" + str(addr[1]))
        thread = threading.Thread(target=monitor_read_loop, args=(client,))
        thread.daemon = True
        thread.start()


def monitor_read_loop(client):
    try:
        while True:
            data = client.recv(256)
            if not data:
                break
            log("monitor write ignored " + str(len(data)) + " bytes")
    except Exception:
        pass
    finally:
        remove_monitor(client)
        log("monitor disconnected")


def remove_monitor(client):
    with MONITOR_LOCK:
        if client in MONITOR_CLIENTS:
            MONITOR_CLIENTS.remove(client)
    try:
        client.close()
    except Exception:
        pass


def broadcast_monitors(data):
    if not data:
        return
    dead = []
    with MONITOR_LOCK:
        clients = list(MONITOR_CLIENTS)
    for client in clients:
        try:
            client.sendall(data)
        except Exception:
            dead.append(client)
    for client in dead:
        remove_monitor(client)


def run(args):
    profile = PROFILES.get(args.profile, PROFILES["meshtastic"])
    try:
        ser = serial.Serial(
            port=args.serial,
            baudrate=args.baud,
            timeout=0.05,
            write_timeout=1,
            rtscts=False,
            dsrdtr=False,
        )
    except SerialException as exc:
        raise ProxyConfigError(
            "COM port is not available: " + args.serial + "\n\n" +
            str(exc) + "\n\n" +
            format_available_ports() + "\n\n" +
            "Connect the USB device, press Refresh in the GUI, then select the detected COM port."
        )
    try:
        ser.dtr = False
        ser.rts = False
    except Exception:
        pass

    log(profile["label"] + " serial open " + args.serial + " @" + str(args.baud))

    server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    server.bind((args.listen, args.port))
    server.listen(1)
    log("listening on " + args.listen + ":" + str(args.port))

    monitor_server = None
    if args.monitor_port:
        monitor_server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        monitor_server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        monitor_server.bind((args.listen, args.monitor_port))
        monitor_server.listen(5)
        monitor_thread = threading.Thread(target=monitor_accept_loop, args=(monitor_server,))
        monitor_thread.daemon = True
        monitor_thread.start()
        log("monitor listening on " + args.listen + ":" + str(args.monitor_port))

    try:
        while True:
            client, addr = server.accept()
            log("client connected " + addr[0] + ":" + str(addr[1]))
            stop_event = threading.Event()
            t1 = threading.Thread(target=pump, args=(client, ser, "tcp->serial", stop_event, args.verbose))
            t2 = threading.Thread(target=pump, args=(ser, client, "serial->tcp", stop_event, args.verbose))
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
            if monitor_server is not None:
                try:
                    monitor_server.close()
                except Exception:
                    pass
            ser.close()


def build_parser():
    parser = argparse.ArgumentParser(description="MeshPDA-CE USB/serial to TCP proxy")
    parser.add_argument("--profile", choices=sorted(PROFILES.keys()), default="meshtastic", help="Default profile")
    parser.add_argument("--serial", default="", help="Serial port, for example COM3 or COM4")
    parser.add_argument("--baud", type=int, default=115200, help="Serial baud rate")
    parser.add_argument("--listen", default="127.0.0.1", help="TCP bind address")
    parser.add_argument("--port", type=int, default=0, help="TCP listen port")
    parser.add_argument("--monitor-port", type=int, default=0, help="Optional read-only TCP monitor port")
    parser.add_argument("--log-file", default="", help="Optional log file for background use")
    parser.add_argument("--verbose", action="store_true", help="Log byte counts for each forwarded block")
    parser.add_argument("--list-ports", action="store_true", help="List available serial COM ports and exit")
    return parser


def main(argv):
    parser = build_parser()
    args = parser.parse_args(argv)
    if args.list_ports:
        print_available_ports()
        return
    profile = PROFILES.get(args.profile, PROFILES["meshtastic"])
    if not args.serial:
        args.serial = profile["serial"]
    if args.port == 0:
        args.port = profile["port"]
    global LOG_FILE
    LOG_FILE = args.log_file or None
    run(args)


if __name__ == "__main__":
    try:
        main(sys.argv[1:])
    except ProxyConfigError as exc:
        message = "ERROR: " + str(exc)
        if LOG_FILE:
            with open(LOG_FILE, "a", encoding="utf-8") as handle:
                handle.write(message + "\n")
        else:
            print(message, file=sys.stderr)
        sys.exit(2)
    except Exception:
        if LOG_FILE:
            with open(LOG_FILE, "a", encoding="utf-8") as handle:
                handle.write(traceback.format_exc() + "\n")
        else:
            raise
