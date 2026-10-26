# Downloads and version scope

| Package | Contents and status |
|---|---|
| [A116 PDA/M5 reference](MeshPDA-CE-Ver-03-A116-Working.zip) | PDA 0.3.116.0 and exact accepted unified M5 A116 application, decoder, ARM CAB, corresponding source/build materials and notices. Historical Honeywell-linked binary-license review remains open. |
| [Portable QR candidate 0.3.116.1](MeshPDA-CE-ContactImport-0.3.116.1-Candidate.zip) | PDA-only EXE/official ZXing CF DLL/CAB/sources/licenses. No M5 firmware. Camera, ScanWedge, native memory and installer acceptance remain pending. |

These are the same prepared archive bytes already reviewed on the maintenance/QR branches;
they are not rebuilt or newly promoted by the installation documentation update. Source on
main remains A116. The QR implementation remains in [PR #68](https://github.com/Iron-panda666/MeshPDA-CE/pull/68).
Local unpublished A117 is not bundled. No tag/GitHub Release or hardware deployment is created.

## Before installing

Start with [first installation](../docs/user-guides/INSTALLATION_AND_FIRST_START.md).
The A116 M5 BIN is an application image at `0x10000`, not a full-flash image for a blank M5.
Preserve existing user data and M5 NVS/bonds. Read [license status](../LICENSE_STATUS.md)
before treating a historical download as redistribution-compliant. A working-device label
does not resolve legal or untested-feature questions.

The A116 ZIP includes its original folder layout, ARM CAB, unified M5 application, user guides,
privacy-safe historical PDFs, exact runtime/source records, license notices and corresponding
application/modified-library sources. The QR ZIP has a separate evaluation-folder CAB,
application/decoder source snapshots, BUILD_RECORD and SHA256SUMS. Every ZIP contains its
own recorded documentation snapshot; follow the current repository guides for updated setup wording.

## Historical rollback archives

The privacy-maintenance branch retires ordinary older ZIPs after verified private backup.
A87 and earlier versions remain recoverable through Git history and existing release assets;
they are not the first-installation recommendation for A116. The protected BT A74 and
Wi-Fi A76/A77 ZIPs, firmware and source references remain unchanged; see
[ProtectedBaselines](ProtectedBaselines/README.md). No existing GitHub Release asset or Git history is rewritten.

[SHA-256 checksums](SHA256SUMS.txt) cover retained archives. [CHANGELOG.md](../CHANGELOG.md)
records version changes; [historical GitHub Releases](https://github.com/Iron-panda666/MeshPDA-CE/releases)
retain their original release context.

Candidate import instructions and exact test/provenance scope: [user guide](../docs/user-guides/CONTACT_IMPORT.md) and [implementation evidence](../docs/development/PORTABLE_CONTACT_IMPORT.md).
