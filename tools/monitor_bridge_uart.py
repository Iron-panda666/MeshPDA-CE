"""Read-only UART capture with DTR/RTS disabled; preserve all lines on disk."""
import argparse
from datetime import datetime, timezone
from pathlib import Path
import time

import serial


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--port", default="COM3")
    parser.add_argument("--log", required=True)
    parser.add_argument("--seconds", type=int, default=1800)
    args = parser.parse_args()
    log = Path(args.log)
    log.parent.mkdir(parents=True, exist_ok=True)
    uart = serial.Serial(port=None, baudrate=115200, timeout=0.5)
    uart.dtr = False
    uart.rts = False
    uart.port = args.port
    uart.open()
    print(f"Read-only capture {args.port} -> {log.resolve()}", flush=True)
    deadline = time.monotonic() + args.seconds
    last_status = None
    pending = bytearray()
    try:
        with log.open("a", encoding="utf-8", buffering=1) as output:
            while time.monotonic() < deadline:
                pending.extend(uart.read(max(1, uart.in_waiting)))
                while b"\n" in pending:
                    raw, _, pending = pending.partition(b"\n")
                    line = raw.decode("utf-8", errors="replace").rstrip("\r")
                    timestamp = datetime.now(timezone.utc).isoformat(timespec="milliseconds")
                    output.write(f"{timestamp} {line}\n")
                    # Repetitive heartbeats/status remain in the full log.
                    if "event=heartbeat" in line:
                        continue
                    if line.startswith("PMB OK fw="):
                        status = line.split(" bat=")[0]
                        if status == last_status:
                            continue
                        last_status = status
                    print(line, flush=True)
    except KeyboardInterrupt:
        pass
    finally:
        uart.close()


if __name__ == "__main__":
    main()
