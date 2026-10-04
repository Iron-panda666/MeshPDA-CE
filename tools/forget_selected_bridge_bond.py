"""Explicit USB-only maintenance for one selected MeshCore peer, never all bonds."""
import argparse
from datetime import datetime, timezone
from pathlib import Path
import time
import serial


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--port", required=True)
    parser.add_argument("--peer", required=True)
    parser.add_argument("--log", required=True)
    args = parser.parse_args()
    log = Path(args.log)
    log.parent.mkdir(parents=True, exist_ok=True)
    uart = serial.Serial(port=None, baudrate=115200, timeout=0.2)
    uart.dtr = False
    uart.rts = False
    uart.port = args.port
    uart.open()
    try:
        with log.open("a", encoding="utf-8", buffering=1) as output:
            def receive_until(predicate, seconds):
                deadline = time.monotonic() + seconds
                while time.monotonic() < deadline:
                    line = uart.readline().decode("utf-8", errors="replace").strip()
                    if not line:
                        continue
                    output.write(datetime.now(timezone.utc).isoformat() + " " + line + "\n")
                    if predicate(line):
                        print(line, flush=True)
                        return line
                raise RuntimeError("Expected USB response did not arrive")

            uart.write(b"PMB STATUS\n")
            status = receive_until(lambda line: line.startswith("PMB OK fw="), 8)
            fields = dict(token.split("=", 1) for token in status.split() if "=" in token)
            if fields.get("addr", "").lower() != args.peer.lower():
                raise RuntimeError("Selected peer differs from the explicitly requested peer")
            if fields.get("selected") != "MESHCORE" or fields.get("connected") != "0":
                raise RuntimeError("Selected target must be disconnected MeshCore")
            uart.write(b"PMB BLEFORGET LAST\n")
            result = receive_until(
                lambda line: line.startswith(("PMB OK selected_bond_", "PMB_OK_selected_bond_", "PMB ERR", "PMB_ERR")), 8
            )
            if not result.startswith(("PMB OK selected_bond_", "PMB_OK_selected_bond_")):
                raise RuntimeError(result)
    finally:
        uart.close()


if __name__ == "__main__":
    main()
