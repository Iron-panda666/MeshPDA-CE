# Downloads — portable import candidate and historical A116

**Historical binary distribution review remains open.** A116 is the last device-accepted
reference, but its Honeywell-linked EXE is not declared redistribution-compliant. It remains
available here for historical rollback; no old release or protected archive is withdrawn by
this change. The SDK-free QR candidate below has separate, pending device acceptance.
See [license status](../LICENSE_STATUS.md). Retention of an archive does not resolve its
licensing obligations.

## Separate portable contact-import candidate

[PDA-only candidate 0.3.116.1](MeshPDA-CE-ContactImport-0.3.116.1-Candidate.zip)
is an evaluation build, not a replacement for the accepted A116 pair below. It provides
text/ScanWedge, clipboard, image and optional camera import without the Honeywell SDK.
It includes the portable EXE, official ZXing CF DLL, a separate-folder ARM CAB, corresponding
application/decoder sources, license texts/notices, a build record and checksums. No M5
firmware, user records or map tiles are included. CF build, desktop synthetic and extracted
package checks pass; PDA memory, camera, ScanWedge and installer acceptance remain pending.
See the [user guide](../docs/user-guides/CONTACT_IMPORT.md) and
[validation/license boundaries](../docs/development/PORTABLE_CONTACT_IMPORT.md).

## Historical A116 pair — device accepted, license review open

[Historical A116 ZIP](MeshPDA-CE-Ver-03-A116-Working.zip) · [SHA-256 checksums](SHA256SUMS.txt) · [Version history](../CHANGELOG.md) · [Source history](https://github.com/Iron-panda666/MeshPDA-CE/commits/main/) · [Historical releases](https://github.com/Iron-panda666/MeshPDA-CE/releases)

**A116 is the current user-confirmed working PDA/M5 pair. A117 remains local development.** This 2026-10-25 documentation/licensing repack contains the original A116 EXE and M5 application, read back and matched to the original deployment hashes. It does not install anything or claim new RF/CAB/device acceptance.

| Included | Purpose |
|---|---|
| `MeshPDACE.exe` | Portable PDA 03-A116 / 0.3.116.0, exact accepted Honeywell-enabled executable |
| `zxing.ce3.5.dll` | Optional camera QR decoder, Apache-2.0 |
| `MeshPDA-CE/CAB/MeshPDA-CE-A116.ARM.CAB` | New ARM installer containing the identical EXE/DLL, notices and source materials; installation itself remains untested |
| `MeshPDA-CE/firmware/Unified/*.bin` | Exact accepted PLUS2 A116 application image at 0x10000, one image for all four modes |
| `LICENSE`, `COPYRIGHT.md`, `LICENSES/`, `THIRD_PARTY_NOTICES.md`, `LICENSE_STATUS.md` | GPL-3.0-only for original project code, third-party terms and the remaining provenance/Honeywell review |
| `MeshPDA-CE/sources/` | A116 application/bridge source and modified Arduino/BLE library source; source image metadata sanitized |
| `MeshPDA-CE/docs/` | User guides and two rebuilt, privacy-safe PDF guides |
| `README-A116.txt`, `MeshPDA-CE/BUILD_RECORD.json`, `SHA256SUMS.txt` | Installation, exact runtime provenance and file checksums |
| Empty `maps/`, `MeshPDA-CE/{maps,logs,data,backup,UART}/` | Scaffolding only; no user records or map tiles |

## Installation and limits

Extract to the storage-card root and run one application copy. Keep the decoder DLL beside the EXE. Preserve existing maps/settings/history/logs. The original Honeywell-enabled executable requires a separately licensed Honeywell scanner runtime for that feature; the proprietary DLL is not redistributed. Compatibility of this historical linked combination with GPLv3 is not yet established; this repack does not certify its redistribution compliance. See [license review](../LICENSE_STATUS.md). Windows Mobile 5 and generic-device acceptance are not established by this package. See [installation](../docs/user-guides/INSTALLATION_AND_FIRST_START.md).

Do not flash the M5 merely to obtain new documentation. If updating, the BIN is application-only at `0x10000`, not a complete flash image; preserve NVS, bonds and the matching partition layout. A working label does not close untested feature issues. See [A116 evidence](../docs/development/A116_WORKING.md).

The original verified binaries can contain build-environment paths. Editing those bytes would destroy their recorded identity; a neutral-path rebuild would require separate acceptance. Current screenshots/PDF metadata are sanitized, but historical Git author metadata and protected binary references remain unchanged.

## Historical material

Older ordinary ZIPs were removed from the current branch after hash-verified private backup. Their feature/version descriptions remain in [CHANGELOG.md](../CHANGELOG.md), development notes, old commits and historical GitHub Releases. No history was rewritten and no old release asset was silently replaced.

Protected BT A74 and WiFi A76/A77 ZIPs, firmware and source references remain immutable rollback exceptions. They are not the current recommended download. See [ProtectedBaselines](ProtectedBaselines/README.md). Historical A87 remains retrievable from its old release/history and the verified private archive.
