# MeshPDA-CE TODO

This is the readable index of GitHub issues. A checked item means the maintainer closed the linked issue; it is not independent proof of implementation or device acceptance.

Last reviewed: 2026-10-14, direct GitHub API: **23 open / 37 closed issues**, excluding pull requests. This replaces the earlier search snapshot of 60 open issues. Concurrent maintainer closures are preserved.

## Working reference and local candidate

**A116** remains the working PDA/M5 pair on main and the devices; A87 and protected BT A74 / WiFi A76/A77 remain rollback references. **B117** is local development only: optional MC advert after sync and correlated MT private delivery. No device installation, source/binary upload, product package or version tag is implied. See [B117 evidence and acceptance](docs/development/B117_ADVERT_AND_DELIVERY.md), [official ACK semantics](docs/development/ACK_PROTOCOL_EVIDENCE.md) and [project status](docs/development/PROJECT_STATUS.md).

The maintainer closed #64/#65 while this explicitly requested implementation was being prepared. Their GitHub state is preserved; physical B117 acceptance remains pending. A116 already implements MC hash-correlated receipts, routes/scopes, telemetry, channel/Room operations, profile separation, QR/scanner/camera paths, received-message details and bounded duplicate suppression. Wider native acceptance remains explicit in the open issues below.

## First verification priorities

