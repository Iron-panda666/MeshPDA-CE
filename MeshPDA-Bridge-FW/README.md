# MeshPDA-Bridge firmware

ESP32 bridge firmware for M5StickC PLUS2/PLUS hardware. The paired PDA and M5 use the same A-series release identifier. The current A78 test build reports `A78` on the M5; the PDA file/assembly version is `0.3.78.0`.

## Build environments

- `m5stickc_plus2`: Wi-Fi TCP bridge with BLE central using NimBLE-Arduino (`h2zero/NimBLE-Arduino` 1.4.x).
- `m5stickc_plus2_bt_bridge`: Bluetooth Classic SPP for the Windows Mobile PDA plus BLE central/GATT for a MeshCore companion, both using Bluedroid.

The BT environment shares Bluedroid because Arduino `BluetoothSerial` requires Classic Bluetooth and Bluedroid can also perform BLE central/GATT work. It does not run an independent NimBLE host on the same controller.

Build both A78 M5 PLUS2 paths:

```powershell
py -m platformio run -e m5stickc_plus2 -e m5stickc_plus2_bt_bridge
```

The environment pins Arduino ESP32 core 2.0.17 and runs `scripts/instrument_bt_gap.py` to apply idempotent diagnostics, timeout guards, and scan-response name merging to the local framework copy. Output is in `.pio/build/m5stickc_plus2_bt_bridge/`.

## Version and device status

The A78 PDA/M5 test pair and checksums are listed in the [release index](../ReleasePackages/README.md). Both variants compile; an earlier Wi-Fi A78 build was flashed and a live PDA session observed. The public rebuild has new hashes and is not deployed. Fresh incoming messages, prolonged stability, BT A78 and CAB installation remain unverified. The package records the exact source commit and pinned build inputs; see `../tools/build_release.ps1`.

For UART logging, use 115200 baud and the assigned COM port. Disable DTR/RTS if possible to avoid resetting the M5 when opening the monitor. Close the monitor before flashing. Remove addresses, contact/node data, passkeys and Wi-Fi credentials from logs before sharing.

See the root [README](../README.md), [developer setup](../docs/development/SETUP.md), [handoff](../CODEX_HANDOFF.md), and [release index](../ReleasePackages/README.md).
