# Release packages

## Current paired build: A79 unified bridge milestone

- [Download the complete A79 ZIP](MeshPDA-CE-Ver-03-A79-UnifiedBridgeMilestone.zip).
- PDA: `03-A79`, assembly/file version `0.3.79.0`; portable EXE and matching ARM CAB.
- M5StickC PLUS2: `A79`, **one Unified application BIN** for all four A-button modes.
- Contains empty maps/log/data/backup/UART folders, instructions, release notes, source/build record and SHA-256 manifest.
- Exact source anchor: annotated tag `meshpdace-A79`, commit `4e54430dfe01222c4e109f69887674fd7bebb1fd`. `BUILD_RECORD.json` records the build commit and source-input hashes. The artifact commit follows the source commit on `main`.
- PDA EXE, unified M5 firmware and ARM CAB compile. CAB extraction matches the portable EXE byte-for-byte; archive manifests, A79 metadata and empty scaffold are verified.
- The repository is private: use the signed-in GitHub file page's download button. Anonymous raw links may return 404.
- Actual authenticated A79 GitHub ZIP retrieval and full SHA-256/member-manifest match were verified on 2026-10-04 (1,951,485 bytes).

The working internal B79 candidate was physically checked through WiFi>Bridge>BLE and BT>Bridge>BLE: contacts/channels/menu worked, A switched WiFi to BT without reboot, and the recorded UART checkpoint had 748 forwarded frames with zero queue/write failures. A79 rebuilds this source with public version metadata; it is not claimed byte-identical to the deployed B79 image. Git publication does not flash M5 or modify SD.

Fresh Public/#test replies, prolonged stability, reverse switching, TCP-target modes, exit/reconnect, Meshtastic regression and CAB installation remain pending. Node command acceptance does not prove RF delivery. Open defects/features: [clock #18](https://github.com/Iron-panda666/MeshPDA-CE/issues/18), [CAN Add #19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19), [Android channel reload #20](https://github.com/Iron-panda666/MeshPDA-CE/issues/20), [overheard repeats #21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21), [incoming replies #22](https://github.com/Iron-panda666/MeshPDA-CE/issues/22).

## Retained downloads

Milestones: **A52/A54/A74/A79**. Latest three: **A77/A78/A79**. Permanent exception: **A74 BT and A76/A77 Wi-Fi** images, ZIPs and source references are protected even outside rolling retention. See [ProtectedBaselines](ProtectedBaselines/README.md). Never overwrite them with a rebuild. No B-series packages are published.

| Package | Retention and validation |
|---|---|
| [A52 - Full chooser/contact detail](MeshPDA-CE-Ver-03-A52-FullChooserContactDetail-Portable.zip) | Historical UI milestone; PDA-only package |
| [A54 - Legacy CF layout](MeshPDA-CE-Ver-03-A54-LegacyCfLayoutFix-Portable.zip) | Historical compatibility milestone; PDA-only package |
| [A74 - MeshCore Bluetooth bridge](MeshPDA-CE-Ver-03-A74-MeshCoreBluetoothBridge-Milestone.zip) | Protected BT milestone; exact identity of preceding successful B74 field image is not established |
| [A76 - Direct IP bridge connection](MeshPDA-CE-Ver-03-A76-DirectIpBridgeConnection.zip) | Permanently protected Wi-Fi reference; user-confirmed connection, contacts/channels/menu |
| [A77 - Node channel routing](MeshPDA-CE-Ver-03-A77-NodeChannelRouting.zip) | Protected Wi-Fi reference and latest-three member; connection/initial sync observed |
| [A78 - Packet forwarding/inbox drain](MeshPDA-CE-Ver-03-A78-PacketForwardingInboxDrain.zip) | Previous tagged test build; historical transport validation limits remain in its notes |
| [A79 - Unified bridge milestone](MeshPDA-CE-Ver-03-A79-UnifiedBridgeMilestone.zip) | Current milestone; both BLE routes initially verified in its B79 candidate |

A76-A78 contain two historical firmware alternatives; A79 contains one unified firmware. A74 contains the BT image. A74/A76/A77 CABs were repackaged on 2026-10-03 and byte-checked against their respective portable EXEs; this is not installation validation. Historical A76/A77 Git source identities remain unknown. The [catalog SHA-256 manifest](SHA256SUMS.txt) covers all seven retained ZIPs; each paired ZIP has individual checksums. Older versions remain in Git history.

## A79 installation

Extract to the SD root:

```text
MeshPDACE.exe
maps/
MeshPDA-CE/
  logs/  data/  backup/
  CAB/MeshPDA-CE-A79.ARM.CAB
  firmware/Unified/MeshPDA-Bridge-FW-A79-M5StickC-PLUS2-Unified.bin
  firmware/logs/
  README-A79.txt  RELEASE_NOTES-A79.txt
  BUILD_RECORD.json  SHA256SUMS.txt
```

Run the root EXE, or install the CAB to Program Files; do not run both app copies. Preserve populated maps/logs/data/backup when updating. No personal configuration, channel keys, contacts, logs or map tiles are included.

The BIN is an application image at `0x10000`, not a merged full-flash image. Prefer PlatformIO upload from the matching source with its matching bootloader/partitions; preserve NVS/bonds. M5 A selects WiFi/BT PDA transport and BLE/TCP target transport without reflashing. Both BLE paths use Bluedroid; Classic SPP starts when needed. See [bridge setup](../docs/user-guides/BRIDGE_SETUP.md).

GitHub Release publication is separate from this tracked repository download. `CHANGELOG.md` owns concise version history; `CODEX_HANDOFF.md` owns current engineering notes. Offline raster tiles are user-supplied: [maps](../docs/user-guides/OFFLINE_MAPS.md), [licensed sources](../docs/user-guides/MAP_DATA_SOURCES.md).