1. [#57 — radio and Flood regions](https://github.com/Iron-panda666/MeshPDA-CE/issues/57): actual node/UI readback and native scope selection.
2. [B117 automatic advert](docs/development/B117_ADVERT_AND_DELIVERY.md): default Off; opt-in Zero Hop/Flood once after successful sync; cooldown, failure and identity guards.
3. [#55 — delivery acceptance](https://github.com/Iron-panda666/MeshPDA-CE/issues/55): MC peer receipts plus B117 MT peer/local/queue distinction, late/missing ACK and disconnect/history.
4. [#52 — nearby-node DM failure](https://github.com/Iron-panda666/MeshPDA-CE/issues/52): matched live peer/radio evidence before claiming a root cause.

## Accepted open work

- [ ] [Suppress duplicate received MeshCore messages without hiding new text](https://github.com/Iron-panda666/MeshPDA-CE/issues/59)

  **What:** Display a repeated MC receipt only once, retaining genuinely new identical text. **How:** B115 hashes receiver/sender/channel/author/time/type/content before chat/unread/Room insertion; path/SNR changes are ignored, recent cache is bounded and persisted. **Done when:** Echo_snp_L1 raw frames and actual chat confirm suppression without losing distinct replies. Missing sender timestamps remain visible. Generic/Honeywell CF and 21 production replay cases pass; fresh dock/RF evidence remains required.

- [ ] [MeshCore Flood regions and radio-region configuration](https://github.com/Iron-panda666/MeshPDA-CE/issues/57)

  **What:** Per-chat/channel public Flood scopes, node default and radio presets. **How:** Scope/default wire API and checked radio readback preserve repeat/hash/PIN/keys; official presets are bundled offline. **Done when:** Scope isolation, compatibility gates, default readback, native screen and selected local network operation pass. Existing MT region selection remains separate.

- [ ] [Per-contact MeshCore routes selected from repeaters and map](https://github.com/Iron-panda666/MeshPDA-CE/issues/56)

  **What:** Auto/Flood/learned Direct/manual repeater preferences in MSG. **How:** Full-key list/geographic-overview selection, scoped checked local preferences, snapshot-preserving node writes/readback and serialized explicit Send. **Done when:** Native selection, hash collisions, stop-on-error/session loss and real repeater paths pass. No automatic RF test is sent.

- [ ] [Expose delivery ACK and actual Direct/Flood on messages](https://github.com/Iron-panda666/MeshPDA-CE/issues/55)

  **What:** Distinguish SENT from recipient-confirmed DELIVERED and missing ACK. **How:** B114 keeps hash-correlated ACK, records actual Direct/Flood from node acceptance, displays a separate delivery row and bounds the wait without rejecting late ACK. **Done when:** Actual MC Direct/Flood peer exchange, NO ACK/late ACK and restart-history tests pass. Channel repeats are not delivery receipts; MT support remains separate.

- [ ] [Compact adaptive emoji picker with scrolling and explicit close](https://github.com/Iron-panda666/MeshPDA-CE/issues/54)

  **What:** More compact cells, adaptive columns and a right rail when needed. **How:** Shared MC/MT picker uses 32/48 px cells and 10/20 px rails, with HW selection reveal, Enter insertion, Done/Escape close and temporary shell SIP-button hiding. **Done when:** QVGA/VGA, constrained-height last-row selection, scrollbar/HW input and keyboard restoration pass on actual devices. The catalog remains 36 entries.

- [ ] [Show calendar date beside message time in MC and MT](https://github.com/Iron-panda666/MeshPDA-CE/issues/53)

  **What:** Show date beside time in private/channel messages. **How:** Shared B113 chat rendering formats the retained local timestamp as `dd.MM.yyyy HH:mm`. **Done when:** Incoming/outgoing and saved MC/MT messages remain readable with delivery/repeat indicators on the small Honeywell display.

- [ ] [[MESHCORE] Investigate DM failure between nearby Dual and mobile node](https://github.com/Iron-panda666/MeshPDA-CE/issues/52)

  **What:** Establish why a nearby MC peer did not receive a private message. **How:** Correlate current session, full peer key, actual Direct/Flood, node acceptance and ACK with both sides. **Done when:** A reproducible capture establishes the failure and any fix passes real peer exchange.

- [ ] [[SHARED] Select unclustered map markers at every zoom](https://github.com/Iron-panda666/MeshPDA-CE/issues/51)

  **What:** Select a single visible MeshCore or Meshtastic marker at any zoom; never choose an arbitrary node from a cluster.
  **How:** A116 uses the same merged marker groups for drawing and hit testing. Verify tap/hold, popup details, panning, local-marker priority and cluster behavior on the PDA.
  **Done when:** Native MC/MT single markers and clusters behave correctly at low and high zoom, with no drag or grouping regression.

- [ ] [[SHARED] Render emoji inline in the message composer](https://github.com/Iron-panda666/MeshPDA-CE/issues/50)

  **What:** Show emoji beside text inside the message-entry field. **How:** B112 buffered rendering shares the native Unicode draft/caret/selection and SIP/HW input; cluster-safe editing and measured hit positions replace missing-glyph squares. **Done when:** Native inline image, typing, middle insertion, selection, whole-emoji deletion and long-draft scrolling pass on MC/MT/QVGA/VGA. Production edit/layout/wire tests and genuine CF builds pass.

- [ ] [[BRIDGE] Timeout while reconnecting is misreported as rejected BLE PIN](https://github.com/Iron-panda666/MeshPDA-CE/issues/49)

  **What:** Stop labeling an unanswered M5 command as a rejected PIN. **How:** B110 verifies each setup ack and bounds no-data reply polling on CF; restore actual M5 AP association separately. **Done when:** Wi-Fi/SPP error and reconnect cases pass on device while Internet isolation, PINs and bonds stay intact.

- [ ] [[MESHCORE] Open My advert from CONT and retain its result history](https://github.com/Iron-panda666/MeshPDA-CE/issues/48)

  **What:** Open Zero Hop/Flood from My detail and see requested/type/accepted history. **How:** B110 exposes the guarded preview and identity-keyed checked snapshots, with the same DEV summary; user reports advert confirmed/OK. **Done when:** Both modes, error/timeout and restart-history checks pass without automatic sends or false remote-delivery claims.

- [ ] [[SHARED] Insert and render Unicode emoji on Windows Mobile](https://github.com/Iron-panda666/MeshPDA-CE/issues/47)

  **What:** Insert supported emoji like a keyboard panel and render them on PDA. **How:** B110 adds touch/HW selection, preview and surrogate-safe Unicode/pixel wrapping; user accepts rendering. B111 expands to 36 centered icons without captions; native QVGA capture confirms all icons fit. **Done when:** Wider VGA/landscape, touch/HW/caret and Android round-trip checks pass; wire/catalog/storage tests already pass. Native editor squares are missing font glyphs, not duplicate transmitted emoji.

- [ ] [MSG history scrolling and hardware Up/Down fail across channels](https://github.com/Iron-panda666/MeshPDA-CE/issues/46)

  **What:** Scroll older/newer messages reliably across conversations. **How:** B109 adds input/drag/anchors; B110 corrects measured font/emoji/header extents; user reports scrolling works. **Done when:** Wider MC/MT/channel/private/Room touch/HW/editor/long-press/RX/VGA checks pass. Messages already evicted by the history limit are outside the range.

- [ ] [MeshCore telemetry button reports a request without sending one](https://github.com/Iron-panda666/MeshPDA-CE/issues/45)

  **What:** Send actual telemetry and distinguish request acceptance from readings. **How:** B110 uses MC tagged BASE/ENV requests, local self telemetry, LPP parsing and local MSG results, honoring permissions/session/timeouts without replay. **Done when:** Native request/response/refusal/timeout/reconnect checks pass; production protocol/parser tests already pass. Incoming peer MC requests remain node-owned and are not exposed by Companion.

- [ ] [Make local Clear nodes persist and retain favorites](https://github.com/Iron-panda666/MeshPDA-CE/issues/44)

  **What:** Clear non-favorite local records and keep Favorite/own-node metadata. **How:** B108 stages a complete kept-row snapshot with backup/rollback before authoritative cache removal; block incomplete restore. **Done when:** Native MC/MT clear/restart, filtered views and live reappearance behave correctly. Synthetic favorite/reload/write-failure tests pass; actual user contacts have not been cleared automatically.

- [ ] [Integrate Field Amber README branding and navigation](https://github.com/Iron-panda666/MeshPDA-CE/issues/42)

  **What:** Integrate the approved Field Amber presentation and navigation. **How:** Retain the existing theme/README assets and reconcile platform/support labels; standalone Windows CE is unverified. **Done when:** The maintainer accepts current branding and links without expanding compatibility claims.

- [ ] [Add the approved Field Amber PDA theme](https://github.com/Iron-panda666/MeshPDA-CE/issues/41)

  **What:** Make the approved palette usable on the actual PDA. **How:** B106 adds stable theme ID 2, contrast-aware accent ink and shared colors; the user confirms its revised lighter RAW is much more readable. **Done when:** Full MC/MT/panels/brightness/LCD/lifecycle checks pass; revised transfer, CF/native startup, saved Amber restoration and current Honeywell RAW readability already pass.

- [ ] [Investigate slow first CONT-to-SET repaint after startup](https://github.com/Iron-panda666/MeshPDA-CE/issues/40)

  **What:** Remove partial drawing on the first SET visit after contact restore. **How:** B108 prepares captions/selection before visibility, avoids unchanged writes and reentrant layout, clears the SET background and logs first-show timing. User video confirms headers painting over CONTACT. **Done when:** First transition verified on MC/MT without breaking small-batch restore or input; build and native startup alone do not confirm the transition fix.

- [ ] [Separate SET keyboard selection from section expansion](https://github.com/Iron-panda666/MeshPDA-CE/issues/39)

  **What:** Navigate section headers quickly with HW arrows and open only with Enter or a stylus tap. **How:** B104 separates selection/expansion; B105 aligns the layout registry and navigation cache, removing invisible CLOCK/advert stops. **Done when:** Full MC/MT/LCD/theme and focused-field checks pass; genuine CF/native startup and current Honeywell/MC navigation acceptance recorded.

- [ ] [Validate B100 paired PDA/LINK/NODE health on MC and MT](https://github.com/Iron-panda666/MeshPDA-CE/issues/34)

  **What:** Show verified application and node readiness independently. **How:** Test B100 leases, fresh discovery, idle TX/RX and recovery on Wi-Fi/BT. **Done when:** Full device matrix passes without stale green states or command replay.

- [ ] [Map clusters overlap across grid boundaries in MeshCore and Meshtastic](https://github.com/Iron-panda666/MeshPDA-CE/issues/27)

  **What:** Prevent neighbouring map clusters from overlapping. **How:** B97 implements font-aware merging; verify zoom/pan and touch selection on both protocols. **Done when:** Actual device checks pass without node/count loss or hit-test mismatch.

- [ ] [Add MeshCore self-advert and contact sharing](https://github.com/Iron-panda666/MeshPDA-CE/issues/17)

  **What:** Complete physical acceptance of self-advert and QR contact sharing. B94 displays the public identity QR, imports supported contact QR/text, adds compatible public contacts to a connected node with key readback, and offers guarded stale-repeater removal when full. **How:** On Honeywell, scan a phone/displayed QR with the hardware scan key; on a second MeshCore client, scan the PDA's own QR and confirm it adds the correct public identity. Test manual text import and a full contact table without removing a favorite/recent/message-bearing router. **Done when:** The other client adds the PDA identity, Honeywell scans a QR, and any full-table cleanup is explicitly confirmed and leaves the PDA copy intact. Physical scan acceptance remains open.

- [ ] [[DOCS] Triage legacy handoff and bridge backlog into tracked work](https://github.com/Iron-panda666/MeshPDA-CE/issues/11)

  **What:** Reconcile current development notes with A116 and the local B117 candidate. **How:** Update handoff/backlog, record pinned ACK evidence, historical identity gaps and private project/milestone status. **Done when:** Documentation is reviewed without implying unperformed device acceptance or deployment.

## Closed by the maintainer

The entries below follow GitHub closure state. Historical gaps (including A53) and unrepeated physical checks are still recorded honestly in the development notes; closure does not invent evidence.

- [x] ~~[Add correlated Meshtastic private-message delivery status](https://github.com/Iron-panda666/MeshPDA-CE/issues/65)~~
- [x] ~~[Add optional advert after successful connection synchronization](https://github.com/Iron-panda666/MeshPDA-CE/issues/64)~~
- [x] ~~[Validate separate PDA/node list cleanup while keeping favorites](https://github.com/Iron-panda666/MeshPDA-CE/issues/63)~~
- [x] ~~[Show message reception details on stylus hold](https://github.com/Iron-panda666/MeshPDA-CE/issues/62)~~
- [x] ~~[Separate unread badge from contact last heard and update on RX](https://github.com/Iron-panda666/MeshPDA-CE/issues/61)~~
- [x] ~~[Hide Add to node after verified MeshCore contact membership](https://github.com/Iron-panda666/MeshPDA-CE/issues/60)~~
- [x] ~~[Publish approved README branding on the default repository page](https://github.com/Iron-panda666/MeshPDA-CE/issues/58)~~
- [x] ~~[Restore protocol chooser after loading saved screen preferences](https://github.com/Iron-panda666/MeshPDA-CE/issues/43)~~
- [x] ~~[Reduce startup CONTACT repaint while preserving small-batch loading](https://github.com/Iron-panda666/MeshPDA-CE/issues/38)~~
- [x] ~~[Add independent RAW vertical scroll and hardware arrow navigation](https://github.com/Iron-panda666/MeshPDA-CE/issues/37)~~
- [x] ~~[Add single-line RAW log with local horizontal scrolling](https://github.com/Iron-panda666/MeshPDA-CE/issues/36)~~
- [x] ~~[Fix DEV scroll jumping and add fixed diagnostic cards](https://github.com/Iron-panda666/MeshPDA-CE/issues/35)~~
- [x] ~~[Fix B98 startup MissingMethodException in preferences on Honeywell](https://github.com/Iron-panda666/MeshPDA-CE/issues/33)~~
- [x] ~~[Validate B98 language preview and distance units on MC/MT](https://github.com/Iron-panda666/MeshPDA-CE/issues/32)~~
- [x] ~~[Validate B98 local preferences across backgrounding and restart](https://github.com/Iron-panda666/MeshPDA-CE/issues/31)~~
- [x] ~~[Center shared clickable control labels on Windows Mobile](https://github.com/Iron-panda666/MeshPDA-CE/issues/29)~~
- [x] ~~[Validate fixed DEV v2 and review remaining SET design](https://github.com/Iron-panda666/MeshPDA-CE/issues/28)~~
- [x] ~~[MeshCore: recover the node after power loss and show WAIT on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/26)~~
- [x] ~~[[MESHCORE] Validate Room server login and separate conversations on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/24)~~
- [x] ~~[[BRIDGE] Replace hardware scan with a B-button control lock](https://github.com/Iron-panda666/MeshPDA-CE/issues/23)~~
- [x] ~~[[MESHCORE] Investigate missing Public and test channel replies on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/22)~~
- [x] ~~[[MESHCORE] Show overheard retransmissions for channel messages](https://github.com/Iron-panda666/MeshPDA-CE/issues/21)~~
- [x] ~~[[MESHCORE] Reload configured node channels after Android changes](https://github.com/Iron-panda666/MeshPDA-CE/issues/20)~~
- [x] ~~[[MESHCORE] Make CAN Add configure a real node channel](https://github.com/Iron-panda666/MeshPDA-CE/issues/19)~~
- [x] ~~[[MESHCORE] Stop using a stale node clock for chat timestamps](https://github.com/Iron-panda666/MeshPDA-CE/issues/18)~~
- [x] ~~[[BRIDGE] Reduce BLE discovery time without losing reliability](https://github.com/Iron-panda666/MeshPDA-CE/issues/14)~~
- [x] ~~[Rewrite the MeshPDA-CE photo connection guide](https://github.com/Iron-panda666/MeshPDA-CE/issues/13)~~
- [x] ~~[Add local-only T1000-E GPS updates and position privacy controls](https://github.com/Iron-panda666/MeshPDA-CE/issues/12)~~
- [x] ~~[[BRIDGE] Validate current bridge firmware on physical M5 hardware](https://github.com/Iron-panda666/MeshPDA-CE/issues/10)~~
- [x] ~~[[SHARED] Persist settings in separate MeshCore and Meshtastic profiles](https://github.com/Iron-panda666/MeshPDA-CE/issues/9)~~
- [x] ~~[[MESHTASTIC] Show parsed environmental telemetry in node details](https://github.com/Iron-panda666/MeshPDA-CE/issues/8)~~
- [x] ~~[[TEST] Validate MeshCore connection, messaging and map flow on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/7)~~
- [x] ~~[[RELEASE] Anchor shipped builds to annotated tags and GitHub Releases](https://github.com/Iron-panda666/MeshPDA-CE/issues/6)~~
- [x] ~~[[PROJECT] Create the GitHub development board and first milestone](https://github.com/Iron-panda666/MeshPDA-CE/issues/5)~~
- [x] ~~[[DOCS] Reconstruct missing A16-A18 and A53 release history](https://github.com/Iron-panda666/MeshPDA-CE/issues/4)~~
- [x] ~~[[DOCS] Add focused comments to critical code paths](https://github.com/Iron-panda666/MeshPDA-CE/issues/3)~~
- [x] ~~[[MAP PREP] Add bilingual UI and licensed map-source links](https://github.com/Iron-panda666/MeshPDA-CE/issues/2)~~
- [x] ~~[[TEST] Validate A61 logging and contact persistence on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/1)~~
