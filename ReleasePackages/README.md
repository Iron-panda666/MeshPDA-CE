# Release packages

## Current paired test build: A78

- [Download the complete A78 ZIP](MeshPDA-CE-Ver-03-A78-PacketForwardingInboxDrain.zip).
- This repository is private. Use the signed-in GitHub file page's download button; an anonymous raw URL returns 404. Actual authenticated A78 retrieval and SHA-256 match were verified on 2026-10-03.
- PDA: `03-A78`, assembly/file version `0.3.78.0`; root portable EXE and ARM CAB.
- M5StickC PLUS2: `A78`, separate WiFi-Bridge-BLE and BT-Bridge-BLE application images.
- Contents: instructions, release notes, source/build record, SHA-256 manifest, empty maps/log/data/backup folders and M5 UART-log folder.
- Exact current source anchor: annotated tag `meshpdace-A78`. The embedded `BUILD_RECORD.json` records the source commit and build input hashes. The packaging commit on `main` adds the ZIP after the source commit used for compilation.
- PDA, both M5 variants and CAB compile. An earlier Wi-Fi A78 build was flashed and a live PDA data session observed; the user reports online. The public rebuild has new binary hashes and has not been deployed. Fresh incoming channel messages, prolonged stability, BT mode and CAB installation remain pending. Compilation and transport acceptance are not confirmation of mesh delivery.
- Known defects remain: [stale node clock](https://github.com/Iron-panda666/MeshPDA-CE/issues/18) and [CAN Add only creates a local shortcut](https://github.com/Iron-panda666/MeshPDA-CE/issues/19).

## Retained downloads

Retain designated milestones A52/A54/A74 plus the latest three A-series builds A76/A77/A78. B-series debug builds are never published. A61/A63/A75 packages are superseded; their concise history remains in CHANGELOG and older tracked artifacts remain in Git history.

| Package | Retention and validation |
|---|---|
| [A52 - Full chooser/contact detail](MeshPDA-CE-Ver-03-A52-FullChooserContactDetail-Portable.zip) | Historical UI milestone; original portable package |
| [A54 - Legacy CF layout](MeshPDA-CE-Ver-03-A54-LegacyCfLayoutFix-Portable.zip) | Historical compatibility milestone; original portable package |
| [A74 - MeshCore Bluetooth bridge](MeshPDA-CE-Ver-03-A74-MeshCoreBluetoothBridge-Milestone.zip) | Named bridge milestone, replaces the former A64 package label; rebuilt paired hardware/CAB check pending |
| [A76 - Direct IP bridge connection](MeshPDA-CE-Ver-03-A76-DirectIpBridgeConnection.zip) | Previous Wi-Fi pair with user-confirmed contacts/channels, steady ON and responsive menus; historical local binaries without verified Git commit |
| [A77 - Node channel routing](MeshPDA-CE-Ver-03-A77-NodeChannelRouting.zip) | Retained test build; Wi-Fi connection and initial sync observed; fresh message delivery pending; historical local binaries without verified Git commit |
| [A78 - Packet forwarding/inbox drain](MeshPDA-CE-Ver-03-A78-PacketForwardingInboxDrain.zip) | Current test build; exact tagged source/build record; validation limits above |

A76-A78 bundles contain both firmware alternatives. Historical A74 contains the BT image; A52/A54 are older PDA-only packages. A74's CAB was corrected on 2026-10-03: it contained an A64 EXE despite its filename. It now contains the identical preserved portable A74 EXE. A76/A77 CABs were also repackaged from their preserved EXEs and byte-checked; their portable EXEs/firmware are unchanged. Do not infer matching firmware or source tags for earlier incomplete packages. CAB compilation is distinct from installation validation. GitHub Release publication is a separate action; the complete ZIPs are tracked here for direct repository download.

The [package SHA-256 manifest](SHA256SUMS.txt) covers all six retained ZIPs. Each paired ZIP also contains checksums of its individual files.

## Installation and safe updates

For A76-A78, extract the ZIP to the SD root:

```text
MeshPDACE.exe
maps/                           # user-supplied raster tiles
MeshPDA-CE/
  logs/  data/  backup/
  CAB/MeshPDA-CE-A78.ARM.CAB
  firmware/WiFi-Bridge-BLE/...bin
  firmware/BT-Bridge-BLE/...bin
  firmware/logs/
  README-A78.txt  RELEASE_NOTES-A78.txt
  BUILD_RECORD.json  SHA256SUMS.txt
```

Start the root EXE for a portable installation, or install the CAB to Program Files. Do not run both app copies. Preserve populated maps/logs/data/backup during updates. Packages never include personal logs, contact databases, channel keys, identity backups or map tiles.

Choose one M5 variant. BIN files are application images at offset `0x10000`, not merged full-flash images. Prefer PlatformIO upload from the matching source including the matching bootloader and partitions; preserve NVS/bonds. See [bridge setup](../docs/user-guides/BRIDGE_SETUP.md).

## Why the two Bluetooth stacks differ

Wi-Fi>Bridge>BLE uses NimBLE-Arduino as its BLE central. BT>Bridge>BLE needs Classic SPP to the PDA and BLE/GATT to the node simultaneously. Arduino BluetoothSerial requires Bluedroid, so BT mode uses Bluedroid for both roles on the shared ESP32 controller. It does not start independent NimBLE and Bluedroid hosts.

## History and offline maps

`CHANGELOG.md` is the concise chronological history; Git retains implementation details; `CODEX_HANDOFF.md` records engineering state and pending work. Both PDA and M5 share `A##`; PDA metadata encodes it as `0.3.##.0`. Internal B64-B74 failure classes are summarized in the [changelog](../CHANGELOG.md).

Offline maps use 256 x 256 raster tiles in `maps/{z}/{x}/{y}.jpg` or `.png`. Datasets are not bundled. See [offline maps](../docs/user-guides/OFFLINE_MAPS.md) and [map sources](../docs/user-guides/MAP_DATA_SOURCES.md).
