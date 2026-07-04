#!/usr/bin/env python3
"""Small Windows GUI launcher for the MeshPDA-CE USB proxy."""

import os
import subprocess
import sys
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

        self.profile = tk.StringVar(value="meshtastic")
        self.serial = tk.StringVar(value="COM3")
        self.listen = tk.StringVar(value="127.0.0.1")
        self.port = tk.StringVar(value="4403")
        self.baud = tk.StringVar(value="115200")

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

    def _refresh_ports(self):
        ports = []
        if list_ports:
            ports = [port.device for port in list_ports.comports()]
        if not ports:
            ports = ["COM3", "COM4"]
        self.serial_box["values"] = ports
        if self.serial.get() not in ports:
            self.serial.set(ports[0])

    def _profile_changed(self):
        if self.profile.get() == "meshcore":
            self.serial.set("COM4")
            self.port.set("4404")
        else:
            self.serial.set("COM3")
            self.port.set("4403")

    def _start(self):
        if self.process and self.process.poll() is None:
            return
        proxy_args = [
            "--profile", self.profile.get(),
            "--serial", self.serial.get(),
            "--baud", self.baud.get(),
            "--listen", self.listen.get(),
            "--port", self.port.get(),
            "--verbose",
        ]
        if getattr(sys, "frozen", False):
            args = [sys.executable, "--proxy-child"] + proxy_args
        else:
            args = [sys.executable, PROXY] + proxy_args
        try:
            self.process = subprocess.Popen(args, cwd=os.path.dirname(ROOT))
        except Exception as exc:
            messagebox.showerror("MeshPDA-CE USB Proxy", str(exc))
            return
        self.status.set("Running: " + self.serial.get() + " -> " + self.listen.get() + ":" + self.port.get())
        self.start_button.configure(state="disabled")
        self.stop_button.configure(state="normal")

    def _stop(self):
        if self.process and self.process.poll() is None:
            self.process.terminate()
        self.status.set("Stopped")
        self.start_button.configure(state="normal")
        self.stop_button.configure(state="disabled")

    def _close(self):
        self._stop()
        self.destroy()


if __name__ == "__main__":
    if len(sys.argv) > 1 and sys.argv[1] == "--proxy-child":
        proxy_main(sys.argv[2:])
    else:
        ProxyGui().mainloop()
