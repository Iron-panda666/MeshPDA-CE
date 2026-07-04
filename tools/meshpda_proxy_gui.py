#!/usr/bin/env python3
"""Small Windows GUI launcher for the MeshPDA-CE USB proxy."""

import os
import queue
import subprocess
import sys
import threading
import tkinter as tk
from tkinter import messagebox
from tkinter import ttk

from meshpda_usb_tcp_proxy import main as proxy_main

try:
    from serial.tools import list_ports
except Exception:
    list_ports = None


ROOT = os.path.dirname(os.path.abspath(__file__))
PROXY = os.path.join(ROOT, "meshpda_usb_tcp_proxy.py")


class ProxyGui(tk.Tk):
    def __init__(self):
        tk.Tk.__init__(self)
        self.title("MeshPDA-CE USB Proxy")
        self.resizable(False, False)
        self.process = None
        self.output_queue = queue.Queue()
        self.reader_threads = []

        self.profile = tk.StringVar(value="meshtastic")
        self.serial = tk.StringVar(value="COM3")
        self.listen = tk.StringVar(value="127.0.0.1")
        self.port = tk.StringVar(value="4403")
        self.baud = tk.StringVar(value="115200")
        self.com_state = tk.StringVar(value="COM: idle")
        self.tcp_state = tk.StringVar(value="TCP: idle")
        self.pda_state = tk.StringVar(value="PDA: not connected")
        self.detected_ports = []

        self._build()
        self._refresh_ports()
        self._profile_changed()
        self.protocol("WM_DELETE_WINDOW", self._close)

    def _build(self):
        pad = {"padx": 8, "pady": 4}
        ttk.Label(self, text="Profile").grid(row=0, column=0, sticky="w", **pad)
        profile_box = ttk.Combobox(self, textvariable=self.profile, values=("meshtastic", "meshcore"), state="readonly", width=18)
        profile_box.grid(row=0, column=1, sticky="we", **pad)
        profile_box.bind("<<ComboboxSelected>>", lambda _event: self._profile_changed())

        ttk.Label(self, text="COM").grid(row=1, column=0, sticky="w", **pad)
        self.serial_box = ttk.Combobox(self, textvariable=self.serial, width=18)
        self.serial_box.grid(row=1, column=1, sticky="we", **pad)
        ttk.Button(self, text="Refresh", command=self._refresh_ports).grid(row=1, column=2, sticky="we", **pad)

        ttk.Label(self, text="Listen").grid(row=2, column=0, sticky="w", **pad)
        ttk.Entry(self, textvariable=self.listen, width=20).grid(row=2, column=1, sticky="we", **pad)

        ttk.Label(self, text="Port").grid(row=3, column=0, sticky="w", **pad)
        ttk.Entry(self, textvariable=self.port, width=20).grid(row=3, column=1, sticky="we", **pad)

        ttk.Label(self, text="Baud").grid(row=4, column=0, sticky="w", **pad)
        ttk.Entry(self, textvariable=self.baud, width=20).grid(row=4, column=1, sticky="we", **pad)

        self.start_button = ttk.Button(self, text="Start", command=self._start)
        self.start_button.grid(row=5, column=0, sticky="we", **pad)
        self.stop_button = ttk.Button(self, text="Stop", command=self._stop, state="disabled")
        self.stop_button.grid(row=5, column=1, sticky="we", **pad)

        self.status = tk.StringVar(value="Ready")
        ttk.Label(self, textvariable=self.status, width=42).grid(row=6, column=0, columnspan=3, sticky="w", **pad)

        ttk.Label(self, textvariable=self.com_state, width=18).grid(row=7, column=0, sticky="w", **pad)
        ttk.Label(self, textvariable=self.tcp_state, width=18).grid(row=7, column=1, sticky="w", **pad)
        ttk.Label(self, textvariable=self.pda_state, width=22).grid(row=7, column=2, sticky="w", **pad)

        self.log_text = tk.Text(self, width=54, height=8, state="disabled")
        self.log_text.grid(row=8, column=0, columnspan=3, sticky="we", padx=8, pady=(2, 8))

    def _refresh_ports(self):
        ports = []
        if list_ports:
            ports = [port.device for port in list_ports.comports()]
        self.detected_ports = ports
        self.serial_box["values"] = ports
        if ports and self.serial.get() not in ports:
            self.serial.set(ports[0])
        if ports:
            self._log("Detected COM ports: " + ", ".join(ports))
            self.status.set("Ready: " + str(len(ports)) + " COM port(s) detected")
        else:
            self._log("No COM ports detected. Connect USB device and press Refresh.")
            self.status.set("No COM ports detected")

    def _profile_changed(self):
        if self.profile.get() == "meshcore":
            self._set_preferred_port("COM4")
            self.port.set("4404")
        else:
            self._set_preferred_port("COM3")
            self.port.set("4403")

    def _start(self):
        if self.process and self.process.poll() is None:
            return
        self._refresh_ports()
        selected = self.serial.get().strip()
        if not selected:
            self._show_port_error("No COM port selected.")
            return
        if self.detected_ports and selected not in self.detected_ports:
            self._show_port_error("Selected COM port is not detected: " + selected)
            return
        if not self.detected_ports:
            self._show_port_error("No COM ports were detected.")
            return
        proxy_args = [
            "--profile", self.profile.get(),
            "--serial", selected,
            "--baud", self.baud.get(),
            "--listen", self.listen.get(),
            "--port", self.port.get(),
        ]
        if getattr(sys, "frozen", False):
            args = [sys.executable, "--proxy-child"] + proxy_args
        else:
            args = [sys.executable, PROXY] + proxy_args
        try:
            self.process = subprocess.Popen(args, cwd=os.path.dirname(ROOT), stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True)
        except Exception as exc:
            messagebox.showerror("MeshPDA-CE USB Proxy", str(exc))
            return
        self._reset_runtime_state()
        self.status.set("Starting: " + selected + " -> " + self.listen.get() + ":" + self.port.get())
        self._log("Starting " + self.profile.get() + " proxy on " + selected)
        self.start_button.configure(state="disabled")
        self.stop_button.configure(state="normal")
        self._start_output_readers()
        self.after(500, self._poll_process)
        self.after(150, self._poll_output_queue)

    def _stop(self):
        if self.process and self.process.poll() is None:
            self.process.terminate()
            self._log("Stop requested")
        self.status.set("Stopped")
        self.com_state.set("COM: idle")
        self.tcp_state.set("TCP: idle")
        self.pda_state.set("PDA: not connected")
        self.start_button.configure(state="normal")
        self.stop_button.configure(state="disabled")

    def _close(self):
        self._stop()
        self.destroy()

    def _set_preferred_port(self, preferred):
        if self.detected_ports:
            self.serial.set(preferred if preferred in self.detected_ports else self.detected_ports[0])
        else:
            self.serial.set(preferred)

    def _show_port_error(self, message):
        details = message + "\n\nConnect the USB device, wait for Windows to create a COM port, then press Refresh."
        if self.detected_ports:
            details += "\n\nDetected COM ports: " + ", ".join(self.detected_ports)
        else:
            details += "\n\nDetected COM ports: none"
        self._log(message)
        messagebox.showerror("MeshPDA-CE USB Proxy", details)

    def _poll_process(self):
        if not self.process:
            return
        code = self.process.poll()
        if code is None:
            self.after(1000, self._poll_process)
            return
        self._poll_output_queue()
        self.status.set("Stopped")
        self.start_button.configure(state="normal")
        self.stop_button.configure(state="disabled")
        if code != 0:
            self._log("Proxy stopped with error code " + str(code))
            messagebox.showerror("MeshPDA-CE USB Proxy", "Proxy failed to start or stopped with an error.\n\nSee the log box for details.")
        else:
            self._log("Proxy stopped")

    def _reset_runtime_state(self):
        self.com_state.set("COM: opening")
        self.tcp_state.set("TCP: waiting")
        self.pda_state.set("PDA: not connected")
        self.reader_threads = []

    def _start_output_readers(self):
        if not self.process:
            return
        for stream in (self.process.stdout, self.process.stderr):
            if stream is None:
                continue
            thread = threading.Thread(target=self._read_stream, args=(stream,))
            thread.daemon = True
            thread.start()
            self.reader_threads.append(thread)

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
            self._process_proxy_line(line)
        if self.process and self.process.poll() is None:
            self.after(150, self._poll_output_queue)
        elif had_line:
            self.after(150, self._poll_output_queue)

    def _process_proxy_line(self, line):
        self._log(line)
        lower = line.lower()
        if "serial open" in lower:
            self.com_state.set("COM: open")
            self.status.set("COM open: " + self.serial.get())
        elif "listening on" in lower:
            self.tcp_state.set("TCP: listening")
            self.status.set("Proxy ready: " + self.listen.get() + ":" + self.port.get())
        elif "client connected" in lower:
            self.pda_state.set("PDA: connected")
            self.status.set("Connect success: PDA connected")
        elif "client disconnected" in lower:
            self.pda_state.set("PDA: disconnected")
            self.status.set("PDA disconnected; proxy still running")
        elif lower.startswith("error:") or "not available" in lower:
            self.com_state.set("COM: error")
            self.status.set("COM error")

    def _log(self, text):
        self.log_text.configure(state="normal")
        self.log_text.insert("end", text + "\n")
        self.log_text.see("end")
        self.log_text.configure(state="disabled")


if __name__ == "__main__":
    if len(sys.argv) > 1 and sys.argv[1] == "--proxy-child":
        proxy_main(sys.argv[2:])
    else:
        ProxyGui().mainloop()
