# Changelog

This file is the concise, chronological record of releases and pending changes. Detailed implementation history is in Git; downloadable artifacts and their validation state are listed in [`ReleasePackages/README.md`](ReleasePackages/README.md).

## Unreleased

- Internal B82: synchronize node UTC from native PDA UTC after connection, with read/set/readback and visible refusal/timeout; use PDA time for wire TX and our own local bubbles. Following the user's clarification, retain the correct sender timestamps on incoming bubbles and keep separate receipt metadata/arrival order. Add manual SNTP in SET. M5 BM8563 mirrors PDA UTC as a diagnostic backup, never as node authority; unified modes/stack are retained. Shared fresh-GPS priority lives in the separate private custom Companion. Physical validation is pending; see [clock notes](docs/development/B82_CLOCK.md).
- B82 source `fe38b3d` compiled/package-verified and prepared on H: at17:49 Prague. EXE/CAB/unified BIN hashes match; maps and56 existing user files preserved, superseded preparation archived. M5 remains physically B80 and Heltec `55b8ca`; clock/SNTP/RTC runtime and GPS priority remain unverified. No firmware flash or public publication in this step.
- B82 correction `0b426dc`, after the user confirmed other people's times were correct: retain incoming sender timestamps, fix our own timestamps using PDA local/UTC and preserve arrival order. Recompiled PDA/unified M5, checked CAB against EXE, created a new immutable candidate ZIP and updated H: at20:24 Prague. All64 existing user files/maps retained; previous preparation archived. Unified M5 BIN is unchanged; no firmware flashing, publication or runtime validation.
- Internal B81: add MSG hardware scrolling and a touch paging scrollbar; show direct-send bubbles before enqueueing and keep failures in the recipient conversation. Match asynchronous direct ACKs by their returned hash. Add selected-contact transfer: query the full public key, add only when absent, start with a flood route, then verify by readback. New local TX/system timestamps use the PDA clock; incoming remote timestamps and node RTC/wire TX timestamps are unchanged. PDA `03-B81`/`0.3.81.0` and unified M5 B81 compile; M5 differs from B80 only in version metadata. No B81 hardware validation or publication yet. See [chat/contact notes](docs/development/B81_CHAT_CONTACT.md).
- Internal B80: accept standard ESP32 MeshCore MTU 176 using actual per-frame capacity, set local 517 before connecting and issue exactly one explicit exchange after OPEN. Guard out Arduino's CONNECT request, which can be skipped before connection ID assignment (observed in the first USB probe). Check ATT write completion; reject oversize frames with a local Companion ERR instead of truncation or duplicate transmission. One Bluedroid firmware/four modes are retained. PDA changes are version metadata only. Final unified build/app-only flash and USB connection probe passed (MTU176, security OK, complete69-byte SelfInfo); PDA contact/channel and route regression validation remain pending. See [MTU notes](docs/development/MESHCORE_BLE_MTU.md).
- Confirmed pending defects: stale node RTC still affects remote/wire timestamps ([#18](https://github.com/Iron-panda666/MeshPDA-CE/issues/18)); CAN Add creates a shortcut without configuring the node ([#19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19)).
- B80 BT>Bridge>BLE checkpoint, 2026-10-04 16:23-16:25 Prague: joint live M5/Heltec captures agree on MTU176 and authenticated ready state, with zero BLE queue/write/oversize errors. The user confirms loaded CONT/CAN, ON and responsive menus. This narrows the pending validation above: WiFi route and switching, long sessions, maximum-frame behavior and fresh RF delivery remain unverified; the running PDA build version was not read back.
- Afternoon follow-up: five fresh RF channel messages were decoded/fetched by the node and appear as Public/#test receives in the SD DEV log. End-of-session PDA parsing:131 frames/12 channels/0 invalid. Visible UI and a controlled ping/pong remain pending. At17:01, B81 EXE/CAB/unified firmware preparation was copied to H: with matching hashes; maps and34 existing user files were preserved, old preparation archived. M5 remains B80 and B81 PDA runtime/CAB installation are untested.
- Reload Android-configured node channels reliably ([#20](https://github.com/Iron-panda666/MeshPDA-CE/issues/20)), implement overheard retransmission feedback ([#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21)), and investigate missing Public/#test replies ([#22](https://github.com/Iron-panda666/MeshPDA-CE/issues/22)).
- Prolonged stability, reverse switching, TCP-target routes, exit/reconnect, fresh RF message delivery and CAB installation remain separate validation tasks.

## A79 - Unified bridge connection milestone

Date: 2026-10-04

- Publish one PLUS2 Bluedroid firmware with four A-button modes: WiFi/BT PDA transport paired with BLE/TCP target transport. WiFi-to-BT switching requires no reboot or reflashing; Classic SPP starts when selected. The older NimBLE-only environment remains a historical build option and is not included in this package.
- Move the complete-frame BLE RX queue to explicit PSRAM allocation: 512 frames on PLUS2, with a 32-frame internal fallback. Remove per-packet synchronous UART/UUID formatting from the MeshCore notification callback; limit metadata logging on the main loop. Preserve payload framing and partial-write handling. Runtime reports actual capacity/memory location and losses.
- Diagnose failed selected-peer bonding independently from data transfer. Add explicit USB-only, guarded removal of the selected MeshCore bond; never erase all bonds/NVS or automatically remove a bond on timeout. Saved-bond authentication succeeds after the one targeted repair.
- Record actual socket errno, readiness and internal heap during stalls. PDA reader telemetry counts stream/UI-pending bytes; RX callbacks carry session IDs so stale callbacks cannot enter a new session's parser. Keep numeric-IP connect and serialized inbox handling from A76-A78.
- Hardware evidence from the internal B79 candidate: the user confirms contacts/channels/menu function through both BLE routes; WiFi-to-BT A-button switching was observed without restart. UART forwarded 748 frames cumulatively with zero queue drops/write failures at the recorded checkpoint. The previous attempt rejected 222 frames; the successful queue peak was 56, above the old 32-frame capacity. Queue/logging changes were applied together, so their individual causal contribution is not isolated.
- Promote the working candidate to public A79: PDA title `03-A79`, assembly/file `0.3.79.0`, M5 identifier `A79`. Public metadata differs from the physically tested B79 image; the public rebuild is not claimed byte-identical or deployed to devices by this Git publication.
- Complete ZIP: root portable EXE, matching ARM CAB, one unified application BIN, empty maps/log/data/backup/UART folders, instructions, checksums and exact source/build record. Retain A79 as a milestone; A74 BT and A76/A77 Wi-Fi reference images/source remain permanently protected.
- Connection/contact success does not establish radio message delivery. CAN Add still creates a local shortcut; node channels are already read using GetChannel, with explicit reload/handoff work tracked in #20. Public/#test replies and overheard-retransmission UI remain unresolved (#21/#22); stale node clock remains #18.

## A78 - Checked packet forwarding and inbox drain

Date: 2026-10-03

- Protect the M5 BLE receive queue across callback/main-loop access and enlarge it from four to 32 complete frames. Count overflow, oversized notifications and frames intentionally cleared on session reset; do not silently overwrite older packets or forward truncated payloads.
- Retain each outgoing frame and its accepted offset across partial/blocked writes. Wi-Fi forwarding uses nonblocking socket sends; a failed stream is closed before another packet can be mixed into it. Count accepted transport bytes, completed frames, partial writes, retries, failures and aborted frames. Transport acceptance is not a PDA application acknowledgement.
- Complete the PDA inbox request before requesting the next message. Continue bounded inbox batches after one second until the node reports an empty inbox. Add receive/parse counters to DEV and the session-close log.
- Preserve A77 channel-slot routing and the working BLE PIN/security/bond configuration. Pair PDA `03-A78` / `0.3.78.0` with M5 `A78`.
- The BT-capable M5 image exposes all four selectable modes: WiFi/BT PDA transport paired with TCP/BLE target transport. It uses Bluedroid for Classic SPP and BLE/GATT; the Wi-Fi-only image uses NimBLE and supports Wi-Fi modes only. BT-capable A78 compiles but has not been hardware-validated.
- PDA, both M5 variants and ARM CAB compile; the complete tracked ZIP includes EXE, CAB, both application firmware images, scaffold folders, hashes and build record. SD artifacts were copied and hash-verified, preserving maps and 13 existing log/data/backup files. Matching Wi-Fi A78 was flashed on M5 through COM3 with written-image hash verification; UART confirms its version and a subsequent live PDA connection. The user reports online; 338 complete frames were accepted by TCP with zero queue rejection/write failure counters during initial exchange. Incoming-message delivery, UI stability, BT mode and CAB installation remain unvalidated. The complete A78 test ZIP is now tracked in ReleasePackages with an exact source/build record; hardware validation is still limited as above.

- Publication rebuild: both PLUS2 environments, PDA and CAB compile from source commit `78fd9240f67bdc4f454201b71ecf10e34378086e`, tagged `meshpdace-A78`. Pin the existing Wi-Fi display dependency (M5GFX 0.2.25) for notebook builds; BT now also uses that version instead of the previously resolved 0.2.31. Rebuilt binary hashes differ from the earlier deployed A78 artifacts; this Git publication does not update SD/M5. CAB extraction confirms the identical portable EXE; installation remains pending.

## A77 - MeshCore node channel routing

Date: 2026-10-03

- Retain the actual node channel index with received and outgoing messages. Previously reception ignored that index and sending always used Public slot 0, merely prefixing a selected hashtag to the text.
- Use loaded node channel slots for outgoing routing and incoming chat filtering; resolve names and unread badges when channel info arrives after a queued message. Preserve message text, including any manually typed hashtag.
- Show unavailable saved shortcuts as `not on node` and reject sends through an unloaded, unconfigured or ambiguous channel selection.
- Add command-code/channel-index UART diagnostics for M5 TCP-to-BLE writes without logging channel secrets or message text. Pair PDA `03-A77` / `0.3.77.0` with M5 `A77`.
- PDA, both M5 variants and CAB build successfully; a local ZIP is prepared. On 2026-10-03 the portable PDA EXE/CAB/firmware preparation was copied to SD with hash verification, preserving user maps/logs/data/backup; matching Wi-Fi A77 was flashed on M5 and confirmed over UART. The user reported online and UART confirmed initial data/channel exchange; channel-message delivery, BT variant and CAB installation remain unvalidated. A77 is retained as a historical test ZIP; A76 is retained as the previous successful connection/UI pair. These local binaries lack verified Git source identities; no historical tags are invented.
- During the live A76 capture, the node repeatedly returned `0A` (no more messages), with no decoded channel-message `08`/`11` or message-waiting `83` frame. The routing defect does not by itself explain absent Public reception; verify a fresh incoming message from another node before claiming delivery is fixed.

## A76 - Direct IP bridge connection

Date: 2026-10-02

- Connect numeric IP addresses through the `TcpClient.Connect(IPAddress, port)` overload. The .NET Compact Framework 3.5 string overload performs a reverse DNS lookup even for a numeric IP; PDA command connections took about 12 seconds and the data connect exceeded the six-second deadline.
- Apply the shared helper to bridge commands, connection probes, MeshCore data sessions and Meshtastic TCP. Hostnames retain DNS resolution; background connection and the six-second deadline remain.
- Log the data connection target, phase and elapsed time to distinguish DNS/connect/setup failures.
- Pair PDA metadata `03-A76` / `0.3.76.0` with M5 identifier `A76`. Both M5 environments and the PDA compile; the CAB builds.
- On 2026-10-03, a Wi-Fi A76 hardware attempt transferred data in both directions and the user confirmed contacts/channels loaded, ON held and menus responded smoothly. Long-duration stability, message delivery, reconnect/exit, BT mode and CAB installation still need checks. The historical A76 pair is retained as a rollback ZIP; its exact Git source commit is unknown.

## A75 - Non-blocking MeshCore bridge reconnect

Date: 2026-10-02

- Keep the PDA and M5 release identifier paired as **A75** (`03-A75` / `0.3.75.0` on the PDA; `A75` on M5).
- Move MeshCore TCP connects off the PDA UI thread and stop waiting after six seconds. This prevents a disconnected bridge/reconnect from blocking the Windows Mobile interface for the operating system's long socket timeout.
- Build and package both M5StickC PLUS2 firmware paths: Wi-Fi>Bridge>BLE (NimBLE-Arduino) and BT>Bridge>BLE (Bluedroid).
- PDA and both M5 firmware builds compile. Hardware flashing/field validation of the A75 pair, and CAB installation, remain unverified.

## A74 - MeshCore Bluetooth bridge milestone

Date: 2026-10-02

- Use the same public milestone identifier, **A74**, for the PDA app and paired M5 firmware. The PDA assembly metadata is `0.3.74.0`; the M5 reports `A74`.
- Package the PDA portable EXE and ARM CAB with the M5StickC PLUS2 BT>Bridge>BLE firmware, instructions, checksums, and empty folders for logs, data, maps, and backups.
- Explain the two bridge stacks: Wi-Fi>Bridge>BLE uses NimBLE-Arduino; BT>Bridge>BLE uses Bluedroid for Bluetooth Classic SPP and BLE/GATT.
- Rebuilds completed for the PDA and M5 firmware. The preceding debug image was used during the reported field connection; the rebuilt A74 image still needs to be flashed for a version-matched hardware check. CAB installation is also unverified.

- Packaging correction (2026-10-03): A74 CAB originally contained an A64 EXE. Rebuild it from the preserved portable A74 EXE and verify extracted bytes match. A74 portable EXE/BT firmware are unchanged; A76/A77 CABs are similarly repackaged from their respective original EXEs. Do not invent historical source tags.

## B-series debug history (not released)

Temporary B64–B74 builds were internal debugging steps and are not published packages or a supported version line. They exposed Windows Mobile/.NET Compact Framework API incompatibilities that could stop the PDA app at startup, along with Bluetooth SPP readiness/timeouts and BLE notification/framing problems. A-series milestones are the supported release identifiers; detailed debug commits remain in Git history.

Internal B79 repaired unified-mode pairing and burst-transfer failures. Both BLE routes worked after targeted bond repair and the PSRAM queue/callback changes; the successful candidate became A79. No B79 release package is published.

## Earlier history

### A63 - Centered map contact preview

Centered the MeshCore contact preview in the map viewport and improved the coordinate and scale cards.

### A61 - SD logs and contact-store diagnostics

Improved PDA SD logging and contact-store save/retry diagnostics; a reviewed session synced and saved 199 unique contacts.

### A54 - Legacy Compact Framework layout fix

Fixed Compact Framework layout behavior on Windows Mobile devices.

### A52 - Full chooser and contact details

Added the full-client chooser and a lightweight scrollable contact-detail view.

The release index lists the retained downloads. Older implementation detail remains in Git history.
