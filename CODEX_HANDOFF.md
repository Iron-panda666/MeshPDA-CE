# Current paired A116 note

PDA and M5 A116 are deployed from codex/node-reconnect, PR #30. Main retains A87 application source; current deployment evidence is docs/development/A116_PAIRED_BUILD.md, implementation handoff is on codex/node-reconnect. Read AGENTS.md privacy rules before publishing; never include personal runtime state or precise GPS in images. Next-build priorities: regions #57, optional after-sync advert #64, MT delivery #65. The following main handoff is historical.

# Codex handoff for MeshPDA-CE

2026-10-13 default-page documentation correction (#58): Field Amber README/branding/gallery is published on main, with the missing standalone Android initialization step in the A87 setup guide. Only presentation/docs are changed; A87 working source and downloads remain. B114 implementation and current device records are on codex/node-reconnect / PR #30; README links missing development-only pages to that branch explicitly. Validate local assets/anchors and 1120/736/360/320 widths, then verify the remote main README, not only the development ref. Prior current-state paragraphs below are historical.

Current state: **2026-10-05, A87 working milestone published on private GitHub; last deployed SD/M5 is B86**. [CHANGELOG](CHANGELOG.md) owns version history, [TODO](TODO.md) indexes open Issues, [ReleasePackages](ReleasePackages/README.md) owns downloads. Both repositories remain private.

## A87 working milestone


- User explicitly requested implementing self-advert, sender holds and centered map counts, promoting B87 to A87/working, then uploading everything to Git. No B87 binary was published. PDA/M5 metadata is unified at A87; M5 functional source is unchanged. Existing B84/B86 supports the app changes; no SD/COM3 write is part of this publication request.
- Standard `07 00/01` advert, fresh-session own-node/location-policy preview, absolute timeout and no automatic retry. SelfInfo name offset fixed to 58 after SF/CR. Contact actions use actual keys or explicit name/manual selection; Room authors use their prefix, not the server identity. Stylus movement/view changes cancel holds. Cluster labels use measured size.
- [A87 evidence/acceptance](docs/development/A87_WORKING.md), [user guide](docs/user-guides/ADVERT_AND_CONTACT_ACTIONS.md). Never change private repository visibility as part of release work.
- Retain A87 as a milestone, latest three A79/A82/A87, older milestones and protected A74/A76/A77 references. Prior deployment notes below are included in this upload; historical build anchors/hashes stay unchanged.

## Current code and hardware report

- Current source is paired B86 (`0.3.86.0` on PDA). Adds real hashtag/private-channel configuration and Reload, plus Room server login/permissions/chat/keepalive/Leave. On the subsequent explicit deployment request, both H: EXE copies, CAB and unified BIN were updated from the exact `c8f68ed` candidate and verified. Maps were untouched and 82 existing data/log/backup/UART files retained hashes. M5 COM3 received only the app at `0x10000`, after a private 4 MiB flash backup; esptool verified the write and live status reports `fw=B86 mode=BT_BLE buttons_locked=0`. NVS/bonds were preserved. PDA execution, UI/RF and Room acceptance remain pending; no node firmware was changed. See [B86 notes](docs/development/B86_CHANNELS_ROOMS.md).
- Previous source/deployed candidate: PDA `03-B84` / `0.3.84.0`, one PLUS2 Bluedroid image `B84`. Adds per-node PIN and native SIP keyboard; includes B83 physical control lock. All four modes remain selectable with physical controls unlocked; no restart/reflash required for mode switching. Published A82, A79 and permanent A74/A76/A77 references remain intact.
- User stated after corrected B82 SD preparation that the hardware is now current. Treat that as the latest user deployment report; exact running versions were not independently reread after that statement. A82 publication rebuilds metadata and does not flash devices or alter SD.
- Last instrumented checkpoint before this user report: M5 B80 on COM3, Heltec `1.17.1-dual+55b8ca` on COM5, both MTU176/authenticated with zero queue/write errors; user confirmed CONT/CAN, ON and responsive menus. These are historical checkpoints, not proof that firmware is still B80 now.
- Latest prepared B82 EXE/CAB was copied to H: at20:24 Prague, source `0b426dc0955e0f7f7418a99778e276ab325ea6b8`. Maps and64 existing user files retained identical hashes. Previous preparation is under `H:\MeshPDA-CE\backup\Preparation-before-B82-20261004-202426`; local backup/record is ignored under `tmp/B82-clock`. No personal stores/logs are upload inputs.

## B86: channels and Rooms

- Standard node commands implement real channel Add with free-slot scan, Public protection, exact name/key verification and no automatic mutation retry. Reload uses advertised capacity (eight-slot fallback for old read-only information). Secrets/passwords never enter preferences/build records; raw RX chunk previews are redacted.
- Rooms use full public-key identities, unique short-prefix matching and masked passwords. Join individually imports a missing selected server with preflight/readback, waits for actual server login success, honors permissions and rereads its path. Incoming four-byte author prefixes are decoded separately. Posts/errors/history remain in the selected Room; local Leave and direct-route keepalive are implemented. Reconnect requires explicit rejoin; SENT is not proof of remote login/liveness.
- PDA/unified M5 compile. Build/package records follow in B86 notes; the internal ZIP stays ignored/local per the B-series policy. Source/docs for B83-B86 are included in this requested private Git upload. No SD, node/M5 flash or RF command occurs during publication. #19/#20/#24 remain open for device acceptance.
- B86 exact source `c8f68ed55ce1d61260e093e484e910f921156eef`; ignored candidate `tmp/B86-channels-rooms/candidate-c8f68ed` has EXE/CAB/unified BIN, ELF/source, build record and manifest. ZIP is 1,997,200 bytes, SHA256 `e93ce1d73424413de9ed0bfae3d4f30dc19110df28ceb6997c6f8bc2143aca69`; extracted CAB embeds the portable EXE. Full hashes are in B86 notes. This is compile/package evidence, not device acceptance.
- Private Git source/docs upload completed on main and `codex/meshcore-mtu-compatibility` at `1465c31fed35133bc403908d4b2feee7dabf42cf`; API readback confirmed refs/visibility and committed files. Issues #19/#20/#24 were updated and remain open with `needs-device-test`. The subsequent B86 SD/M5 deployment is recorded above; these new deployment notes are local until another Git upload. No B-series binary Release was published.

## Local B85: channels and chat

- Source `e8caa802f303789e0df86c60baa2af275548a4b0`: PDA Release and unified M5 metadata build compile; extracted B85 CAB matches the portable EXE. Ignored candidate `tmp/B85-channel-chat/candidate-e8caa80` contains the ChannelChat ZIP, binaries, source/ELF and build record. Exact hashes and acceptance scope are in [B85 notes](docs/development/B85_CHANNEL_CHAT.md).
- MSG title picker/on-screen or hardware Left/Right use configured node slots; CAN row opens MSG. Session-only per-chat drafts/scroll positions and separate channel unread counts are retained. Background DM selection no longer silently changes the current recipient; Room and empty Contacts do not send through Public.
- No B85 SD write, flash or GitHub publication. Last confirmed devices/preparation remain B84. M5 B84 supports the new app behavior; B85 M5 is a version metadata rebuild only. QVGA/VGA/landscape and actual channel/contact switching still require device acceptance.

## Local B84: PIN and keyboard

- User explicitly requests implementing editable node PIN and automatic keyboard for QVGA/VGA, preparing H: and flashing M5 COM3. Source/build/deployment details are in [B84 notes](docs/development/B84_PIN_KEYBOARD.md). Keep all maps and personal stores/logs; keep firmware NVS/bonds. No node change or GitHub publication requested.
- PIN storage is local per MAC in ble-pins.ini; never include it in repository/package/log inputs. Runtime changes must only set the static-passkey parameter, never reset repaired IO/auth policy via setStaticPIN.
- B84 source `a1d56acd7e7b101a9ae2eddc1651f60e8f23e6bf` compiled and deployed: H: root/app EXEs both0.3.84.0, CAB/BIN match;73 user files unchanged and maps untouched. M5 COM3 app-only flash succeeded with hash verification and post-reset `fw=B84 mode=BT_BLE buttons_locked=0`; NVS/bonds retained, private4MiB backup local. Exact hashes/candidate ZIP and deployment records are in B84 notes and ignored `tmp/B84-pin-keyboard/candidate-a1d56ac`. Native SIP/VGA, changed PIN, both BLE routes and B lock need physical acceptance; no source push/public release.

## Local B83: M5 physical control lock

- User requested replacing hardware B scan with a long-hold lock; accepted duration is three seconds for both lock/unlock. Header shows `B LOCK` while locked; footer replaces `B SCAN` with `B LOCK`. Short B does nothing. Lock starts off after boot and is never written to NVS.
- Disable physical A/joystick mode changes and A+B restart while locked. Keep deliberate PWR restart. Remove joystick scan/reconnect as well as B scan; PDA BLESCAN and software mode commands remain available. One toggle per B hold, A+B cannot become an unlock, HAT must return to neutral after a hold.
- Button polling no longer returns early from loop: holds/ignored controls cannot starve SPP/TCP/BLE forwarding. `buttons_locked` is added to read-only status. BLE security, MTU, queues, clocks and node firmware are unchanged.
- Track [Issue #23](https://github.com/Iron-panda666/MeshPDA-CE/issues/23) and [B83 notes](docs/development/B83_BUTTON_LOCK.md). Unified M5 and PDA Release compile from local source `2c2470cc3cd7e78712781d4af892fc1b76c27b1a`; exact candidate snapshots/build record are in ignored `tmp/B83-button-lock/candidate-2c2470c`. BIN SHA256 `da7ccadebdfefd4ccf83a49d5a8f60b6003311eaf6209912af2695fd82bf1cb9`; EXE `fbe1570cc670b6ca941f1a605563460974154da3c4f49ac4f0ae771cb9e0f927`. Issue has the compile report and remains open. No hardware/SD write, B83 CAB, source push or release publication occurred. Physical acceptance remains open.

## Implemented in A82

- Standard-node MTU compatibility: one explicit exchange after OPEN; use actual payload capacity and completed ATT writes. Preserve PSRAM complete-frame queue/partial writes; no security weakening or truncation. See [MTU notes](docs/development/MESHCORE_BLE_MTU.md).
- MSG keys/touch scrolling, queued DM bubble/failures in recipient chat and hash-correlated direct ACK. `Add to node`: selected full-key `1E` preflight, `09` only on ERR2, full-key `1E` readback; new flood path/zero flags, never bulk-import or overwrite existing contact. See [chat/contact notes](docs/development/B81_CHAT_CONTACT.md).
- Clock priority request: fresh GPS > PDA UTC. Native GetSystemTime UTC feeds standard `05`/`06` read/set/readback; backward refusal stays visible. Our bubbles use PDA local time and wire TX uses PDA UTC without node offset. User clarified other people's displayed times were correct: incoming sender times remain primary; receipt metadata and arrival order remain separate. See [clock notes](docs/development/B82_CLOCK.md).
- SET manual SNTP has bounded worker DNS/UDP waits and rebases wall-clock schedules. M5 BM8563 mirrors forwarded PDA UTC and exposes readback/validity/source/errors, including persistent rtc_sync_error. RTC is never an independent node-time authority.
- Fresh GPS guard is only in private sibling MeshCore-Heltec-Dual source `759d4c043899f7d41f5e0a8ac2f9e2dec7f764b8`, version `1.17.1-dual+759d4c`. Normal target retains stock MTU176/USB read-only observer. WSL3 has no connected GPS; compile-only GPS image must never be flashed. Preserve seven channels, identity, NVS/SPIFFS and bonds. Ordinary nodes require no custom firmware for M5/PDA compatibility.

## Publication and build procedure

- The preceding A82 upload request was completed as recorded below. Current B86 requests source/docs Git upload; deployment and binary publication are separate steps. Publish A-series paired builds after the user's milestone/upload instruction; B-series binary candidates remain local/internal history. Keep repositories private and exclude personal logs, flash backups, channel/identity exports and map tiles.
- Source tag `meshpdace-A82` binds the exact committed build inputs; BUILD_RECORD.json stores commit and source hashes. Build with `tools/build_release.ps1 -Version A82 -PackageName MeshPDA-CE-Ver-03-A82-ClockChatContact.zip`; it rebuilds EXE, unified M5 and CAB and verifies identical CAB/portable bytes. Artifact commit follows source commit. Publication results are recorded below when complete.
- Update root/ReleasePackages README, catalog hashes, CHANGELOG/TODO and handoff together. Keep milestones A52/A54/A74/A79/A82, latest three A78/A79/A82, permanent A74 BT/A76-A77 Wi-Fi snapshots. Never overwrite a shipped package or source baseline.
- Existing corrected candidate `tmp/B82-clock/candidate-0b426dc` and earlier B79/B80/B81/B82 images are retained for rollback; no candidate is substituted for a tagged public binary. Publication rebuild is not physical deployment evidence.

## Next work

1. #18: verify exact clock UTC read/set/readback, SNTP error paths, BM8563 writes and both BLE routes on device. Fresh/stale/backwards GPS requires GPS hardware. User deployment report is not a clock acceptance result.
2. #7/#10: verify MSG keys, selected contact add/readback, missing-contact failure and direct ACK routing; long operation, reverse mode switching, TCP routes, exit/reconnect and CAB installation remain open.
3. #22: five fresh RF channels were decoded/fetched and parsed in Oct4 SD DEV; visible controlled ping/pong remains. Incoming parsing is not overheard-repeat implementation. Never issue competing USB/Android inbox commands or RF sends without approved target/text.
4. #19/#20: B86 implements real SetChannel/readback and Reload; verify Android handoff, hashtag/private keys, full storage and renamed/removed slots. #24: verify real Room login/permissions/two conversations/posts/keepalive/Leave. #21: implement deduplicated overheard RF repeats separately from direct ACK.

## Operations

- Discover current COM ports and real monitor processes before opening them. Last assignments COM3 M5, COM5 Heltec; former joint monitors ended around16:53 Prague. Do not infer a monitor is active from historical notes.
- UART capture: `py -X utf8`, 115200, DTR/RTS disabled. Normal app-only updates at0x10000 preserve NVS/SPIFFS/identity/bonds; no erase, reinitialization or all-bond deletion. USB observer must not consume BLE inbox.
- Private captures/flash backups stay local. Previous node clock offsets (-6613s PDA / about-6637s PC) describe old captures, not current hardware after the user's report.
- No automated tests were run. Compilation, artifact hashes and physical validation are reported separately.

## A82 publication record

- Exact build source `ccdcd903b9888eaef663d4ecb9cccd778e905053`, annotated tag `meshpdace-A82`. Compiler flags and fallback/version resources all report A82; the first attempted publication build was rejected before packaging because compiler flags still overrode the fallback with B82. The tagged source includes that correction.
- PDA, unified M5 and ARM CAB compiled. CAB embeds identical portable EXE. ZIP `ReleasePackages/MeshPDA-CE-Ver-03-A82-ClockChatContact.zip`,1,963,208 bytes, SHA256 `6a7c463d37eae45aa37554e8c12f2559156ec492a4d9a0109b130eec7a74c75e`.
- EXE SHA256 `e884f970c158e6cb7b8f26269b24010ec803c4bf85752eaeb5228aeda946cdb2`; CAB `93faee0edb5643245d713d799cb7b80a76fd5da5cab4ad8d4501ee97d9e07f64`; unified M5 `2000a7b345bf00fd7630b55ed90fbbe48518b594d508ba7fa839c95c58a77f95`. All23 previously retained ZIP/protected files remain identical. No runtime files enter the package; private upload/download evidence follows after publication.
- Publication completed on main and `codex/meshcore-mtu-compatibility`, with exact annotated source tag. Prerelease https://github.com/Iron-panda666/MeshPDA-CE/releases/tag/meshpdace-A82 has ZIP/checksum assets. Authenticated Release download and main/ReleasePackages download both match the complete local ZIP hash; all members/manifest entries were also checked for the repository download. Clock Issue18 has the A82 implementation/update and remains open for acceptance.
- Sibling private source/docs are on main and `codex/heltec-ble-usb-monitor`; prerelease https://github.com/Iron-panda666/MeshCore-Heltec-Dual/releases/tag/v1.17.1-dual-759d4c has the immutable normal/source/ELF clock ZIP and checksum. Authenticated download matches `f2a9d6f429a1576e0772eb3c6a85cc2fbd8344fd4458f8cbb8dc5c8cfb7ce80b`. API reconfirmed both repositories private. No hardware/SD writes occurred during publication; the latest hardware state is the user's current-device report above.
