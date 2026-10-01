# Release packages

## Current package

**A64 is the current PDA milestone.** It is paired with M5 firmware `0.2.B74`; the devices keep independent version numbers.

- [Download MeshPDA-CE A64 + M5 0.2.B74](MeshPDA-CE-Ver-03-A64-MeshCoreBluetoothBridge-Milestone.zip)
- PDA: `0.3.64.0`, portable executable and ARM CAB.
- M5StickC PLUS2: `0.2.B74`, BT>Bridge>BLE firmware.
- The ZIP includes a PDA folder scaffold (`logs`, `data`, `backup`, `maps`), M5 UART log folder, flashing notes, release notes and SHA-256 manifest.
- Validation: the user confirmed successful field operation of this version. PDA portable app and M5 firmware were used together. CAB was built for distribution; CAB installation was not separately field-tested.
- ZIP SHA-256: `EA2CFC04FEF8C2A2DD16D5B14302639DEDD94E4D8EDDB4D0BE906283B1524E9A`.
- Included M5 field image SHA-256: `76BE853982050A3F2B2223688BAC4B3972D7045818E615BF7BCF401291840A69`.

## Why the two bridge paths use different Bluetooth stacks

`Wi-Fi>Bridge>BLE` keeps Wi-Fi on the M5 and uses **NimBLE-Arduino** (`h2zero/NimBLE-Arduino` 1.4.x) as its BLE central. This smaller BLE stack suits the Wi-Fi bridge's original operating mode.

`BT>Bridge>BLE` must serve the PDA's **Bluetooth Classic SPP** connection and be a BLE central to the MeshCore node at the same time. The ESP32 Arduino build uses Bluedroid for Classic Bluetooth (`BluetoothSerial`) and shares that Bluedroid host for BLE scanning and GATT. NimBLE-Arduino cannot provide the Classic SPP side, so the BT bridge uses Bluedroid for both Bluetooth roles instead of running two competing Bluetooth host stacks. The paths select separate PlatformIO environments; the BT environment is `m5stickc_plus2_bt_bridge`.

## Retained downloads

Keep the two feature milestones and the latest three A-series packages. Older B-numbered work was the investigation history that led to A64; it is not a maintained release line.

| PDA package | Why retained | M5 firmware |
|---|---|---|
| [A52 Full chooser and contact detail](MeshPDA-CE-Ver-03-A52-FullChooserContactDetail-Portable.zip) | UI architecture milestone | — |
| [A54 Legacy CF layout fix](MeshPDA-CE-Ver-03-A54-LegacyCfLayoutFix-Portable.zip) | Windows Mobile compatibility milestone | — |
| [A61 SD log and contact store diagnostics](MeshPDA-CE-Ver-03-A61-SdLogAndContactStoreDiagnostics-Test.zip) | Latest-three history | — |
| [A63 Centered map contact preview](MeshPDA-CE-Ver-03-A63-CenteredMapContactPreview-Test.zip) | Latest-three history | — |
| [A64 MeshCore Bluetooth bridge](MeshPDA-CE-Ver-03-A64-MeshCoreBluetoothBridge-Milestone.zip) | Current validated milestone | `0.2.B74` |

The latest-three set advances with each new A-series PDA milestone. Keep only those three plus explicitly designated milestones. Do not maintain B-series PDA packages as parallel downloads; historical source commits remain in Git.

## B-series development history

The temporary B64–B74 PDA labels were used while investigating PDA SPP, pairing, BLE scan/connect, MeshCore readiness and payload framing. Those experiments surfaced several runtime and compatibility failures before the successful field build. They are one closed development episode, not a supported release branch. The final PDA executable is published as A64; M5 firmware keeps its independent `0.2.B74` identifier to match the image tested on the device.

## Package contents and safe updates

Each portable package provides `MeshPDACE.exe`, `maps/README.txt`, `logs/README.txt`, `data/README.txt` and `backup/README.txt`. The A64 bundle also includes the matching M5 image and UART-log scaffold, the CAB, release notes, flashing guidance and checksums. No private logs, contact databases or map tiles are included.

Extract the portable application into `\Storage Card\MeshPDA-CE` (or another chosen folder). When updating an existing PDA installation, keep its `maps`, `logs`, `data` and `backup` folders; replace only the executable as appropriate.

## Map data

MeshPDA-CE reads local 256 x 256 raster tiles from `maps/{z}/{x}/{y}.jpg` or `.png`. Map datasets are not bundled. See [offline maps](../docs/OFFLINE_MAPS.md) and [map data sources](../docs/MAP_DATA_SOURCES.md).
