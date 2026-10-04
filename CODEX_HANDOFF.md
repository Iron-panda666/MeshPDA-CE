# Codex handoff for MeshPDA-CE

Read on another PC before editing. Current state: **2026-10-04, B80 MTU compatibility candidate; published A79 retained**. [Changelog](CHANGELOG.md) owns version history, [TODO](TODO.md) indexes open Issues, [ReleasePackages](ReleasePackages/README.md) owns downloads. Keep this file focused on current state.

## Active B80 compatibility work

- Branch `codex/meshcore-mtu-compatibility`: bridge accepts standard ESP32 MeshCore MTU 176, requests 517 and checks actual per-frame ATT capacity/completion. The initial B80 USB probe (`a029c07`) authenticated but timed out waiting for Arduino's automatic MTU request. Guard that framework request out in this unified build and issue exactly one after connect() returns, before security/services/probe. Local standard ERR rejects oversized frames. See [MTU diagnosis and limits](docs/development/MESHCORE_BLE_MTU.md).
- PDA `03-B80`/`0.3.80.0` only updates metadata to keep the candidate pair aligned. Existing PDA A79/B79 remains protocol-compatible with the bridge fix. Do not overwrite published A79 ZIPs or the successful B79 image.
- Heltec counterpart is in the separate private `MeshCore-Heltec-Dual` repository: restore upstream server MTU 176, retaining its USB observer. Flash only app0 at 0x10000; no erase, NVS/SPIFFS/config changes or repeat Android initialization. Check stale node clock separately after reboot.
- Unified M5 and PDA builds completed; source commit, artifact hashes and physical deployment/MTU observations will be recorded below. Successful end-to-end validation is still pending at this checkpoint.

## Functional milestone and provenance

- Public pair: PDA `03-A79` / assembly/file `0.3.79.0`, M5 `A79`; one unified PLUS2 firmware, four A-button modes, one Bluedroid host, no reboot/reflash to select a mode. Historical NimBLE Wi-Fi architecture does not describe the current unified image.
- User confirmed both WiFi>Bridge>BLE and BT>Bridge>BLE with contacts/channels and responsive menus in internal B79 at about 06:53 Prague. WiFi-to-BT switching without reboot is observed. UART checkpoint: 748 forwarded frames cumulatively, zero queue drops/oversize/clear and zero write failures/aborts. This is initial connection/transfer evidence, not prolonged reliability or fresh RF message receipt.
- A79 promotes the successful candidate by updating public metadata and rebuilding. This Git publication does not flash M5 or modify SD. Physically tested devices still contain the B79 candidate. Never claim public A79 binary identity or deployment from the candidate's hardware result alone.
- Exact public source anchor: annotated `meshpdace-A79`; ZIP `BUILD_RECORD.json` stores the source commit and input hashes. Artifact commit follows source commit. Publication status and actual authenticated download validation are recorded below after upload.
- Preserve local successful image `tmp/B79-rx-psram/MeshPDA-Bridge-FW-B79-M5StickC-PLUS2-Unified.bin`, SHA-256 `12FF04425D9BEC7C1B14E7517DC9934C511A40ED6D5FFF73107DD8D300B2D449`. Local source/hash record is in that directory. PDA candidate EXE SHA-256 `090EFDBF8DCECB644ABFDDB6FF968EBB15D936F7DBC4B602FD9D3BB6C676B142`. These are internal rollback references, not a public B-series package.

## Why the failures differed

1. Pairing failed even with Classic SPP uninitialized. One explicit selected-peer bond removal changed failed security into fresh authentication in 413 ms; subsequent saved-bond authentication succeeded around 161-162 ms. This supports an incompatible old bond as the pairing trigger. Keep BLE node PIN `123456` distinct from PDA/M5 Classic PIN `1234`; no security weakening or all-NVS erase.
2. Contact transfer then failed separately: TCP EAGAIN stalled at 22/151 bytes, internal free/largest heap fell to 3088/372 bytes, and the 32-frame queue rejected 222 notifications.
3. Move RX to 512 PSRAM frames (132096 bytes) and remove synchronous callback UART/UUID formatting, using bounded main-loop metadata output. Both initial transfers then completed with zero queue/write losses; successful peak 56 exceeded old capacity. These changes were applied together, so individual causality is not isolated. Lifetime minimum internal heap remained 364 bytes even during success; that metric alone is not proof of failure.

See [repair notes](docs/development/B79_MODE_REPAIR.md). Raw captures stay local under `tmp/uart/`. Inspect actual processes before reopening COM3; recorded monitor PIDs/expiry are historical, not proof a monitor is active.

## Next work, in order

