# Downloads

## Release channels

| Version | Status | Evidence |
| --- | --- | --- |
| **A116** | **Stable** | Last confirmed PDA and M5 pair. New builds need separate testing. |
| **A119** | **Experimental** | M5 route switching tested. Full PDA sync and radio delivery pending. |

Active development of the functional C# edition is paused while work moves to C++ for tighter memory use and more control over rendering on older handhelds. The successor remains private until functional.

Get [A116 Stable](https://github.com/Iron-panda666/MeshPDA-CE/releases/latest) for normal use. See the [review](../LICENSE_STATUS.md).

[A119](MeshPDA-CE-Ver-03-A119-Candidate.zip) is the latest pair to try. It contains PDA 0.3.119.0 and matching M5 firmware, with the A117/A118 changes included. The M5's mode-switching and Wi-Fi shutdown checks passed; the complete PDA-to-node connection and RF delivery still need testing.

Keep [A118](MeshPDA-CE-Ver-03-A118-Candidate.zip) for rollback. [A116](MeshPDA-CE-Ver-03-A116-Working.zip) remains the last confirmed working pair. Its optional scanner build setting is separate from the EXE references documented in the review.

These are the three ordinary packages kept here. [BT A74 and Wi-Fi A76/A77](ProtectedBaselines/README.md) are protected milestones and keep their original bytes. See [ZXing notices](../THIRD_PARTY_NOTICES.md).

## What's in A119

The ZIP contains the portable EXE, official ZXing CF DLL, matching Unified M5 BIN, ARM CAB and illustrated PDF guides. It also includes corresponding application and modified-library sources, build information, licenses and checksums. No maps, settings, messages, device records or logs are bundled. Large original guide photos remain online.

Try it in a separate folder on the card and keep the accepted installation. Preserve existing settings, contacts, history and maps, and run one EXE at a time. The CAB installs in `\Program Files\MeshPDA-CE-A119-Candidate`; installation on a PDA still needs checking.

The M5 BIN updates the application at `0x10000` in the known layout. For blank hardware, follow [first flashing](../docs/user-guides/M5_FIRMWARE_INSTALL.md). Preserve NVS and bonds.

## What has been checked

The app builds against the actual CF 3.5 SDK and passes 58 setup/channel checks. ZIP/CAB inspection found no Honeywell DLL or assembly reference. The M5 was flashed app-only and read back exactly, with settings and bonds preserved. It passed 13 route changes without a reboot, and a separate boot test kept Wi-Fi off in BT_BLE.

Actual PDA/SPP/BLE data, Wi-Fi client reconnection, RF delivery, camera/ScanWedge and CAB installation still need device tests. [The A119 record](../docs/development/A119_WIFI_RADIO.md) separates those checks from the ones already done.

A119 keeps the A118/A117 features. Its new behavior is the M5 radio lifecycle; the PDA changes from A118 are version metadata. A118 PDA can also use A119 M5 through the same command/data protocols. The [Vita/PSP web client](../docs/development/VITA_PSP_WEB_PROPOSAL.md) is a proposal, not part of this firmware.

## Source and history

The package input commit is `bbc1cfb0b4dcaae693738a868314cf3d730710c5` on `codex/a119-bt-ble-wifi-off`. [PR #79](https://github.com/Iron-panda666/MeshPDA-CE/pull/79) is still open, based on #75. Native feature PRs haven't been merged; native source on `main` remains A116.

Older ordinary A52/A54/A79/A82/A87 and 0.3.116.1 QR ZIPs were backed up and hash-checked before removal from the current tree. Git history and existing GitHub Release assets remain available. That cleanup didn't rewrite old Git objects or finish the historical binary-license review.

[Checksums](SHA256SUMS.txt) | [Recent changes](../CHANGELOG.md) | [Earlier history](../docs/archive/CHANGELOG_HISTORY.md) | [Historical releases](https://github.com/Iron-panda666/MeshPDA-CE/releases)

Original code uses GPL-3.0-only. Each ZIP includes its notices. [License status](../LICENSE_STATUS.md) still records the Meshtastic, historical Honeywell and applicable LGPL distribution/relink questions.
