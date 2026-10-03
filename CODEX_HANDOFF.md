# Codex handoff for MeshPDA-CE

Read this before resuming on another PC. [Docs index](docs/README.md), [changelog](CHANGELOG.md), [release inventory](ReleasePackages/README.md) and [TODO](TODO.md) have separate roles; keep version history in CHANGELOG rather than copying every old experiment here.

## Current state - 2026-10-03

- Current paired source/package: **A78**, PDA `03-A78` / `0.3.78.0`, M5 `A78`. The downloadable ZIP contains root EXE, ARM CAB, both PLUS2 firmware variants, empty scaffold folders, instructions, hashes and build record. `meshpdace-A78` anchors the exact source used for the public rebuild; the artifact commit follows it on main.
- Deployed Wi-Fi A78 was uploaded on COM3 with written-image verification and UART version confirmation; the user reports online. Initial exchange accepted 338 complete TCP frames, with no queue rejection or write failure recorded. This is transport acceptance, not acknowledgement by the PDA application or another radio.
- The public source rebuild is anchored to commit `78fd9240f67bdc4f454201b71ecf10e34378086e`. Both firmware environments, PDA and CAB compiled; CAB extraction verifies the identical portable EXE. Public rebuild hashes differ from the earlier SD/deployed artifacts; this Git upload did not flash M5 or modify SD. The pinned BT display library is 0.2.25, whereas the earlier local BT dependency had resolved to 0.2.31; BT hardware validation is still required.
- Git publication verified: artifact commit `0c3d7d93b096af006824aa695df7f5dcf2c39fec` pushed to main; annotated `meshpdace-A78` resolves to the build source above. An authenticated GitHub download returned the actual A78 ZIP (2,785,251 bytes), SHA-256 `5d9ad38dd98f5e150b05a242cc8f98bfe273fefc98f06a4fe95e18dd66e78cd7`; archive members/manifests and remote A78 catalog match. Repository is private: anonymous raw URLs return 404; download through the signed-in GitHub file page or authenticated API. Issues #6/#10 reflect current policy/evidence; #18/#19 are open, indexed in TODO.
- Packaging correction: preserved A74 ZIP's CAB contained an A64 EXE. Rebuild CAB from the retained portable A74 EXE; verify extracted bytes match. A74 EXE/BT firmware and A76/A77 EXE/firmware are unchanged. A76/A77 CABs are freshly repackaged with identical respective EXEs. Historical Git source identities remain unknown.
- A76 remains the previous Wi-Fi pair for which the user explicitly confirmed loaded contacts/channels, steady ON and responsive menus. Retain A76/A77 historical binaries without inventing source tags; their local source snapshots exist under `tmp/A76-working-source` and `tmp/A77-working-source` on this PC only.
- Fresh incoming Public/#praha messages, prolonged UI stability, reconnect/exit and congestion recovery require hardware checks. BT A78, CAB installation and Meshtastic regression remain untested. Keep Issues [#7](https://github.com/Iron-panda666/MeshPDA-CE/issues/7) and [#10](https://github.com/Iron-panda666/MeshPDA-CE/issues/10) open.
- Retained packages: milestones **A52/A54/A74** plus latest three **A76/A77/A78**. B64-B74 were internal unstable debug builds and must not be published. A74 replaced the former A64 public label; rebuilt A74 paired hardware validation remains unknown.

## Next work: timestamps and real node channels

