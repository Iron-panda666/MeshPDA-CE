# CF/BLE Serial Bridge docs

# DEVELOPMENT PAUSED

This documentation folder is kept as historical research only.

The CF/BLE Serial Bridge direction is currently superseded by the active firmware project:

```text
../../MeshPDA-Bridge-FW/
```

## Why this path is paused

The CompactFlash card approach would require too many hardware and driver assumptions before the bridge protocol is proven:

- Windows Mobile must enumerate the custom CF hardware as a usable `COMx` port.
- The project may need CF CIS/tuple and driver compatibility work.
- The CF bus, timing, IRQ, power, and protection design must be validated on real PDA hardware.
- A custom PCB would be needed before the software bridge behavior is stable.

The safer next step is to validate the bridge with external ESP32/M5StickC hardware first.

## Active replacement

Use `MeshPDA-Bridge-FW` for current bridge firmware development.

Planned first topology:

```text
PDA -> Wi-Fi AP or Bluetooth Classic SPP/COM
MeshPDA-Bridge / M5StickC
    -> Wi-Fi TCP first
Heltec V4 / Meshtastic
```

BLE and MeshCore bridge modes are later milestones.

## Historical note

Some older files in this folder are retained as early engineering notes. They should not be treated as the current implementation plan.
