#!/usr/bin/env python3
"""MeshPDA LinkTool: PC-side detector and proxy launcher for MeshPDA-CE."""

import asyncio
import os
import queue
import subprocess
import sys
import threading
import tkinter as tk
from tkinter import messagebox
from tkinter import ttk

try:
    from serial.tools import list_ports
except Exception:
    list_ports = None

try:
    from bleak import BleakScanner
except Exception:
    BleakScanner = None


ROOT = os.path.dirname(os.path.abspath(__file__))
USB_PROXY = os.path.join(ROOT, "meshpda_usb_tcp_proxy.py")
BLE_PROXY = os.path.join(ROOT, "meshcore_ble_tcp_proxy.py")
UART_SERVICE = "6e400001-b5a3-f393-e0a9-e50e24dcca9e"


class LinkTool(tk.Tk):
    def __init__(self):
        tk.Tk.__init__(self)
        self.title("MeshPDA LinkTool")
        self.resizable(False, False)
        self.process = None
        self.output_queue = queue.Queue()
        self.detect_queue = queue.Queue()
        self.detected_ports = []
        self.detected_ble = []

        self.mode = tk.StringVar(value="Auto")
        self.profile = tk.StringVar(value="MeshCore")
        self.serial = tk.StringVar(value="COM4")
        self.ble_address = tk.StringVar(value="")
        self.listen = tk.StringVar(value="127.0.0.1")
        self.port = tk.StringVar(value="4404")
        self.monitor_port = tk.StringVar(value="4414")
        self.baud = tk.StringVar(value="115200")
        self.status = tk.StringVar(value="Ready")
        self.transport_state = tk.StringVar(value="Transport: idle")
        self.tcp_state = tk.StringVar(value="TCP: idle")
        self.pda_state = tk.StringVar(value="PDA: not connected")
        self.monitor_state = tk.StringVar(value="MON: idle")

        self._build()
        self._detect()
        self.protocol("WM_DELETE_WINDOW", self._close)

    def _build(self):
        pad = {"padx": 8, "pady": 4}
        ttk.Label(self, text="Profile").grid(row=0, column=0, sticky="w", **pad)
        ttk.Combobox(self, textvariable=self.profile, values=("MeshCore", "Meshtastic"), state="readonly", width=18).grid(row=0, column=1, sticky="we", **pad)
        ttk.Label(self, text="Mode").grid(row=0, column=2, sticky="w", **pad)
        mode_box = ttk.Combobox(self, textvariable=self.mode, values=("Auto", "MeshCore BLE", "MeshCore USB", "Meshtastic USB"), state="readonly", width=18)
        mode_box.grid(row=0, column=3, sticky="we", **pad)
        mode_box.bind("<<ComboboxSelected>>", lambda _event: self._mode_changed())

        ttk.Label(self, text="COM").grid(row=1, column=0, sticky="w", **pad)
        self.serial_box = ttk.Combobox(self, textvariable=self.serial, width=18)
        self.serial_box.grid(row=1, column=1, sticky="we", **pad)
        ttk.Label(self, text="BLE").grid(row=1, column=2, sticky="w", **pad)
        self.ble_box = ttk.Combobox(self, textvariable=self.ble_address, width=18)
        self.ble_box.grid(row=1, column=3, sticky="we", **pad)

        ttk.Label(self, text="Listen").grid(row=2, column=0, sticky="w", **pad)
        ttk.Entry(self, textvariable=self.listen, width=20).grid(row=2, column=1, sticky="we", **pad)
        ttk.Label(self, text="Port").grid(row=2, column=2, sticky="w", **pad)
        ttk.Entry(self, textvariable=self.port, width=20).grid(row=2, column=3, sticky="we", **pad)

        ttk.Label(self, text="Baud").grid(row=3, column=0, sticky="w", **pad)
        ttk.Entry(self, textvariable=self.baud, width=20).grid(row=3, column=1, sticky="we", **pad)
        ttk.Label(self, text="Monitor").grid(row=3, column=2, sticky="w", **pad)
        ttk.Entry(self, textvariable=self.monitor_port, width=20).grid(row=3, column=3, sticky="we", **pad)

        ttk.Button(self, text="Detect", command=self._detect).grid(row=4, column=2, sticky="we", **pad)
        self.start_button = ttk.Button(self, text="Start", command=self._start)
        self.start_button.grid(row=4, column=3, sticky="we", **pad)

        self.stop_button = ttk.Button(self, text="Stop", command=self._stop, state="disabled")
        self.stop_button.grid(row=5, column=3, sticky="we", **pad)
        ttk.Label(self, textvariable=self.status, width=76).grid(row=5, column=0, columnspan=3, sticky="w", **pad)

        ttk.Label(self, textvariable=self.transport_state, width=24).grid(row=6, column=0, sticky="w", **pad)
        ttk.Label(self, textvariable=self.tcp_state, width=24).grid(row=6, column=1, sticky="w", **pad)
        ttk.Label(self, textvariable=self.pda_state, width=24).grid(row=6, column=2, sticky="w", **pad)
        ttk.Label(self, textvariable=self.monitor_state, width=18).grid(row=6, column=3, sticky="w", **pad)

        self.log_text = tk.Text(self, width=86, height=14, state="disabled")
        self.log_text.grid(row=7, column=0, columnspan=4, sticky="we", padx=8, pady=(2, 8))

    def _mode_changed(self):
        mode = self.mode.get()
        if mode == "Meshtastic USB":
            self.profile.set("Meshtastic")
            self.port.set("4403")
            self.monitor_port.set("4413")
            if not self.serial.get():
                self.serial.set("COM3")
        else:
            self.profile.set("MeshCore")
            self.port.set("4404")
            self.monitor_port.set("4414")
            if mode == "MeshCore USB" and not self.serial.get():
                self.serial.set("COM4")

    def _detect(self):
        self._log("Detect started")
        self.status.set("Detecting COM and BLE...")
        self._detect_ports()
        thread = threading.Thread(target=self._detect_ble_thread)
        thread.daemon = True
        thread.start()
        self.after(200, self._poll_detect_queue)

    def _detect_ports(self):
        ports = []
        if list_ports:
            for port in list_ports.comports():
                label = port.device
                desc = getattr(port, "description", "")
                if desc and desc != "n/a":
                    label += " - " + desc
                ports.append((port.device, label))
        self.detected_ports = ports
        self.serial_box["values"] = [p[0] for p in ports]
        if ports and self.serial.get() not in [p[0] for p in ports]:
            self.serial.set(self._preferred_com(ports))
        if ports:
            self._log("COM: " + ", ".join([p[1] for p in ports]))
        else:
            self._log("COM: none")

    def _preferred_com(self, ports):
        want = "COM4" if self.profile.get() == "MeshCore" else "COM3"
        for device, _label in ports:
            if device.upper() == want:
                return device
        return ports[0][0]

    def _detect_ble_thread(self):
        try:
            if BleakScanner is None:
                self.detect_queue.put(("error", "BLE unavailable: install bleak"))
                return
            devices = asyncio.run(BleakScanner.discover(timeout=10, return_adv=True))
            found = []
            for address, (device, adv) in devices.items():
                name = device.name or adv.local_name or ""
                uuids = [u.lower() for u in (adv.service_uuids or [])]
                candidate = "meshcore" in name.lower() or UART_SERVICE in uuids
                if candidate:
                    found.append((address, name, adv.rssi, ",".join(adv.service_uuids or [])))
            self.detect_queue.put(("ble", found))
        except Exception as exc:
            self.detect_queue.put(("error", "BLE detect failed: " + str(exc)))

    def _poll_detect_queue(self):
        try:
            kind, value = self.detect_queue.get_nowait()
        except queue.Empty:
            self.after(200, self._poll_detect_queue)
            return
        if kind == "error":
            self._log(value)
        elif kind == "ble":
            self.detected_ble = value
            labels = []
            for address, name, rssi, uuids in value:
                labels.append(address + " | " + (name or "BLE UART candidate") + " | RSSI " + str(rssi))
            self.ble_box["values"] = [item[0] for item in value]
            if value and not self.ble_address.get():
                self.ble_address.set(value[0][0])
            if labels:
                self._log("BLE: " + " ; ".join(labels))
            else:
                self._log("BLE: no MeshCore companion candidate visible")
        self._summarize_detect()

    def _summarize_detect(self):
        usable = []
        ports = [p[0] for p in self.detected_ports]
        if self.detected_ble:
            usable.append("MeshCore BLE companion")
        if "COM4" in [p.upper() for p in ports]:
            usable.append("MeshCore USB candidate COM4")
        if "COM3" in [p.upper() for p in ports]:
            usable.append("Meshtastic USB candidate COM3")
        if usable:
            self.status.set("Available: " + ", ".join(usable))
        else:
            self.status.set("No obvious MeshPDA link found")

    def _selected_mode(self):
        mode = self.mode.get()
        if mode != "Auto":
            return mode
        if self.profile.get() == "MeshCore" and self.detected_ble:
            return "MeshCore BLE"
        ports = [p[0].upper() for p in self.detected_ports]
        if self.profile.get() == "MeshCore" and "COM4" in ports:
            return "MeshCore USB"
        if "COM3" in ports:
            return "Meshtastic USB"
        return "MeshCore BLE" if self.profile.get() == "MeshCore" else "Meshtastic USB"

    def _start(self):
        if self.process and self.process.poll() is None:
            return
        mode = self._selected_mode()
        self._mode_changed()
        args = self._build_child_args(mode)
        if args is None:
            return
        try:
            self.process = subprocess.Popen(args, cwd=ROOT, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True)
        except Exception as exc:
            messagebox.showerror("MeshPDA LinkTool", str(exc))
            return
        self._reset_runtime_state(mode)
        self.start_button.configure(state="disabled")
        self.stop_button.configure(state="normal")
        self._start_output_readers()
        self.after(500, self._poll_process)
        self.after(150, self._poll_output_queue)

    def _build_child_args(self, mode):
        if getattr(sys, "frozen", False):
            base = [sys.executable]
        else:
            base = [sys.executable, os.path.abspath(__file__)]
        if mode == "MeshCore BLE":
            address = self.ble_address.get().strip()
            args = base + ["--ble-child", "--name", "MeshCore", "--listen", self.listen.get(), "--port", self.port.get(), "--monitor-port", self.monitor_port.get(), "--verbose"]
            if address:
                args += ["--address", address]
            return args
        if mode == "MeshCore USB":
            serial = self.serial.get().strip() or "COM4"
            return base + ["--usb-child", "--profile", "meshcore", "--serial", serial, "--baud", self.baud.get(), "--listen", self.listen.get(), "--port", "4404", "--monitor-port", self.monitor_port.get()]
        if mode == "Meshtastic USB":
            serial = self.serial.get().strip() or "COM3"
            return base + ["--usb-child", "--profile", "meshtastic", "--serial", serial, "--baud", self.baud.get(), "--listen", self.listen.get(), "--port", "4403", "--monitor-port", self.monitor_port.get()]
        messagebox.showerror("MeshPDA LinkTool", "Unknown mode: " + mode)
        return None

    def _stop(self):
        if self.process and self.process.poll() is None:
            self.process.terminate()
            self._log("Stop requested")
        self.status.set("Stopped")
        self.transport_state.set("Transport: idle")
        self.tcp_state.set("TCP: idle")
        self.pda_state.set("PDA: not connected")
        self.monitor_state.set("MON: idle")
        self.start_button.configure(state="normal")
        self.stop_button.configure(state="disabled")

    def _close(self):
        self._stop()
        self.destroy()

    def _reset_runtime_state(self, mode):
        self.transport_state.set("Transport: starting " + mode)
        self.tcp_state.set("TCP: waiting")
        self.pda_state.set("PDA: not connected")
        self.monitor_state.set("MON: waiting")
        self.status.set("Starting " + mode + " -> " + self.listen.get() + ":" + self.port.get())
        self._log("Starting " + mode)

    def _start_output_readers(self):
        if not self.process:
            return
        for stream in (self.process.stdout, self.process.stderr):
            if stream is None:
                continue
            thread = threading.Thread(target=self._read_stream, args=(stream,))
            thread.daemon = True
            thread.start()

    def _read_stream(self, stream):
        try:
            for line in iter(stream.readline, ""):
                if not line:
                    break
                self.output_queue.put(line.rstrip())
        except Exception as exc:
            self.output_queue.put("log reader stopped: " + str(exc))

    def _poll_output_queue(self):
        had_line = False
        while True:
            try:
                line = self.output_queue.get_nowait()
            except queue.Empty:
                break
            had_line = True
            self._process_line(line)
        if self.process and self.process.poll() is None:
            self.after(150, self._poll_output_queue)
        elif had_line:
            self.after(150, self._poll_output_queue)

    def _process_line(self, line):
        self._log(line)
        lower = line.lower()
        if "ble connected" in lower:
            self.transport_state.set("Transport: BLE connected")
        elif "serial open" in lower:
            self.transport_state.set("Transport: COM open")
        elif "monitor listening on" in lower:
            self.monitor_state.set("MON: listening")
        elif "listening on" in lower:
            self.tcp_state.set("TCP: listening")
            self.status.set("Proxy ready: " + self.listen.get() + ":" + self.port.get())
        elif "client connected" in lower:
            self.pda_state.set("PDA: connected")
            self.status.set("Connect success: PDA connected")
        elif "client disconnected" in lower:
            self.pda_state.set("PDA: disconnected")
            self.status.set("PDA disconnected; proxy still running")
        elif "monitor connected" in lower:
            self.monitor_state.set("MON: connected")
        elif "monitor disconnected" in lower:
            self.monitor_state.set("MON: listening")
        elif "failed" in lower or "not reachable" in lower or "not found" in lower or lower.startswith("error:"):
            self.transport_state.set("Transport: error")
            self.status.set("Transport error")

    def _poll_process(self):
        if not self.process:
            return
        code = self.process.poll()
        if code is None:
            self.after(1000, self._poll_process)
            return
        self._poll_output_queue()
        self.start_button.configure(state="normal")
        self.stop_button.configure(state="disabled")
        if code != 0:
            self.status.set("Stopped with error")
            self._log("LinkTool child stopped with error code " + str(code))
        else:
            self.status.set("Stopped")
            self._log("LinkTool child stopped")

    def _log(self, text):
        self.log_text.configure(state="normal")
        self.log_text.insert("end", text + "\n")
        self.log_text.see("end")
        self.log_text.configure(state="disabled")


def run_usb_child(argv):
    from meshpda_usb_tcp_proxy import main as usb_main
    usb_main(argv)


def run_ble_child(argv):
    import meshcore_ble_tcp_proxy
    old_argv = sys.argv
    try:
        sys.argv = [old_argv[0]] + argv
        meshcore_ble_tcp_proxy.main()
    finally:
        sys.argv = old_argv


def main():
    if len(sys.argv) > 1 and sys.argv[1] == "--usb-child":
        run_usb_child(sys.argv[2:])
        return
    if len(sys.argv) > 1 and sys.argv[1] == "--ble-child":
        run_ble_child(sys.argv[2:])
        return
    LinkTool().mainloop()


if __name__ == "__main__":
    main()