1. [#18 - stale node clock](https://github.com/Iron-panda666/MeshPDA-CE/issues/18): PDA currently accepts the node offset unconditionally. At 02:27 local on Oct 3, CurrentTime returned Unix `1790868344` (Oct 1 17:25:44 Europe/Prague), about 33 hours behind. The 02:31 send therefore appeared near 17:30. Define a trusted time source, serialize UTC sync/readback, and avoid treating a plausible stale epoch as authoritative. **Not fixed in A78.** A phone may change node time; verify by reading it, never assume that happened.
2. [#19 - CAN Add](https://github.com/Iron-panda666/MeshPDA-CE/issues/19): `MeshCoreChannelAddClick` only stores a local shortcut. It does not send CommandSetChannel. The #test popup correctly rejected a send through a channel not loaded from the node. Implement real free-slot configuration/readback and distinguish shortcuts; preserve existing slots and keys. **Not fixed in A78.** Workaround: join the channel in the mobile client, disconnect it, reconnect PDA to reload slots.
3. Observe a known fresh incoming channel message from another radio, comparing BLE `08`/`11`, M5 drop/write counters, PDA parsed count and correct chat display. Do not consume that message through a USB inbox probe or the Android client before the PDA sees it.

## Message investigation evidence

- The original node read had slots 0 Public, 1 #ostrava, 2 #praha, 3 #czech, 4 #mladaboleslav; 5-7 empty. Reload after Android channel changes; do not hard-code a slot by name.
- At 02:31:49, a PDA channel request reached M5 as `cmd=0x3 channel=2 len=15` and the node returned `00`/ResponseOk. This proves command acceptance only. The frame length does not establish that the complete previously suggested longer test text was sent. Peer RF receipt is unverified.
- Android export at 02:51 contained five channels and 318 contacts. Compared locally without printing keys: Public matched the standard default, hashtags matched the first 16 bytes of SHA-256 of the exact UTF-8 channel name; screenshots for #test/#zdravice/#praha matched that derivation. No evidence here establishes a wrong #praha key.
- Export radio values matched screenshots: 869.432 MHz, 62.5 kHz, SF7, coding-rate setting 5, 22 dBm. Screenshot showed a 2-byte default path hash, but export omitted that setting and the device clock. The backup predates later channel-add screenshots. The user has not yet watched fresh Android reception.
- PDA channel TX is `03`, plain text type 0, numeric slot, LE uint32 timestamp, UTF-8 text. Node uses the configured slot key and its own path-hash mode; M5 forwards the payload unchanged. The text command carries no per-message key or 1B/2B override. Node acceptance is not proof of forwarding by repeaters.
- Keep the raw Android identity/configuration backup in Downloads; it contains a private identity key. Never commit it, private logs, contact stores, BLE keys or map tiles.

## Repairs retained in A75-A78

- A75 Wi-Fi BLE failure: stale local NimBLE bond. UART reproduced the failure before NUS/AppStart independently of PDA. Explicitly removing only the selected peer's local bond changed failure to successful authenticated/bonded NUS/AppStart; reconnect using the new saved bond succeeded again. Node PIN **123456** was confirmed. Classic PDA-to-M5 PIN **1234** is a different pairing. Do not erase all NVS or repeatedly change PIN to fix TCP issues.
- A76: .NET CF string `TcpClient.Connect` performed reverse DNS even for numeric IPs, delaying bridge commands about 12 seconds and exceeding the six-second data deadline. `Core/TcpConnection.cs` uses the IPAddress overload for numeric hosts, DNS for actual hostnames. Never use absent CF `IPAddress.TryParse`. Data connection runs on a worker, with phase/elapsed diagnostics.
- A77: RX/TX chat routing now preserves actual channel slot; old code ignored RX slots and sent everything through Public slot 0 with a hashtag prefix. Reject unloaded, unknown or ambiguous selected channels before transmission.
- A78: synchronized 32-frame BLE queue; count rejected/oversized/reset frames; preserve full frame plus accepted offset through partial writes. Wi-Fi uses nonblocking sends and closes damaged streams. PDA completes the inbox command before queuing the next and continues bounded batches until no-more-messages.
- `pda_rx`/`pda_frames` count accepted transport bytes/frames, not application receipt. `gap_drop` counts only GAP diagnostics, not BLE data losses. `ble_rx_drop/large/clear`, queue peak and `pda_partial/retry/write_fail/tx_abort/pending` describe the data path.
- Small UART/DEV hex previews and 12-frame UI batches do not discard the unshown data. Previous A77 forwarding counters alone did not verify full writes; A78 addressed that source weakness. An empty inbox `0A` or RF log `88` is not a decoded channel chat frame.

## Transport architecture and ownership

- WiFi>Bridge>BLE: Wi-Fi/TCP to M5, NimBLE-Arduino BLE central to node.
- BT>Bridge>BLE: Classic SPP to PDA plus Bluedroid BLE/GATT to node. BluetoothSerial requires the Classic stack; do not start independent NimBLE/Bluedroid hosts together.
- Wi-Fi IP `192.168.77.1`, data 4403, commands 4499. Node can have only one active companion owner; disconnect Android before PDA use. No USB inbox commands while PDA owns the data session.
- M5 PDA WAIT/OK reflects the app data session, not just Wi-Fi association. LINK READY is bridge endpoint readiness. NODE BLE FOUND reflects scan discovery; BLE OK is a ready connection. On app Exit the Wi-Fi association may remain; the app session should close.
- Current PC had M5 COM3 and PDA outgoing SPP COM4; discover actual assignments on the notebook. UART 115200, DTR/RTS disabled. Recheck process ownership before any flash or second monitor.
- Last A78 capture path: `MeshPDA-Bridge-FW/.pio/diagnostics/A78-attempt-20261003-013259.log`; launcher 4364 / child 40664 at launch. **PIDs/state may be stale.** Inspect `active-uart-capture.json` and processes. Other diagnostic files and SD backups remain local under `.pio/diagnostics`; these are not public artifacts.
- Current SD layout uses root `MeshPDACE.exe`, sibling `maps` and `MeshPDA-CE` support folders. Preserve populated maps/logs/data/backup. Git publication does not update devices.

## Builds and publication

Use VS2008, Windows Mobile 6 SDK and .NET Compact Framework 3.5 for PDA; Python/PlatformIO for M5. [Setup](docs/development/SETUP.md) lists exact commands and paths.

`tools/build_release.ps1` rebuilds RC/EXE, both PLUS2 firmware and ARM CAB from committed source, records input hashes and packages an allowlist through `tools/package_release.py`. PLUS2 dependencies pin ESP32 platform 7.0.1 / Arduino core 2.0.17, M5Unified 0.2.18, M5GFX 0.2.25, NimBLE 1.4.3. The BT pre-build script patches local framework diagnostics/name merging idempotently. No new runtime algorithm is introduced by dependency pinning.

When asked to upload everything, update root/release README, CHANGELOG, this handoff and linked TODO/Issues; compile and publish a tracked complete ZIP plus checksums, preserve milestones/latest three, review for private data, commit/push and verify actual GitHub retrieval. CAB build is required; mark installation pending. GitHub Release creation is a separate action under the workflow. Use an exact annotated source tag; never invent historical tags.

## Upstream comparison references

- [Companion protocol](https://github.com/meshcore-dev/MeshCore/blob/main/docs/companion_protocol.md)
- [Companion radio command handling](https://github.com/meshcore-dev/MeshCore/blob/main/examples/companion_radio/MyMesh.cpp)
- [Group packet construction](https://github.com/meshcore-dev/MeshCore/blob/main/src/helpers/BaseChatMesh.cpp)
- [nRF52 offline notification queue](https://github.com/meshcore-dev/MeshCore/blob/main/src/helpers/nrf52/SerialBLEInterface.cpp)

Upstream is a comparison reference, not confirmation of the precise firmware installed on this node. Remaining accepted work is indexed in TODO; Project/milestone setup and the photo guide remain open.
