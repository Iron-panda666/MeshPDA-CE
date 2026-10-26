> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B86: node channel configuration and Room conversations

Date: 2026-10-04. Internal candidate: PDA `03-B86` / `0.3.86.0`, unified PLUS2 M5 identifier B86. A82 remains the published paired download. B86 source/docs are uploaded under the user's request; B-series binaries stay internal under the existing release policy.

## Node channels

- CAN Add offers Hashtag (#) or Private key. Names are 1-31 UTF-8 bytes, with no leading/trailing spaces or controls. Preserve the exact spelling/case. Private names do not start with `#`.
- Hashtag key: first 16 SHA-256 bytes of the exact UTF-8 name including `#`. A one-block implementation avoids unavailable `SHA256Managed` on Compact Framework. Private channels take 32 hexadecimal characters (16 shared bytes); Generate key uses a cryptographic provider, with no weak fallback or guessed password-to-key conversion.
- Read every advertised DeviceInfo slot, up to the one-byte protocol limit; replace the eight-slot bitmask with a bounded table. Older DeviceInfo replies without capacity fall back to eight slots for reads; addition waits for advertised capacity.
- Scan all slots, protect Public/slot 0, choose a genuinely empty slot (blank name AND zero key), reread it before writing. Same exact name/key reopens the existing slot; conflicting names/keys or full storage abort without overwrite.
- `SET_CHANNEL 0x20` is 50 bytes: command, index, zero-padded 32-byte name, 16-byte key. Require OK then `GET_CHANNEL 0x1F` readback with matching slot/name/key. No automatic write retry; timeout/disconnect explicitly leaves the result unverified. Reload before retrying.
- CAN Reload rereads current slots and updates CAN/MSG. Removed/renamed slots cease to be loaded chat choices; saved shortcuts remain visibly `not on node`. Forget deletes a local shortcut only, never a node slot. TX/RX retain actual numeric slot routing from B85. Adding a channel sends no RF text/advert.

## Room server state and commands

- Rooms are type-3 server contacts, distinct from channel slots and ordinary DMs. Full 32-byte public keys identify conversations, drafts and state. Short companion prefixes must identify exactly one contact; ambiguity is never guessed.
- MSG > Rooms, its title picker, SET > Rooms/BBS and CONT open a server. On-screen/hardware arrows switch servers. Separate Room IDs filter the bounded shared history; drafts/scroll/unread counts are session-only.
- Join's masked editor accepts at most 15 UTF-8 password bytes without truncation. Its instructions say Join imports this one server only if missing: `GET_CONTACT_BY_KEY 0x1E` -> `ADD_UPDATE_CONTACT 0x09` only on NOT_FOUND -> full-key/type readback -> login. Never rewrite an existing contact or log in after failed/full-storage readback.
- `SEND_LOGIN 0x1A`: full server key and password. Local `SENT 0x06` only means waiting. Require matching `PUSH_LOGIN_SUCCESS 0x85` / `PUSH_LOGIN_FAIL 0x86`, or a 60-second absolute deadline. Other pushes cannot extend it. Wrong passwords can receive no upstream response; timeout does not identify the cause conclusively.
- Success includes server prefix bytes 2-7; modern payloads also include server timestamp 8-11 and ACL byte 12. Low ACL bits 0/1 are guest/read-only and 2/3 read/write/admin; legacy success uses permissions byte 1 (guest=2). Blank password uses server ACL/guest policy, not an assumed right to post.
- Reread the server route after successful login. Read-only Send stays disabled. Posts use plain `SEND_TXT_MSG 0x02` to this server, maximum 134 UTF-8 bytes; own bubbles/errors stay in the Room. Existing hash-correlated ACK handling is retained. SENT is local acceptance; a direct ACK is remote packet acceptance, not every subscriber's read receipt.
- Incoming SignedPlain/type-2 contact messages carry four author-prefix bytes before text. Decode them separately, resolve a unique author or show its prefix. The server key identifies the Room; the author prefix is not a signature-verification claim. Preserve sender time and arrival order.
- On an idle command queue, request keepalive at most every 60 seconds per Room using `SEND_BINARY_REQ 0x32`, full server key, request type `0x02`, last received post timestamp (38 bytes). Refresh the contact reference and use only a known direct route. Local SENT is not remote liveness proof; Joined records the last confirmed login. Unknown routes skip keepalive; expiry/path failure may require manual rejoin.
- Leave blocks new posts and sends local `LOGOUT 0x1D`. It stops the companion connection, not the server ACL over RF; access expires independently. Already queued posts are not recalled. Disconnect clears joined/permission state; reconnect requires explicit Join.

## Privacy and compatibility

- Clear mutable login/channel-write buffers on completion, failure and session teardown. Do not save Room passwords/shared keys to PDA preferences/build records. Copy a generated private key from the editor before Add if sharing it with another client.
- Raw RX chunk previews are redacted because a fragment can contain channel secrets. Retain decoded command/slot/count/status diagnostics. No personal files, exports, credentials or map tiles enter packages.
- Native SIP editor fields scroll and resize around the visible desktop, with Add/Join, Cancel and Hotovo in a footer. Enter/Esc inside an editor hides SIP and focuses Hotovo. QVGA/VGA portrait/landscape needs physical acceptance.
- One command queue serializes transactions. There is no atomic multi-client node channel operation: use one companion owner. Dialogs do not duplicate chat history or create an extra reader.
- M5 functional source is unchanged from B84/B85; only metadata advances to B86. Four modes, B lock, one Bluedroid host, MTU/security and PSRAM forwarding remain intact. Existing B84 M5 supports this app. No custom node firmware is required.

## Evidence and acceptance

PDA Release compiles with .NET Compact Framework 3.5/MSBuild 3.5. Unified PLUS2 PlatformIO compiles: static RAM 65,024 bytes, flash 1,839,157 bytes. These are compiler sizes, not measured runtime heap. Exact committed inputs, CAB byte identity and artifact hashes follow in the build record.

No automated tests were requested/run. At initial packaging/publication no B86 SD preparation, M5/node flash, Room login or RF post was performed. Subsequent SD/M5 deployment is recorded below; physical acceptance remains:

1. Hashtag key/configuration vs Android, two-client private channel, duplicate/full storage/Public protection and unverified readback.
2. Android add/rename/remove handoff, explicit Reload, more than eight slots, correct numeric-slot TX/RX.
3. Correct/wrong/blank Room password, permissions, selected-contact addition/full storage, two Rooms, author prefixes, keepalive/expiry, Leave/rejoin and approved remote posts.
4. QVGA/VGA portrait/landscape/SIP, reception during dialogs, DM/Meshtastic regression and CAB installation.

[#19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19), [#20](https://github.com/Iron-panda666/MeshPDA-CE/issues/20) and [#24](https://github.com/Iron-panda666/MeshPDA-CE/issues/24) remain open for device evidence. Overheard repeats (#21) and controlled Public/#test reply (#22) are separate work.

## Upstream references

Reviewed 2026-10-04. Moving upstream main is a protocol comparison, not proof of the installed node/server firmware.

- [Companion protocol](https://github.com/meshcore-dev/MeshCore/blob/main/docs/companion_protocol.md)
- [Companion commands, SignedPlain inbox and login pushes](https://github.com/meshcore-dev/MeshCore/blob/main/examples/companion_radio/MyMesh.cpp)
- [Login/request creation and connection maintenance](https://github.com/meshcore-dev/MeshCore/blob/main/src/helpers/BaseChatMesh.cpp)
- [Room login, posts and direct keepalive](https://github.com/meshcore-dev/MeshCore/blob/main/examples/simple_room_server/MyMesh.cpp)
- [ACL permissions](https://github.com/meshcore-dev/MeshCore/blob/main/src/helpers/ClientACL.h)

## Internal build record

- Exact source: `c8f68ed55ce1d61260e093e484e910f921156eef`. PDA Release and unified PLUS2 both compile; native/assembly/file metadata are B86 / `0.3.86.0`. M5 functional source remains B84-compatible.
- Portable EXE: 625,152 bytes, SHA256 `9d62d19aef97371a7217eb0aeb1e6575ebcfb2d91b0cfaf79cce2af8355d048f`.
- ARM CAB: 626,866 bytes, SHA256 `c59a03a540fd7723ef315401562c6241d99367d751097eb7ca8054dce0974973`. Extracted `MESHPD~1.001` is the one identical portable EXE; installation on PDA remains pending.
- Unified M5 application BIN: 1,845,728 bytes, SHA256 `84c37281573049a1b42c417c9c2595799beb3446da52d3f6b8495f305a548f76`.
- Internal candidate folder: ignored `tmp/B86-channels-rooms/candidate-c8f68ed`; includes binaries, ELF, committed source ZIP, BUILD_RECORD with input hashes and SHA256SUMS.
- App ZIP: `MeshPDA-CE-Ver-03-B86-ChannelsRooms-Candidate-c8f68ed.zip`, 1,997,200 bytes, SHA256 `e93ce1d73424413de9ed0bfae3d4f30dc19110df28ceb6997c6f8bc2143aca69`. Contains EXE/CAB/unified BIN, instructions, build record, manifest and empty maps/log/data/backups/UART scaffold. ZIP binary-member hashes match the record; no user files or map tiles are included.
- No B86 hardware deployment, RF action or automated tests occurred during packaging/publication. Internal B-series binaries are not uploaded as release assets; source/documentation are uploaded under the user's current request. A82 and protected A74/A76/A77 downloads remain unchanged.

## SD and M5 deployment: 2026-10-05

- User explicitly requested deploying B86 to SD H: and M5 COM3. Used the exact existing `c8f68ed` candidate above; no rebuild or node firmware change.
- Both `H:\MeshPDACE.exe` and `H:\MeshPDA-CE\MeshPDACE.exe` report `0.3.86.0` and match the recorded EXE SHA256. CAB and unified BIN on SD also match their build hashes. Included the channel/chat guide and candidate instructions.
- Maps were untouched; 82 existing data/log/backup/UART files retained their hashes. Previous preparation is retained under `H:\MeshPDA-CE\backup\Preparation-before-B86-20261005-003051`; local user-data backup and deployment records remain ignored under `tmp/B86-channels-rooms`.
- Identified M5 as ESP32-PICO-V3-02, saved a private 4 MiB full flash backup and checked the installed app partition capacity. Wrote only the 1,845,728-byte B86 application at `0x10000`; esptool reported `Hash of data verified` and reset the device. No NVS, bootloader or partition-table write/erase; existing bonds/settings retained.
- Bounded USB readback with DTR/RTS disabled confirmed `fw=B86 mode=BT_BLE buttons_locked=0`. PDA/node were disconnected at this checkpoint. COM3 was closed after readback. This confirms deployed firmware, not a completed BLE/PDA/RF or Room acceptance check.
- Private flash/status captures and `SD_DEPLOYMENT-20261005-003051.json` / `M5_DEPLOYMENT.json` stay local. These deployment notes have not been pushed in this deployment task; the prior source publication remains as recorded below.

## Git publication

Source/docs (including preceding B83-B85 changes) were pushed to private `main` and `codex/meshcore-mtu-compatibility` at `1465c31fed35133bc403908d4b2feee7dabf42cf`. Authenticated API readback confirmed both refs, private visibility and identical committed source/notes. Issues #19/#20/#24 received the implementation/build report and remain open with `needs-device-test`. This documentation-only publication record follows that verified commit; it does not change the B86 build anchor or binary hashes. No B-series Release or binary asset was published.
