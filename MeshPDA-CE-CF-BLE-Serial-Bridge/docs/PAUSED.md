# DEVELOPMENT PAUSED

## CF/BLE Serial Bridge is superseded by MeshPDA-Bridge-FW

This project path is currently paused.

Active work moved to:

```text
../../MeshPDA-Bridge-FW/
```

## Reason

The original idea was to build a CompactFlash-based BLE/serial adapter so that Windows Mobile would see the hardware as a normal `COMx` serial port.

That remains technically interesting, but it is not the best first implementation path because it depends on several high-risk unknowns:

- real CompactFlash I/O hardware design;
- Windows Mobile `COMx` enumeration;
- possible CF CIS/tuple and driver compatibility work;
- old-PDA power, timing, IRQ, and protection validation;
- custom PCB work before the bridge protocol is proven.

## Current replacement plan

The current practical bridge path is:

```text
PDA -> MeshPDA-CE
    -> Wi-Fi AP or Bluetooth Classic SPP/COM
MeshPDA-Bridge-FW / M5StickC
    -> Wi-Fi TCP first
    -> BLE later
Heltec V4 / Meshtastic
```

This keeps development testable with off-the-shelf hardware before returning to any custom CF card design.

## Status

```text
CF/BLE Serial Bridge: PAUSED
Replacement: MeshPDA-Bridge-FW
Role of this folder: archived research notes
```
