# MeshPDA-Bridge-FW

ESP32 bridge firmware for M5StickC PLUS2/PLUS hardware. The current PDA milestone A64 was field-used with PLUS2 image `0.2.B74`; PDA and firmware versions are independent.

## Bridge paths

- `m5stickc_plus2`: Wi-Fi TCP bridge with BLE central using NimBLE-Arduino (`h2zero/NimBLE-Arduino` 1.4.x).
- `m5stickc_plus2_bt_bridge`: Bluetooth Classic SPP for the Windows Mobile PDA plus BLE central/GATT for a MeshCore companion, both using the Bluedroid stack.

The SPP route uses Bluedroid because Arduino `BluetoothSerial` depends on Classic Bluetooth. Bluedroid also owns BLE central operations in that environment. Running NimBLE-Arduino and Bluedroid as independent hosts would make both compete for the ESP32 Bluetooth controller. The Wi-Fi route has no Classic SPP requirement and keeps the smaller NimBLE stack.

Build the BT environment from this directory:

```powershell
py -m platformio run -e m5stickc_plus2_bt_bridge
```

The build pins Arduino ESP32 core 2.0.17 and uses `scripts/instrument_bt_gap.py` to apply repeatable diagnostics, timeout guards and scan-response name merging to that local framework copy. The script is idempotent. Firmware output is in `.pio/build/m5stickc_plus2_bt_bridge/`.

## Version and validation

Current PDA bundle: [A64 + M5 0.2.B74](../ReleasePackages/MeshPDA-CE-Ver-03-A64-MeshCoreBluetoothBridge-Milestone.zip). The A64 user field check succeeded for the PDA SPP -> M5 -> MeshCore BLE path. CAB installation has not been separately verified. Temporary PDA labels B64–B74 describe the debugging history; do not package them as a current parallel PDA release line.

For UART logging, use 115200 baud and the COM port actually assigned by the PC. Set serial DTR/RTS low/disabled when the monitor supports it, to avoid resetting the M5 on port open. Close the monitor before flashing. Scrub addresses, passkeys, node/contact data and Wi-Fi credentials from logs before sharing.

Full PDA/M5 setup, release inventory and version policy are documented in the root [README](../README.md), [handoff](../CODEX_HANDOFF.md) and [ReleasePackages index](../ReleasePackages/README.md).
