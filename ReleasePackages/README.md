# Release packages

## Current working build: A116

PDA `03-A116` / `0.3.116.0` and unified M5 `A116` are deployed and the user promoted this pair to the working main reference on 2026-10-14. Source is on `main`; see [working scope](../docs/development/A116_WORKING.md) and [deployment evidence](../docs/development/A116_PAIRED_BUILD.md). This source/reference promotion creates no new CAB/ZIP/tag/GitHub Release. The following downloadable A87 and earlier artifacts are retained rollback references; their identities and checksums are unchanged.

## Previous A87 working milestone — retained rollback

- [Complete A87 ZIP](MeshPDA-CE-Ver-03-A87-Working.zip), [GitHub Release](https://github.com/Iron-panda666/MeshPDA-CE/releases/tag/meshpdace-A87).
- PDA `03-A87` / `0.3.87.0`; one unified PLUS2 M5 application reports A87. Working/A-series designation requested by the user; no B87 binary is distributed.
- Includes B83-B86 lock, PIN/keyboard, node channels and Room work, plus self-advert Zero Hop/Flood, sender contact/message actions and centered map counts.
- EXE, matching ARM CAB, M5 BIN, bundled user guides, BUILD_RECORD and SHA-256 manifest. No maps or private files. Annotated tag `meshpdace-A87` identifies the exact build source.
- This repository/Release remains **private**. Existing B84/B86 M5 supports the new PDA features; A87 M5 changes version metadata only. This publication does not update SD/M5. Last deployment remains B86.
- [A87 scope and device acceptance](../docs/development/A87_WORKING.md), [advert/chat guide](../docs/user-guides/ADVERT_AND_CONTACT_ACTIONS.md). Compilation/packaging and prior user hardware reports are recorded separately.
- Built from `c002532ee8752d779647d15cd1c84794e7b4a2c1`; ZIP 2,010,189 bytes, SHA256 `c407c1055d19ab939d2ba6b57f79706c4340564ad93ec6cd5cb2cfd566306f64`. EXE/M5/CAB compile; CAB embeds the identical EXE and all ZIP members match the manifest.
- Authenticated downloads from main and the normal A87 Release matched the ZIP hash on 2026-10-05. Main/development refs and the annotated source tag were verified. Visibility remains private.

## Previous A82 clock, chat and contact update

- [Download the complete A82 ZIP](MeshPDA-CE-Ver-03-A82-ClockChatContact.zip).
- PDA: `03-A82`, assembly/file `0.3.82.0`; portable EXE and matching ARM CAB.
- M5StickC PLUS2: `A82`, one Unified application BIN for all four A-button modes.
- Includes empty maps/log/data/backup/UART folders, instructions, release notes, source/build record and SHA-256 manifest. No personal files or map tiles.
- Exact source anchor: annotated tag `meshpdace-A82`; BUILD_RECORD.json stores the complete commit and input hashes. Artifact publication follows the source commit.
- Build source: `ccdcd903b9888eaef663d4ecb9cccd778e905053`. ZIP: 1,963,208 bytes, SHA256 `6a7c463d37eae45aa37554e8c12f2559156ec492a4d9a0109b130eec7a74c75e`. EXE, unified M5 and CAB compiled; extracted CAB bytes match the portable EXE. The complete manifest/scaffold and all23 historical/protected files were checked unchanged.
- The repository is private: use the signed-in file page's download button. Anonymous raw links can return 404.
- [GitHub prerelease A82](https://github.com/Iron-panda666/MeshPDA-CE/releases/tag/meshpdace-A82) has the same ZIP and checksum asset. On2026-10-04 authenticated downloads from both main/ReleasePackages and the Release matched the full ZIP hash; repository members/manifests matched the local package. Both repositories remain private.

A82 includes standard-node MTU compatibility, PDA UTC read/set/readback, BM8563 backup mirroring, MSG hardware/touch scrolling, selected-contact transfer and direct-send failure/ACK routing. Incoming bubbles retain correct sender timestamps; our own timestamps use PDA local/UTC without the stale node offset. See the [user guide](../docs/user-guides/CLOCK_AND_MESSAGES.md).

The user reports current hardware after B82 preparation. A82 changes distribution metadata and rebuilds; it is not claimed byte-identical to B82 or deployed by this publication. Initial B80 BT connection/contact/channel checks passed, and joint captures plus SD DEV confirmed fresh Public/#test parsing. New A82 clock/SNTP/RTC/GPS, DM/contact-transfer, prolonged/reverse-switch/TCP-target/exit/CAB checks remain separate. Node acceptance is not proof of RF delivery.

## Retained downloads

A116 is the current working source/device pair; the newest retained downloadable product package is A87. B90-B93 are source-only development candidates; B-series binaries are not distributed. A82 and protected reference packages remain byte-identical. The older A78 ZIP leaves the current catalog; it remains in Git history and its historical build notes.

Milestones: **A52/A54/A74/A79/A82/A87**. Latest three paired builds: **A79/A82/A87**. Permanent exceptions: A74 BT and A76/A77 Wi-Fi images, ZIPs and source references remain protected. See [ProtectedBaselines](ProtectedBaselines/README.md). No B-series package is distributed.

| Package | Retention and validation |
|---|---|
| [A52 - Full chooser/contact detail](MeshPDA-CE-Ver-03-A52-FullChooserContactDetail-Portable.zip) | Historical UI milestone; PDA-only |
| [A54 - Legacy CF layout](MeshPDA-CE-Ver-03-A54-LegacyCfLayoutFix-Portable.zip) | Historical compatibility milestone; PDA-only |
| [A74 - MeshCore Bluetooth bridge](MeshPDA-CE-Ver-03-A74-MeshCoreBluetoothBridge-Milestone.zip) | Protected BT milestone; preceding B74 field-image identity is not established |
| [A76 - Direct IP bridge connection](MeshPDA-CE-Ver-03-A76-DirectIpBridgeConnection.zip) | Permanently protected Wi-Fi reference |
| [A77 - Node channel routing](MeshPDA-CE-Ver-03-A77-NodeChannelRouting.zip) | Permanently protected Wi-Fi reference |
| [A79 - Unified bridge milestone](MeshPDA-CE-Ver-03-A79-UnifiedBridgeMilestone.zip) | Retained milestone; both BLE routes initially checked in B79 |
| [A82 - Clock, chat and contacts](MeshPDA-CE-Ver-03-A82-ClockChatContact.zip) | Previous retained milestone; individual device checks recorded above |
| [A87 - Working](MeshPDA-CE-Ver-03-A87-Working.zip) | Older working rollback; advert/UI checks recorded in A87 notes |

A76-A78 contain historical alternative firmware images; A79/A82 contain one unified image. Historical packages are immutable. A74/A76/A77 source gaps and CAB validation limits remain in their build notes. The [catalog SHA-256 manifest](SHA256SUMS.txt) covers all retained ZIPs. Older source versions remain in Git history.

## Installation

Extract to the SD root:

```text
MeshPDACE.exe
maps/
MeshPDA-CE/
  maps/  logs/  data/  backup/  UART/
  CAB/MeshPDA-CE-A87.ARM.CAB
  firmware/Unified/MeshPDA-Bridge-FW-A87-M5StickC-PLUS2-Unified.bin
  firmware/logs/
  docs/  README-A87.txt  RELEASE_NOTES-A87.txt
  BUILD_RECORD.json  SHA256SUMS.txt
```

Run the root EXE or install the CAB to Program Files; do not run both copies. Preserve populated maps/logs/data/backups. CAB compilation is separate from installation validation.

The BIN is an application image at `0x10000`, not merged full flash. Preserve NVS/bonds/settings when updating. A selects the four modes without reflashing; both BLE paths use Bluedroid. See [bridge setup](../docs/user-guides/BRIDGE_SETUP.md).

CHANGELOG.md owns concise version history; CODEX_HANDOFF.md owns current engineering notes. The private Heltec custom firmware is a separate optional download and is not required for ordinary MeshCore compatibility.
