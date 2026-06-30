# MeshPDA-CE CF/BLE Serial Bridge

# DEVELOPMENT PAUSED

## This hardware direction is currently paused and superseded by `MeshPDA-Bridge-FW`.

The original CF/BLE Serial Bridge idea was a hardware-heavy adapter project for HP iPAQ hx4700 / Windows Mobile devices. The goal was to make the PDA see a custom CompactFlash serial device (`COMx`) and then use an ESP32 behind that serial interface as a BLE/Wi-Fi bridge.

That direction is currently **paused** because it requires several risky hardware/driver steps:

- a real CompactFlash I/O design, not just using CF as a physical holder;
- a CF serial/UART device that Windows Mobile can enumerate as `COMx`;
- possible CIS/tuple/driver compatibility work;
- CF bus timing and power validation on old PDA hardware;
- custom PCB work before the software bridge behavior is even proven.

For the next development stage we are using a simpler external bridge instead:

```text
MeshPDA-Bridge-FW/
  PlatformIO firmware for M5StickC / ESP32-PICO
```

Current preferred bridge concept:

```text
PDA -> Wi-Fi AP or Bluetooth Classic SPP/COM
MeshPDA-Bridge / M5StickC
    -> Wi-Fi TCP first
    -> BLE later
Heltec V4 / Meshtastic
```

This lets us validate the communication model before returning to any custom CF hardware.

## Replacement project

Use:

- [`../MeshPDA-Bridge-FW/`](../MeshPDA-Bridge-FW/) for active firmware work.
- [`docs/m5stickc-bridge-plan.md`](docs/m5stickc-bridge-plan.md) for the bridge plan.

## Current decision

The CF/BLE Serial Bridge remains as archived research and design notes only.

It may become relevant again later if:

- a known-good CF serial card/driver path is confirmed;
- the M5StickC bridge protocol is stable;
- direct `COMx` transport becomes more important than Wi-Fi AP / Bluetooth SPP.

Until then, active work should happen in `MeshPDA-Bridge-FW`.

## Historical documents

These documents are retained as historical engineering notes:

- [docs/PAUSED.md](docs/PAUSED.md) - current pause/superseded notice.
- [docs/m5stickc-bridge-plan.md](docs/m5stickc-bridge-plan.md) - current active bridge plan.
- [docs/development-start.md](docs/development-start.md) - original Rev. A start notes.
- [docs/architecture.md](docs/architecture.md) - original CF/UART/ESP architecture notes.
- [docs/cf-interface.md](docs/cf-interface.md) - CompactFlash interface notes.
- [docs/cf-uart-chip-options.md](docs/cf-uart-chip-options.md) - CF/UART chip options.
- [docs/power-and-protection.md](docs/power-and-protection.md) - power/protection notes.
- [docs/bom-draft.md](docs/bom-draft.md) - rough Rev. A bill of materials.
- [docs/breadboard-esp32-prototype.md](docs/breadboard-esp32-prototype.md) - breadboard/large prototype notes.
- [docs/firmware-roadmap.md](docs/firmware-roadmap.md) - original firmware roadmap.

## Status summary

```text
CF/BLE Serial Bridge: PAUSED
Replacement: MeshPDA-Bridge-FW
Reason: reduce hardware/driver risk and validate bridge behavior first
```
