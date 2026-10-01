# Changelog

## MeshPDA-CE Ver. 03-A64 / M5 Bridge 0.2.B74 - MeshCoreBluetoothBridgeMilestone

Date: 2026-10-01

- PDA version is `03-A64` / `0.3.64.0`; M5 PLUS2 firmware is independently `0.2.B74`.
- Closes the temporary B64–B74 investigation as one milestone: PDA Bluetooth Classic SPP -> M5 -> BLE MeshCore companion. The user confirmed successful field operation.
- Retains B74 scan-response name merging, M5 `B SCAN` / `A MODE` footer hints, compact map GPS/scale cells and corrected MeshCore DeviceInfo path-hash readback.
- `Wi-Fi>Bridge>BLE` uses NimBLE-Arduino for its BLE central. `BT>Bridge>BLE` uses Bluedroid for both Classic SPP and BLE GATT because the PDA endpoint requires the Classic stack; separate NimBLE and Bluedroid hosts would compete for the ESP32 Bluetooth controller.
- The distributable ZIP includes PDA executable, ARM CAB, matching M5 firmware, empty log/data/map/backup scaffolding, instructions and checksums. CAB installation was not separately field-tested.

## B64-B74 PDA investigation (historical, closed)

Temporary B64–B74 PDA builds diagnosed Bluetooth pairing, scan/connect readiness, SPP idle reads, MTU/notification framing, MeshCore DeviceInfo decoding, scan-response names and compact UI layout. The sequence included failed and intermediate builds before the successful field configuration. These version labels are retained as history only; A64 is the maintained PDA milestone. Firmware keeps its independent M5 image identifier.

## Earlier retained milestones

### Ver. 03-A63 - CenteredMapContactPreview

Centered the MeshCore contact preview on the map viewport and made map coordinate/scale cards more readable.

### Ver. 03-A61 - SdLogAndContactStoreDiagnostics

Improved PDA SD logging and contact-store save/retry diagnostics; the reviewed session synced and saved 199 unique contacts.

### Ver. 03-A54 - LegacyCfLayoutFix

Fixed legacy Compact Framework layout behavior for Windows Mobile devices.

### Ver. 03-A52 - FullChooserContactDetail

Added the full-client chooser and lightweight scrollable contact detail view.

Earlier implementation detail remains in Git history; `ReleasePackages/README.md` lists which historic downloads are retained.
