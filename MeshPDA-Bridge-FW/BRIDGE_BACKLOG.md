# Bridge development status

The current release index is [`../ReleasePackages/README.md`](../ReleasePackages/README.md), the active project TODO is [`../TODO.md`](../TODO.md), and concise version history is in [`../CHANGELOG.md`](../CHANGELOG.md). This file records only current implementation and remaining work; the superseded B-series debugging notes are kept in Git history.

## Current field milestone

- PDA application: A64 (`0.3.64.0`).
- M5StickC PLUS2 image paired with it: `0.2.B74` (independent firmware numbering).
- User-confirmed route: PDA Bluetooth Classic SPP -> M5 -> BLE MeshCore companion.
- CAB was built, but installation from CAB was not separately verified.
- Wi-Fi > Bridge > BLE remains a separate NimBLE-Arduino path. BT > Bridge > BLE uses Bluedroid for both Classic SPP and BLE GATT because the PDA side requires Classic Bluetooth; separate hosts would compete for the ESP32 controller.

## Current firmware interfaces

- PlatformIO `m5stickc_plus2`: Wi-Fi TCP bridge with BLE central using NimBLE-Arduino 1.4.x.
- PlatformIO `m5stickc_plus2_bt_bridge`: Bluetooth Classic SPP plus Bluedroid BLE central/GATT.
- PDA data endpoint: Wi-Fi mode `192.168.77.1:4403`; command/status endpoint `192.168.77.1:4499`.
- M5 LCD shows PDA/link/node state, selected mode and TX/RX counters; `B SCAN` and `A MODE` hints appear in the footer.
- BT bridge supports MeshCore scan, connect, companion handshake, contact/message synchronization and bridge status. A64 bundle and checksums are in `ReleasePackages/`.

## Remaining work

- Validate CAB installation on the target PDA separately from the portable EXE path.
- Continue physical checks for long-running reconnects and session recovery; record PDA and M5 logs before diagnosing a regression.
- Keep testing the independent Wi-Fi/NimBLE and Bluetooth/Bluedroid routes when either is changed.
- Validate other bridge modes/protocols explicitly before describing them as supported; do not extrapolate MeshCore BT results to Meshtastic or BT_TCP.
- Improve app-side low-impact bridge status visibility and setup documentation as new work is accepted into `TODO.md`/GitHub Issues.

## Safe packaging rule

Publish only named feature milestones and the latest three A-series packages. Do not maintain temporary B-series PDA images as another release line. Keep the PDA A-series and M5 firmware version streams independent, and state which exact M5 image is in each bundle. On a Git milestone upload, build and inspect PDA EXE, CAB, M5 firmware and ZIP; include empty logs/data/maps/backup scaffolds, hashes, and honest hardware-validation notes.
