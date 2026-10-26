> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# A87 working milestone

Date: 2026-10-05. The user requested promoting the current line to **A87 / working**, with no distributed B87 package. PDA assembly/native version: `0.3.87.0`, display `03-A87`; unified M5 identifier: `A87`.

## Scope

- Include B83-B86 work: M5 B lock/app-only scan, per-node BLE PIN/native keyboard, channel navigation, actual hashtag/private node channel creation/readback and Room conversations. Detailed evidence remains in those development notes.
- Add SET self-advert with explicit Zero Hop/Flood preview and standard command `07 00` / `07 01`. Use the existing serialized queue; one attempt, absolute monotonic timeout. Distinguish accepted, rejected and unverified outcomes. Cancel sends nothing; stale-session previews cannot send. SelfInfo byte 45 reports advert location policy; standard node-name offset is 58, after SF/CR (previous reader started at 56).
- Add incoming chat sender holds (700 ms) with visible hit rectangles only. Movement cancels and scrolls; view/scroll changes invalidate a pending hold. No polling thread or history copies. DM and Room prefixes require unique full-key matches; name-only channel senders always require contact selection. Unknown/ambiguous senders remain manual choices. A Room's author prefix is not replaced with its server key. Existing CONT details/DM/Room opening are reused and send no message automatically.
- Center map cluster numbers using measured text bounds and enlarge circles for counts such as `99+`.
- Package EXE/CAB, paired unified M5 application, user guides, build record and checksums. Exclude SD/user files, maps, keys, logs and optional private Heltec firmware.

## M5 and devices

`MeshPDA-Bridge-FW/src/main.cpp` is unchanged. BridgeConfig/platformio version strings advance from B86 to A87. Four A-button modes, Bluedroid security/MTU behavior, B lock and RTC behavior are unchanged. Existing B84/B86 supports the new PDA features, so an M5 update is not required for them.

Prior B86 deployment: SD portable EXEs/CAB and COM3 M5 were hash-verified on 2026-10-05; UART reported B86. The working designation follows the user's earlier successful BLE-route/contact/channel/message reports and current promotion request. It is not a claim that every PDA model, TCP target, Room server or CAB installation has been physically validated.

This A87 publication builds and packages software; it does not write SD, flash M5/Heltec or send an RF advert/message. Devices remain on their previously deployed builds until the user requests deployment.

## Build and remaining acceptance

Use VS2008-compatible C#/.NET Compact Framework 3.5, native RC, MSBuild 3.5, CabWiz and the pinned PLUS2 PlatformIO environment. Commit the native resource and source before the final provenance build. The release tag/build record identify exact inputs; package integrity and CAB EXE identity are checked during packaging. No automated tests were requested or run.

New physical checks remain: Zero Hop/Flood on an ordinary node, location-policy preview, timeout/disconnect while a dialog is open, stylus tap/hold/drag in QVGA/VGA portrait/landscape, duplicate channel names/Room authors, and numeric centering on actual displays. Existing open issues retain their device-acceptance scope, including Room permissions, RF replies, overheard retransmissions and clock/RTC details.

## Distribution

### Exact build

- Source: `c002532ee8752d779647d15cd1c84794e7b4a2c1`, annotated tag `meshpdace-A87`.
- PDA Release: 634,880 bytes, SHA256 `4997772fca25298d54bcfa00ba0eba8402dc1d6f70beab1a2649f032922905e1`; file/assembly `0.3.87.0`.
- ARM CAB: 636,594 bytes, SHA256 `39d622e7151a4fd70bc2a0cfe0697fbc856ca756d83678fc904f6981fec35d71`; extracted EXE is byte-identical to portable.
- Unified M5 BIN: 1,845,728 bytes, SHA256 `23fa909bc59234abb935875e0eb8f737a68657602a2868c53b9fb59cf1c9112e`. Compiler static RAM 65,024 bytes and flash 1,839,157 bytes; no claim about measured runtime heap.
- ZIP: `MeshPDA-CE-Ver-03-A87-Working.zip`, 2,010,189 bytes, SHA256 `c407c1055d19ab939d2ba6b57f79706c4340564ad93ec6cd5cb2cfd566306f64`. All 18 entries, member hashes and CRC verified. Seven previously retained ZIP hashes and 16 ProtectedBaselines files were checked unchanged before packaging.
- Build staging is ignored/local `tmp/publish-A87-20261005-014703614`. BUILD_RECORD includes exact input hashes and tool versions. No automated tests or device operations ran.

### Repository policy

A87 is a working milestone Release in the **private** MeshPDA-CE repository. B-series binaries remain internal history. Keep A74 BT and A76/A77 Wi-Fi protected references and hashes. Current latest three: A79/A82/A87, plus milestones/permanent exceptions. Old artifacts remain recoverable from Git history; protected baselines are never removed by latest-three cleanup.

Repository visibility is not changed by release publication.

### Verified publication


The private A87 Release contains the packaged binaries and checksum asset.

## Primary protocol reference

Reviewed 2026-10-05: [MeshCore Companion command handling and SelfInfo layout](https://github.com/meshcore-dev/MeshCore/blob/main/examples/companion_radio/MyMesh.cpp). The connected stock node performs signing, location policy and RF routing; the M5 forwards the standard Companion frame.

## Source-anchor maintenance

On 2026-10-05 the user authorized a documentation-only history rewrite. The annotated A87 tag now identifies the sanitized source tree above. All executable input hashes and EXE/CAB/M5 payloads are unchanged. ZIP documentation, source metadata and checksums were regenerated; previous binary milestones and protected baselines retain their original hashes. The repository remains private.
