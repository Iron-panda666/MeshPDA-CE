# Downloads

| Package | Contents / status |
|---|---|
| [A119 paired candidate](MeshPDA-CE-Ver-03-A119-Candidate.zip) | PDA 0.3.119.0 + matching Unified M5 A119, ARM CAB, official ZXing CF, illustrated PDFs, corresponding application/modified-library sources, licenses and checksums. Includes A117 changes. **PDA/M5/RF/camera/ScanWedge/installer acceptance pending.** |
| [A118 paired candidate](MeshPDA-CE-Ver-03-A118-Candidate.zip) | Previous consolidated PDA/M5 candidate; immediate rollback. Physical PDA/BLE/RF acceptance pending. |
| [A116 device-accepted reference](MeshPDA-CE-Ver-03-A116-Working.zip) | Last accepted pair, unchanged runtime bytes. **Historical Honeywell-linked binary/provenance and distribution reviews remain open.** |

These are the **three ordinary current packages**. Protected BT A74 / Wi-Fi A76/A77 baselines are a separate exception and retain their exact bytes. Sign in with repository access to download.

## A119 evaluation

Extract to a **separate folder** on the card. Run only one EXE; preserve the accepted installation and personal settings/maps/history. Pair A119 PDA with the supplied A119 M5 image for new Wi-Fi/session behavior. Firmware BIN is application-only at `0x10000`; use the [first-flash guide](../docs/user-guides/M5_FIRMWARE_INSTALL.md) for blank hardware. Preserve M5 NVS/bonds.

The CAB uses `\Program Files\MeshPDA-CE-A119-Candidate`, with installation acceptance still pending. No Honeywell DLL/reference is present. Offline illustrated PDFs are included; large original photos remain online. No map tiles, settings, device records or logs are bundled.

Source input commit: `bbc1cfb0b4dcaae693738a868314cf3d730710c5` on `codex/a119-bt-ble-wifi-off`. [A119 PR #79](https://github.com/Iron-panda666/MeshPDA-CE/pull/79) is open, stacked on #75. Native feature PRs remain unmerged; main native source stays A116. [A119 implementation and device evidence](../docs/development/A119_WIFI_RADIO.md): 13 runtime route changes on one boot, Wi-Fi wake guards, app readback/NVS preservation, real CF 3.5 build and 58 setup/channel checks passed. A deliberate boot into BT_BLE also kept Wi-Fi off. This does not establish physical PDA/SPP/BLE data, RF, camera/ScanWedge or CAB acceptance.

A119 retains all A118/A117 changes; only M5 radio lifecycle and PDA version metadata change. A118 PDA can use A119 M5 with the same command/data protocols. No web server is enabled. [Vita/PSP proposal](../docs/development/VITA_PSP_WEB_PROPOSAL.md).

## History and protected baselines

Ordinary A52/A54/A79/A82/A87 and earlier 0.3.116.1 QR ZIPs were removed from the current tree after private size/hash-verified backup. Their history and original GitHub Release assets remain unchanged. This reduces current-tree clutter; it does not purge old Git objects or claim those binaries have completed legal review.

[Protected baselines](ProtectedBaselines/README.md) · [SHA-256](SHA256SUMS.txt) · [Recent changes](../CHANGELOG.md) · [Earlier history](../docs/archive/CHANGELOG_HISTORY.md) · [Historical Releases](https://github.com/Iron-panda666/MeshPDA-CE/releases)

Original code is GPL-3.0-only. Read [license status](../LICENSE_STATUS.md) and notices in each ZIP; Meshtastic provenance, historical Honeywell-linked builds and applicable LGPL distribution/relink review remain independent open points. No new tag/GitHub Release or hardware deployment is implied.
