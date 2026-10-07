# CF card development starting point

This document is a starting checklist for a separate CF card project for the HP iPAQ hx4700. The goal is not miniaturization yet, but to validate communication, power and a practical architecture.

## Main direction

- The PDA communicates through CompactFlash.
- The CF section must be a real I/O/serial device that Windows Mobile exposes as `COMx`.
- During development, connect an ESP32 behind the CF serial section:
  - ESP32 offers low power, BLE, Wi-Fi and straightforward firmware development.
  - Raspberry Pi is only a laboratory fallback for quick Linux library tests.
- USB-A and USB-C are development connectors for power, debug and optional USB peripherals.
- The first prototype can use a breadboard, perfboard or a large test PCB.
- Practical Rev. A direction: ESP32-S3 DevKit, but only behind the CF serial/UART section. Do not connect ESP32 directly to the CF parallel bus.

## Rev. A mechanical design

- Size is not a constraint yet.
- The CF section can be a small plug-in part for the PDA.
- Larger electronics can be placed outside the CF area and connected by cable.
- Practical form factors:
  - Small external box on a cable.
  - Rear PDA enclosure.
  - Magnetically attached module, similar in principle to MagSafe.
  - Laboratory board on a desk with a CF extender.
- A CF-only final form factor is a later Rev. C/D goal.

## Data path options

| Option | Data path | Why consider it |
|---|---|---|
| ESP32 BLE bridge | `PDA -> CF COMx -> ESP32 -> BLE -> Heltec` | Closest to the original Meshtastic idea |
| ESP32 Wi-Fi bridge | `PDA -> CF COMx -> ESP32 -> Wi-Fi` | Simpler network tests and TCP/UDP gateway |
| ESP32 USB debug | `PDA -> CF COMx -> ESP32 -> USB-C debug` | Useful diagnostics without a radio |
| Raspberry Pi fallback | `PDA -> CF COMx -> RPi -> Wi-Fi/BLE/USB` | Laboratory validation of Linux libraries only |
| Externally powered USB hub | `USB host -> powered hub -> peripherals` | Only if USB host mode is actually needed |

## Power questions

- The ESP32 may be powered from the PDA CF slot, but this must be measured.
- Do not plan to power Raspberry Pi from CF; use it only as an externally powered laboratory test.
- Prefer an externally powered USB hub.
- Initially, measure PDA CF VCC through a current-sense resistor.
- Rev. A needs selectable power sources:
  - `CF`
  - `USB-C`
  - `OFF`
  - Optional separate ESP power
- Protection and measurement are required: polyfuse/fuse, TVS/ESD protection, power mux or ideal diode, and current measurement.

## Software and firmware

- PDA:
  - First test `COMx` with a terminal.
  - Then use a small test program to open the port and perform loopback.
  - Later add the MeshPDA-CE `CONNECT -> SERIAL/COM` transport.
- ESP32:
  - UART echo and logging over USB.
  - BLE scan/connect.
  - Wi-Fi test.
  - `UART <-> BLE` or `UART <-> TCP/UDP` bridge.
  - Configuration through a debug console.
- Optional Raspberry Pi laboratory path:
  - Serial daemon over `/dev/tty*`.
  - Linux Wi-Fi/BLE/USB libraries.
  - systemd gateway service.
  - Logging and configuration over SSH or a local console.

## Initial validation steps

1. Check whether the hx4700 exposes an existing CF serial card as `COMx`.
2. Measure CF-slot voltage and available current with a card inserted.
3. Bring up ESP32 UART echo from a PC independently.
4. Bring up ESP32 BLE/Wi-Fi tests independently.
5. Keep Rev. A ESP32-first; use RPi only if ESP libraries block a test.
6. Design a breadboard/lab setup with separate power and test points.
7. Connect the CF serial section to the bridge only after these checks.
8. Keep the wiring proposal in `docs/breadboard-esp32-prototype.md`.

## Open decisions

- Which ESP32 module should be primary: C3, S3, or S2/S3 for USB?
- Should BLE Meshtastic or a general Wi-Fi/USB gateway be tested first?
- How much current can the hx4700 CF slot supply reliably?
- Is there a CF serial card the hx4700 can recognize without a custom driver?
- Should the external module be cabled, attached to the back, or magnetic?
