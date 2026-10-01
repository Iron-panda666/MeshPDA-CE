# MeshPDA-CE

MeshPDA-CE is a lightweight Windows Mobile 5/6 client for HP iPAQ hx4700-class PDAs and Honeywell Dolphin devices. MeshCore is the current development focus; Meshtastic remains supported.

## Current milestone

The current PDA version is **A64** (`0.3.64.0`), paired with M5StickC PLUS2 firmware **0.2.B74**. These are separate version streams: A64 identifies the PDA app, while 0.2.B74 identifies the M5 image tested with it. The user confirmed successful field operation of the PDA Bluetooth SPP -> M5 -> MeshCore BLE path. CAB installation was not separately tested.

Download the [A64 + M5 firmware ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A64-MeshCoreBluetoothBridge-Milestone.zip). It includes the portable PDA executable, ARM CAB, matching M5 firmware, log/data/maps/backup folder scaffolding and instructions. The package index lists the current build and retained milestones: [ReleasePackages/README.md](ReleasePackages/README.md).

Temporary PDA builds B64–B74 were debugging steps leading to A64. They are summarized as history and are not maintained as a parallel release series. Retain named feature milestones and the latest three A-series packages.

## Bluetooth bridge paths

```text
Wi-Fi>Bridge>BLE: PDA --Wi-Fi/TCP--> M5 --NimBLE-Arduino BLE--> MeshCore node
BT>Bridge>BLE:   PDA --Bluetooth Classic SPP--> M5 --Bluedroid BLE/GATT--> MeshCore node
```

The Wi-Fi route uses NimBLE-Arduino (`h2zero/NimBLE-Arduino` 1.4.x) as a compact BLE central. The BT route must provide Bluetooth Classic SPP for the PDA and BLE central/GATT for the node at the same time. `BluetoothSerial` requires Bluedroid, so that route shares Bluedroid for both Classic and BLE rather than running a second, competing Bluetooth host stack. Build the PLUS2 BT route with PlatformIO environment `m5stickc_plus2_bt_bridge`.

## Repository layout

- `MeshPDA-CE/` - PDA client, .NET Compact Framework 3.5.
- `MeshPDA-Bridge-FW/` - M5StickC PLUS/PLUS2 ESP32 firmware.
- `ReleasePackages/` - tracked downloadable packages and their index.
- `tools/` - PC-side serial/TCP, MeshCore and Meshtastic helpers.
- `docs/DEVELOPMENT_SETUP.md` - setup and build steps for another Windows PC.
- `CODEX_HANDOFF.md` - concise current-state handoff for the next work session.
- `CHANGELOG.md` - concise milestones and historical decisions.

## Build

The PDA requires Visual Studio 2008, the Windows Mobile 6 Professional SDK and .NET Compact Framework 3.5 development tools. Modern .NET alone cannot build this legacy target. See [development setup](docs/DEVELOPMENT_SETUP.md).

M5 firmware uses PlatformIO and Arduino ESP32 core 2.0.17. Select the environment matching the bridge path; the BT environment applies repeatable diagnostics and BLE scan-name patches to its local framework package during build.

## Documentation

- [Release package index](ReleasePackages/README.md)
- [Changelog](CHANGELOG.md)
- [Development workflow](docs/DEVELOPMENT_WORKFLOW.md)
- [Development setup](docs/DEVELOPMENT_SETUP.md)
- [Offline maps](docs/OFFLINE_MAPS.md)

Map tiles, private logs, contact stores and credentials do not belong in Git or release ZIPs. Package scaffolding contains instructions only.
