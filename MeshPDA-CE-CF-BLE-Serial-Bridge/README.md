# MeshPDA-CE CF/BLE Serial Bridge

This hardware project is paused. Active bridge work uses the external [M5StickC bridge](../MeshPDA-Bridge-FW/) instead.

The CF idea was to give an hx4700 a real CompactFlash serial device (`COMx`) with an ESP32 behind it. It still needs working CF I/O hardware, Windows Mobile UART enumeration, CIS/driver compatibility and power/timing validation. Building a PCB before proving those parts would make the communication work harder to diagnose.

The external M5 lets us test the PDA protocol using Wi-Fi or Bluetooth SPP first. See its current README for supported modes; the old CF notes' “TCP first, BLE later” sequence describes the original plan.

We can return to CF after a known-good serial-card/driver path is established and the external bridge is stable. Until then this folder is engineering research, not a build-ready adapter.

## Original notes

- [Pause notice](docs/PAUSED.md)
- [M5 bridge plan](docs/m5stickc-bridge-plan.md)
- [Rev. A start notes](docs/development-start.md)
- [Architecture](docs/architecture.md)
- [CF interface](docs/cf-interface.md)
- [UART chip options](docs/cf-uart-chip-options.md)
- [Power and protection](docs/power-and-protection.md)

- [BOM draft](docs/bom-draft.md)
- [Breadboard ESP32 prototype](docs/breadboard-esp32-prototype.md)
- [Firmware roadmap](docs/firmware-roadmap.md)