1. [#22 Public/#test replies](https://github.com/Iron-panda666/MeshPDA-CE/issues/22): Android on the same node received an agoranode pong to a #test ping, with two overheard repeats and a 3-hop/3-byte reply. PDA fresh reception remains unconfirmed. Trace node inbox -> BLE -> M5 -> PDA parser -> correct channel view, with one companion owner and a known fresh message. No USB/Android inbox consumption while PDA owns it. No public messages without approved text.
2. [#20 Android channel reload](https://github.com/Iron-panda666/MeshPDA-CE/issues/20): PDA already reads GetChannel `1F` / ChannelInfo `12` with actual numeric slots. Verify Android changes survive handoff and reload CAN/MSG with current capacity/slots. [#19 CAN Add](https://github.com/Iron-panda666/MeshPDA-CE/issues/19) only saves a local shortcut; real SetChannel/readback remains unimplemented.
3. [#21 overheard repeats](https://github.com/Iron-panda666/MeshPDA-CE/issues/21): count deduplicated repeated RF packets heard by the sender, distinct from command acceptance, peer ACK and read receipt. Study firmware/client correlation before implementation; raw RF log `88` is not decoded channel chat.
4. [#18 clock](https://github.com/Iron-panda666/MeshPDA-CE/issues/18): PDA trusts a plausible but stale node time unconditionally. Define trusted UTC sync/readback; a phone connection is not evidence that time was corrected.
5. Prolonged operation, reverse BT-to-WiFi switching, both TCP-target modes, exit/reconnect, CAB installation and Meshtastic regression remain [#7](https://github.com/Iron-panda666/MeshPDA-CE/issues/7)/[#10](https://github.com/Iron-panda666/MeshPDA-CE/issues/10).

[Protocol/research notes](docs/development/MESHCORE_CHANNEL_DELIVERY.md) separate current implementation from future work. A node ResponseOk proves command acceptance only; M5 accepted-byte counters do not prove PDA parsing or another radio's reception. Hex previews/UI batches are bounded displays, not deliberate byte truncation.

## Constraints, devices and publication

- NEVER delete A74 BT and A76/A77 Wi-Fi ZIPs/images/source references. `ReleasePackages/ProtectedBaselines` and its manifest are committed; verify with `py tools/preserve_bridge_baselines.py`. Retain local `tmp/A76-working-source` and `tmp/A77-working-source`. Reference snapshots are not proven exact reproduction of historical binaries.
- Retention: milestones A52/A54/A74/A79; latest three A77/A78/A79; A76 survives as a permanent exception. B-series packages are not published.
- Wi-Fi: SSID MeshPDA-Bridge, factory password meshpda123, IP 192.168.77.1, data 4403, commands 4499. PDA WAIT/OK describes the app session, not Wi-Fi association; NODE BLE FOUND means discovered, BLE OK means handshake ready.
- Last machine assignments: M5 USB COM3, PDA outgoing Classic SPP COM4; discover actual ports on a new PC. UART 115200, DTR/RTS false. SD drive letters are transient. Preserve populated maps/logs/data/backup.
- Build with VS2008/Windows Mobile 6 SDK/.NET CF 3.5 and Python/PlatformIO. [Setup](docs/development/SETUP.md) has commands. Compile RC before committing source; `tools/build_release.ps1` requires committed inputs and rebuilds EXE, one unified M5 BIN, matching CAB, scaffold, instructions/checksums/build record.
- Every "upload everything to Git" includes the complete tracked ZIP, root/release README, CHANGELOG, TODO/Issues and handoff. Tag exact source; artifact commit follows. Verify CAB EXE identity, all hashes and actual authenticated GitHub retrieval. English Conventional Commits. GitHub Release creation and device deployment are separate actions.
- Never commit Android identity backups/channel secrets, contact stores, raw logs, credentials or map tiles. The Android configuration export stays in Downloads and contains a private identity key.

## Publication record

- Compiled/package source: `4e54430dfe01222c4e109f69887674fd7bebb1fd`, annotated tag `meshpdace-A79`. PDA EXE and unified M5 compile; CAB extraction confirms the identical portable EXE. All 39 recorded source inputs remained unchanged during the build.
- ZIP: `MeshPDA-CE-Ver-03-A79-UnifiedBridgeMilestone.zip`, 1,951,485 bytes, SHA-256 `9d269dcd2890fc3ef786a75c0eeeb89c06c277ea20b26e20e5b2820e1b63e816`. Archive CRC, individual manifests, A79 metadata, one firmware and empty scaffold verified. All six previous archive hashes are unchanged.
- Artifact commit `c415de8610246e0b733c9c611f818167cca2279d` and annotated source tag were pushed to `main`. Actual authenticated GitHub ZIP retrieval returned the same 1,951,485 bytes/SHA-256; archive member manifests and build source match. The repository is private; use the signed-in file page to download. Issues #6/#10/#19 and new #20/#21/#22 reflect the current state. No GitHub Release or device update is part of this publication.
- Protected source references retain their original CRLF/LF bytes via `.gitattributes`; all ten Git blob hashes match their source manifest. Do not normalize/reformat these historical references. This preservation adjustment does not change A79 build inputs or the release ZIP.
