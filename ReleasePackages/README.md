# Downloads

| Package | Contents / status |
|---|---|
| [A118 paired candidate](MeshPDA-CE-Ver-03-A118-Candidate.zip) | PDA 0.3.118.0 + matching Unified M5 A118, ARM CAB, official ZXing CF, illustrated PDFs, corresponding application/modified-library sources, licenses and checksums. Includes A117 changes. **PDA/M5/RF/camera/ScanWedge/installer acceptance pending.** |
| [A116 device-accepted reference](MeshPDA-CE-Ver-03-A116-Working.zip) | Last accepted pair, unchanged runtime bytes. **Historical Honeywell-linked binary/provenance and distribution reviews remain open.** |
| [0.3.116.1 portable QR candidate](MeshPDA-CE-ContactImport-0.3.116.1-Candidate.zip) | Earlier PDA-only candidate; no M5 firmware. Included for comparison/rollback, acceptance pending. |

These are the **three ordinary current packages**. Protected BT A74 / Wi-Fi A76/A77 baselines are a separate exception and retain their exact bytes. Sign in with repository access to download.

## A118 evaluation

Extract to a **separate folder** on the card. Run only one EXE; preserve the accepted installation and personal settings/maps/history. Pair A118 PDA with the supplied A118 M5 image for new Wi-Fi/session behavior. Firmware BIN is application-only at `0x10000`; use the [first-flash guide](../docs/user-guides/M5_FIRMWARE_INSTALL.md) for blank hardware. Preserve M5 NVS/bonds.

The CAB uses `\Program Files\MeshPDA-CE-A118-Candidate`, with installation acceptance still pending. No Honeywell DLL/reference is present. Offline illustrated PDFs are included; large original photos remain online. No map tiles, settings, device records or logs are bundled.

Source input commit: `e082f8a9f17aa6336c1aee1da48b1ce1daa5a763` on `codex/a118-connection-setup`. [A118 PR #75](https://github.com/Iron-panda666/MeshPDA-CE/pull/75) remains open and stacked on #68. Native feature PRs remain unmerged; main's native source stays A116. [A118 implementation and validation](../docs/development/A118_CONNECTION_SETUP.md) records 355 targeted assertions plus SPP/GATT host checks; build results are not device acceptance.

## History and protected baselines

Ordinary A52/A54/A79/A82/A87 ZIPs were removed from the current tree after private size/hash-verified backup. Their history and original GitHub Release assets remain unchanged. This reduces current-tree clutter; it does not purge old Git objects or claim those binaries have completed legal review.

[Protected baselines](ProtectedBaselines/README.md) · [SHA-256](SHA256SUMS.txt) · [Recent changes](../CHANGELOG.md) · [Earlier history](../docs/archive/CHANGELOG_HISTORY.md) · [Historical Releases](https://github.com/Iron-panda666/MeshPDA-CE/releases)

Original code is GPL-3.0-only. Read [license status](../LICENSE_STATUS.md) and notices in each ZIP; Meshtastic provenance, historical Honeywell-linked builds and applicable LGPL distribution/relink review remain independent open points. No new tag/GitHub Release or hardware deployment is implied.
