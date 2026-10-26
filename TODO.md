# MeshPDA-CE TODO

This file is the human-readable project checklist. Each open item includes a short description of the goal, the next work and the acceptance result. A checked box means the linked GitHub Issue is closed; implementation alone does not close an item while required device acceptance remains.

Last reviewed: 2026-10-14. A116 is the user-confirmed working milestone on main (PDA/M5); A87 remains an older rollback. [B112 inline composer](docs/development/B112_INLINE_EMOJI_COMPOSER.md) retains the [B111 picker](docs/development/B111_EMOJI_PICKER.md) and builds on the [B110 contract](docs/development/B110_TELEMETRY_AND_PROFILES.md). User confirms B110 emoji rendering, advert confirmed/OK and scrolling works; the wider #46/#47/#48 matrix remains separate. B108 first SET transition and favorite-safe clear still need #40/#44 native acceptance. B106 lighter RAW and B107 restored chooser/selection are user-accepted. MC restore/DEV flicker checks remain accepted; wider MT/VGA/lifecycle, physical QR and channel editing remain unverified. A newer Wi-Fi/command timeout case #49 is separate from the earlier positive four-mode/reconnect report; MC Wi-Fi reconnection after correct AP association is confirmed. M5 A116 is installed with settings/bonds preserved; protected B88/B96/B100 flash backups stay private on PC.

## First priorities for the next build

1. [Regions: complete native radio/Flood scope verification and refine UI](https://github.com/Iron-panda666/MeshPDA-CE/issues/57). Existing MC public-scope/radio and MT radio-region controls are implemented; wider physical checks remain open.
2. [Optional automatic advert after successful connection and synchronization](https://github.com/Iron-panda666/MeshPDA-CE/issues/64). Off/Zero Hop/Flood, default Off, identity/session guard and cooldown; not implemented yet.
3. [Meshtastic private-message delivery confirmation](https://github.com/Iron-panda666/MeshPDA-CE/issues/65). Packet-correlated ACK/error/timeout without claiming reading or treating channel repeats as delivery; not implemented yet.

## Current device acceptance

- [ ] [Validate portable contact import and ScanWedge](https://github.com/Iron-panda666/MeshPDA-CE/issues/67)

  **What:** Remove the direct Honeywell SDK dependency and import from text, clipboard, images and optional camera. **How:** Verified official CF ZXing, bounded image headers/memory and explicit current-text preview/confirmation. **Done when:** CF/synthetic/package checks and physical ScanWedge URI delivery, camera/file/cancellation, memory and QVGA/VGA acceptance pass. Implementation does not close this device item.

- [ ] [Verify separate PDA/node list cleanup](https://github.com/Iron-panda666/MeshPDA-CE/issues/63)

  **What:** Select PDA only, connected node only or both in SET DATA. **How:** A116 protects local/node favorites and own identity, privately backs up actual snapshots, removes with full-key/secure commands and verifies readback; fail/session loss stops without replay. **Done when:** Native MC/MT, Room handling, failure/reappearance and reload tests pass. Internal device lists are not automatically cleared during deployment.

- [ ] [Validate verified Add-to-node visibility](https://github.com/Iron-panda666/MeshPDA-CE/issues/60)

  **What:** Hide an already completed action. **How:** B116 uses current full-key node synchronization/readback, clearing membership on session reset. **Done when:** Native synced/local-only/removed contacts and Room Join/Leave behave correctly.

- [ ] [Validate unread badge and last heard](https://github.com/Iron-panda666/MeshPDA-CE/issues/61)

  **What:** Keep unread counts clear and show genuine latest reception. **How:** B116 reserves second-row badge space and keeps DM/telemetry reception separate from advert time through restore/sync. **Done when:** Native 1/99+ badge layouts and inbound-DM freshness pass at QVGA/VGA without losing favorites/history.

- [ ] [Validate message reception details](https://github.com/Iron-panda666/MeshPDA-CE/issues/62)

  **What:** Hold bubble/header to inspect actual packet facts. **How:** B116 retains MC path/type/SNR and MT packet ID/RSSI/SNR in a protocol sidecar; missing full routes remain unknown, and scrolling cancels hold. **Done when:** Native MC/MT hold, scrolling, sender actions, popup/HW input and restore pass. Production metadata and packed-path cases pass.

- [ ] [Validate received-message duplicate guard](https://github.com/Iron-panda666/MeshPDA-CE/issues/59)

  **What:** Display a repeated MC receipt only once, retaining genuinely new identical text. **How:** B115 hashes receiver/sender/channel/author/time/type/content before chat/unread/Room insertion; path/SNR changes are ignored, recent cache is bounded and persisted. **Done when:** Peer A raw frames and actual chat confirm suppression without losing distinct replies. Missing sender timestamps remain visible. Generic/Honeywell CF and 21 production replay cases pass; dock is currently unavailable.

- [ ] [Validate explicit delivery and radio mode](https://github.com/Iron-panda666/MeshPDA-CE/issues/55)

  **What:** Distinguish SENT from recipient-confirmed DELIVERED and missing ACK. **How:** B114 keeps hash-correlated ACK, records actual Direct/Flood from node acceptance, displays a separate delivery row and bounds the wait without rejecting late ACK. **Done when:** Actual MC Direct/Flood peer exchange, NO ACK/late ACK and restart-history tests pass. Channel repeats are not delivery receipts; MT support remains separate.

- [ ] [Validate per-contact routes](https://github.com/Iron-panda666/MeshPDA-CE/issues/56)

  **What:** Auto/Flood/learned Direct/manual repeater preferences in MSG. **How:** Full-key list/geographic-overview selection, scoped checked local preferences, snapshot-preserving node writes/readback and serialized explicit Send. **Done when:** Native selection, hash collisions, stop-on-error/session loss and real repeater paths pass. No automatic RF test is sent.

- [ ] [Validate Flood and radio regions](https://github.com/Iron-panda666/MeshPDA-CE/issues/57)

  **What:** Per-chat/channel public Flood scopes, node default and radio presets. **How:** Scope/default wire API and checked radio readback preserve repeat/hash/PIN/keys; official presets are bundled offline. **Done when:** Scope isolation, compatibility gates, default readback, native screen and selected local network operation pass. Existing MT region selection remains separate.

- [ ] [Validate message dates in MC and MT](https://github.com/Iron-panda666/MeshPDA-CE/issues/53)

  **What:** Show date beside time in private/channel messages. **How:** Shared B113 chat rendering formats the retained local timestamp as `dd.MM.yyyy HH:mm`. **Done when:** Incoming/outgoing and saved MC/MT messages remain readable with delivery/repeat indicators on the small Honeywell display.

- [ ] [Validate compact adaptive emoji picker](https://github.com/Iron-panda666/MeshPDA-CE/issues/54)

  **What:** More compact cells, adaptive columns and a right rail when needed. **How:** Shared MC/MT picker uses 32/48 px cells and 10/20 px rails, with HW selection reveal, Enter insertion, Done/Escape close and temporary shell SIP-button hiding. **Done when:** QVGA/VGA, constrained-height last-row selection, scrollbar/HW input and keyboard restoration pass on actual devices. The catalog remains 36 entries.

- [ ] [Validate inline emoji composition](https://github.com/Iron-panda666/MeshPDA-CE/issues/50)

  **What:** Show emoji beside text inside the message-entry field. **How:** B112 buffered rendering shares the native Unicode draft/caret/selection and SIP/HW input; cluster-safe editing and measured hit positions replace missing-glyph squares. **Done when:** Native inline image, typing, middle insertion, selection, whole-emoji deletion and long-draft scrolling pass on MC/MT/QVGA/VGA. Production edit/layout/wire tests and genuine CF builds pass.

- [ ] [Validate emoji picker and MC/MT Unicode exchange](https://github.com/Iron-panda666/MeshPDA-CE/issues/47)

  **What:** Insert supported emoji like a keyboard panel and render them on PDA. **How:** B110 adds touch/HW selection, preview and surrogate-safe Unicode/pixel wrapping; user accepts rendering. B111 expands to 36 centered icons without captions; native QVGA capture confirms all icons fit. **Done when:** Wider VGA/landscape, touch/HW/caret and Android round-trip checks pass; wire/catalog/storage tests already pass. Native editor squares are missing font glyphs, not duplicate transmitted emoji.

- [ ] [Validate CONT My advert and retained history](https://github.com/Iron-panda666/MeshPDA-CE/issues/48)

  **What:** Open Zero Hop/Flood from My detail and see requested/type/accepted history. **How:** B110 exposes the guarded preview and identity-keyed checked snapshots, with the same DEV summary; user reports advert confirmed/OK. **Done when:** Both modes, error/timeout and restart-history checks pass without automatic sends or false remote-delivery claims.

- [ ] [Validate truthful bridge timeout/PIN errors](https://github.com/Iron-panda666/MeshPDA-CE/issues/49)

  **What:** Stop labeling an unanswered M5 command as a rejected PIN. **How:** B110 verifies each setup ack and bounds no-data reply polling on CF; restore actual M5 AP association separately. **Done when:** Wi-Fi/SPP error and reconnect cases pass on device while Internet isolation, PINs and bonds stay intact.

- [ ] [Verify MSG touch and hardware history navigation](https://github.com/Iron-panda666/MeshPDA-CE/issues/46)

  **What:** Scroll older/newer messages reliably across conversations. **How:** B109 adds input/drag/anchors; B110 corrects measured font/emoji/header extents; user reports scrolling works. **Done when:** Wider MC/MT/channel/private/Room touch/HW/editor/long-press/RX/VGA checks pass. Messages already evicted by the history limit are outside the range.

- [ ] [Verify favorite-safe local node/contact cleanup](https://github.com/Iron-panda666/MeshPDA-CE/issues/44)

  **What:** Clear non-favorite local records and keep Favorite/own-node metadata. **How:** B108 stages a complete kept-row snapshot with backup/rollback before authoritative cache removal; block incomplete restore. **Done when:** Native MC/MT clear/restart, filtered views and live reappearance behave correctly. Synthetic favorite/reload/write-failure tests pass; actual user contacts have not been cleared automatically.

- [ ] [Send and verify real MeshCore telemetry requests](https://github.com/Iron-panda666/MeshPDA-CE/issues/45)

  **What:** Send actual telemetry and distinguish request acceptance from readings. **How:** B110 uses MC tagged BASE/ENV requests, local self telemetry, LPP parsing and local MSG results, honoring permissions/session/timeouts without replay. **Done when:** Native request/response/refusal/timeout/reconnect checks pass; production protocol/parser tests already pass. Incoming peer MC requests remain node-owned and are not exposed by Companion.

- [ ] [Verify startup protocol choice after saved preferences](https://github.com/Iron-panda666/MeshPDA-CE/issues/43)

  **What:** Keep MeshCore/Meshtastic choice visible after normal exit with saved Amber. **How:** B107 defers restore callbacks and reasserts the launch chooser after settings load. **Done when:** Wider both-choice/screen-option/lifecycle checks pass; CF build, SD hashes, native chooser-ready/start log and user restored-choice acceptance pass.

- [ ] [Validate Field Amber on both protocols](https://github.com/Iron-panda666/MeshPDA-CE/issues/41)

  **What:** Make the approved palette usable on the actual PDA. **How:** B106 adds stable theme ID 2, contrast-aware accent ink and shared colors; the user confirms its revised lighter RAW is much more readable. **Done when:** Full MC/MT/panels/brightness/LCD/lifecycle checks pass; revised transfer, CF/native startup, saved Amber restoration and current Honeywell RAW readability already pass.

- [ ] [Review Field Amber README and graphics](https://github.com/Iron-panda666/MeshPDA-CE/issues/42)

  **What:** Apply the approved banner, centered badges/navigation and compact screenshot gallery. **How:** Static PNG/editable SVG, centered inline links with wrapping/stacking, approximately 1.5 cm group spacing and 160 px linked thumbnails. **Done when:** Source review accepted; local links/images/anchors, centered desktop/narrow layout and full-image navigation checks already pass.

- [ ] [Investigate first CONT-to-SET repaint](https://github.com/Iron-panda666/MeshPDA-CE/issues/40)

  **What:** Remove partial drawing on the first SET visit after contact restore. **How:** B108 prepares captions/selection before visibility, avoids unchanged writes and reentrant layout, clears the SET background and logs first-show timing. User video confirms headers painting over CONTACT. **Done when:** First transition verified on MC/MT without breaking small-batch restore or input; build and native startup alone do not confirm the transition fix.

- [ ] [Validate SET selection without automatic expansion](https://github.com/Iron-panda666/MeshPDA-CE/issues/39)

  **What:** Navigate section headers quickly with HW arrows and open only with Enter or a stylus tap. **How:** B104 separates selection/expansion; B105 aligns the layout registry and navigation cache, removing invisible CLOCK/advert stops. **Done when:** Full MC/MT/LCD/theme and focused-field checks pass; genuine CF/native startup and current Honeywell/MC navigation acceptance recorded.

- [ ] [Validate independent RAW scroll and HW arrows](https://github.com/Iron-panda666/MeshPDA-CE/issues/37)

  **What:** Navigate RAW independently with narrow LCD rails and hardware arrows. **How:** B103 paints bounded RAW and CAN-style rails with shared tested drag/range math. **Done when:** Both protocols, LCD sizes/themes and keyboard/touch edges pass; current Honeywell rendering accepted.

- [ ] [Validate buffered CONTACT restore with small batches](https://github.com/Iron-panda666/MeshPDA-CE/issues/38)

  **What:** Reduce startup flashing without replacing incremental loading. **How:** Preserve 24-row slices, coalesce paints and buffer CONTACT. **Done when:** Startup/error/interaction and shared MT rendering checks pass; native MC 519/0 restore and user flicker acceptance already recorded.

- [ ] [Validate unwrapped RAW records and horizontal scrolling](https://github.com/Iron-panda666/MeshPDA-CE/issues/36)

  **What:** Read complete RAW records without wrapping. **How:** B102 paints a clipped one-line table with an independent horizontal bar and theme-aware stripes. **Done when:** Long-line access, independent scrolling, both themes and MC/MT pass on QVGA/VGA without card overflow.

- [ ] [Verify stable DEV scrolling and diagnostic cards](https://github.com/Iron-panda666/MeshPDA-CE/issues/35)

  **What:** Stop periodic DEV jumping and improve grouping. **How:** B101 draws a buffered viewport with an independent scrollbar and fixed cards; test live updates and long logs on MC/MT and QVGA/VGA. **Done when:** Both themes preserve the reading position without clipping, horizontal overflow or periodic jumps. PDA B101 retains M5 B100.

- [ ] [Validate paired B100 bridge health on MC/MT](https://github.com/Iron-panda666/MeshPDA-CE/issues/34)

  **What:** Show verified application and node readiness independently. **How:** Test B100 leases, fresh discovery, idle TX/RX and recovery on Wi-Fi/BT. **Done when:** Full device matrix passes without stale green states or command replay.

- [ ] [Validate B99 startup fix and settings restart](https://github.com/Iron-panda666/MeshPDA-CE/issues/33)

  **What:** Eliminate unsupported CF API calls that crashed B98. **How:** Explicit CF core references, compatible parsing and native tests; startup already passes on Honeywell. **Done when:** Preference save/restart and both protocols pass on device.

- [ ] [Validate local preferences across backgrounding/restart](https://github.com/Iron-panda666/MeshPDA-CE/issues/31)

  **What:** Preserve local settings on minimize/close and recover completed saves after interruption. **How:** B98 checksummed snapshots and 500 ms text debounce; test lifecycle and read-only storage on CE. **Done when:** Both protocols restore preferences without remote writes and errors are visible.

- [ ] [Validate language preview and distance units](https://github.com/Iron-panda666/MeshPDA-CE/issues/32)

  **What:** Offer system/EN/DE/PL/SK/CZ choices and metric/imperial/nautical distances. **How:** Verify partial translated controls, glyphs, fallback, map scales and Imperial joke dialogs on VGA/QVGA. **Done when:** Native checks pass and persisted Imperial does not show a startup popup. Full UI translation remains future work.

- [ ] [Validate map clusters on MC/MT](https://github.com/Iron-panda666/MeshPDA-CE/issues/27)

  **What:** Prevent neighbouring map clusters from overlapping. **How:** B97 implements font-aware merging; verify zoom/pan and touch selection on both protocols. **Done when:** Actual device checks pass without node/count loss or hit-test mismatch.

- [ ] [Validate centered clickable controls on MC/MT](https://github.com/Iron-panda666/MeshPDA-CE/issues/29)

  **What:** Center shared button/tab captions vertically and horizontally. **How:** Inspect native and painted controls on VGA/QVGA with both protocols and Light/Dark. **Done when:** PDA rendering confirms readable centered captions without clipping.

- [ ] [Validate fixed DEV v2 and review remaining SET design](https://github.com/Iron-panda666/MeshPDA-CE/issues/28)

  **What:** Organize DEV synchronization/logs while preserving the clickable joke. **How:** B100 implements approved fixed DEV v2; native QVGA header passes. Validate full logs and both protocols; Slate/SET remain proposals. **Done when:** Approved layout works for both protocols with truthful progress, no horizontal overflow and no focus stealing on reconnect.

## Current MeshCore defects and protocol acceptance

- [ ] [Verify node power-loss recovery and WAIT state (#26)](https://github.com/Iron-panda666/MeshPDA-CE/issues/26)

  **What:** Stop showing ON for a powered-off node and resume without tapping Connect. **How:** Test the B96 PDA and M5 pair on Wi-Fi and Bluetooth routes, including extended absence, M5 loss, manual disconnect and interrupted writes. **Done when:** WAIT transitions to verified ON after node return, chat/contacts persist, and no interrupted write is replayed. Source is published; hardware acceptance is pending.

- [ ] [Physically verify known-advert refresh (`0x80`) in B88](docs/development/B88_ADVERT_REFRESH.md)

  **What:** Confirm that a known contact's new advert updates its name, role, position and advert age without losing local notes or favorites. **How:** Observe a changed advert from the real node and inspect the PDA contact/map views and DEV log. **Done when:** The same stored contact reflects the fresh advert and preserved local fields after reconnect.

- [ ] Diagnose prolonged raw RF silence using dual-node counters

  **What:** Determine whether long-running RF silence is a network condition, node issue or PDA display problem; 365 cached entries was not a confirmed capacity limit. **How:** Collect cumulative counters from the dual node and a nearby independent node during the same period. **Done when:** The logs distinguish heard packets, decoded adverts/messages and app presentation, with a reproducible cause or bounded finding.

- [ ] [Investigate missing Public and #test replies on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/22)

  **What:** Verify that fresh public-channel messages and bot replies reach the PDA chat. **How:** Send an agreed test message from another client while logging radio RX variants, packet ports, channel index and decode result. **Done when:** A controlled request/reply appears once in the correct chat, or the missing hop is isolated with evidence.

- [ ] [Reload configured node channels after Android changes](https://github.com/Iron-panda666/MeshPDA-CE/issues/20)

  **What:** Keep the PDA's channel list aligned with slots created, renamed or removed in Android. **How:** Sync after disconnecting Android and compare all eight slot roles/names with the Android configuration. **Done when:** Empty, changed and occupied slots match the node without stale entries.

- [ ] [Correct chat time and preserve message arrival order](https://github.com/Iron-panda666/MeshPDA-CE/issues/18)

  **What:** Keep local timestamps correct even when a node's clock is stale. **How:** Validate PDA UTC read/set/readback, SNTP, M5 BM8563 backup and GPS precedence across both BLE routes. **Done when:** Local timestamps use corrected PDA time, remote sender time remains supplemental, and chat stays ordered by PDA receipt time.

- [ ] [Manage real MeshCore and Meshtastic channels from CAN](https://github.com/Iron-panda666/MeshPDA-CE/issues/19)

  **What:** Let users configure node channels rather than only local shortcuts. B93 adds Meshtastic slot add/edit/delete, generated PSKs, authenticated writes and readback; MeshCore hashtag/private channel creation already exists. **How:** On hardware, add/edit/delete a Meshtastic secondary slot, verify primary-slot protection and share the PSK with another radio; repeat MeshCore hashtag/private tests. **Done when:** The node confirms each change, the PDA displays it after reload, another participant uses the same key successfully, and storage/error paths do not overwrite existing channels.

## Device validation

- [ ] [Validate Room server login and separate conversations on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/24)

  **What:** Confirm Room permissions, message posting and separation between two server conversations. **How:** Join rooms with blank, valid and invalid passwords, inspect read/write permissions, post, switch, leave and reconnect. **Done when:** Login state and permissions are accurate, drafts/history remain with the correct Room, and keepalive/Leave behave as documented.

- [ ] [Validate M5 B-button lock and app-only scanning](https://github.com/Iron-panda666/MeshPDA-CE/issues/23)

  **What:** Prevent accidental M5 mode changes while the PDA is connected. **How:** Hold B for three seconds to lock/unlock, then press B/A and move the joystick during forwarding. **Done when:** The lock indicator is clear, mode changes are blocked while locked, and app BLE scan plus bridge forwarding remain available.

- [ ] [Validate A61 logging, RAM telemetry and contact persistence on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/1)

  **What:** Check that long sessions remain observable and saved contact state survives restart. **How:** Run with DEV logging and RAM telemetry enabled, stop cleanly, restart and inspect stores. **Done when:** Logs close correctly, memory counters are meaningful and contacts/favorites restore without corrupting private data.

- [ ] [Validate MeshCore connection, messaging and map flow on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/7)

  **What:** Verify both BT>Bridge>BLE and WiFi>Bridge>BLE through ordinary MeshCore nodes. **How:** Exercise scan/connect/disconnect, contacts, channel selection, private sending, ACK/failure routing, chat scrolling, map details and reconnect. **Done when:** Each action is visible in the right conversation and no hardware mode switch or fresh scan is required to change chat views.

- [ ] [Validate current bridge firmware on physical M5 hardware](https://github.com/Iron-panda666/MeshPDA-CE/issues/10)

  **What:** Confirm the retained unified M5 image works in its four modes. **How:** Test the two everyday BLE routes and both Expert TCP routes, including A-button switching and B-button lock. **Done when:** All four selected routes pass their own data/status checks without rebooting or reflashing between modes.

- [ ] Validate Meshtastic chat and channel editing on a PDA

  **What:** Verify the B90-B93 client changes against a real Meshtastic node. **How:** Test BT and WiFi bridge routes, node/channel loading, Public send/receive, secondary-channel add/edit/delete/readback, PSK agreement with a second client, map details and disconnect/rescan. **Done when:** The UI remains responsive, messages reach the expected slots and no MeshCore regression appears. The channel editor has compiled; hardware acceptance is pending.

## Product work

- [ ] [Configure M5 upstream Wi-Fi from the PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/72)

  **What:** Close the missing scan/SSID/password setup step for both Expert TCP routes. **How:** Bounded discovery, manual entry, masked credentials and association/IP readback. **Done when:** Native Wi-Fi/SPP success/failure/cancellation checks pass; current maintenance-only commands are not a completed UI.

- [ ] [Route Set target through the selected command transport](https://github.com/Iron-panda666/MeshPDA-CE/issues/73)

  **What:** Fix Set target in BT>Bridge>TCP. **How:** Use the route-aware dispatch already used by Connect. **Done when:** BT-only target setup works without PDA Wi-Fi and Wi-Fi routes remain functional; native check pending.

- [ ] [Match PDA route names to M5](https://github.com/Iron-panda666/MeshPDA-CE/issues/74)

  **What:** Use the four full bridge names consistently. **How:** Local A117 strings/help are aligned and CF-built with route IDs/protocol unchanged. **Done when:** QVGA/VGA readability and the candidate are accepted; current A116 packages retain the old label.

- [ ] [Show overheard retransmissions for channel messages](https://github.com/Iron-panda666/MeshPDA-CE/issues/21)

  **What:** Show observations separately from delivery ACKs. **How:** B110 matches own encrypted RF payload and deduplicates nonempty flood paths; DEV resolves unique 1/2/3-byte repeater hashes and MSG shows R counts. **Done when:** Same-node Android/known-traffic comparison passes and missing observations are not labeled delivery failure; independent crypto/path fixtures already pass.

- [ ] [Build the bilingual Map Prep tool with licensed source links](https://github.com/Iron-panda666/MeshPDA-CE/issues/2)

  **What:** Prepare compatible offline raster maps for PDA use. **How:** Support local MBTiles or XYZ/TMS folders, preview area/zoom/storage, preserve attribution and avoid bulk-downloading public tile servers. **Done when:** A local dataset produces validated app tiles and a source/license report in English and Czech.

- [ ] [Show parsed environmental telemetry in Meshtastic node details](https://github.com/Iron-panda666/MeshPDA-CE/issues/8)

  **What:** Make received MT sensor data useful and request it deliberately. **How:** B110 adds the full scrollable Tele modal, Device/Environment/Air/Power/Stats requests and request_id-matched local MSG results. **Done when:** Native representative readings/units and request cases pass without inventing unavailable fields; parser fixtures already pass.

- [ ] [Persist separate MeshCore and Meshtastic settings profiles](https://github.com/Iron-panda666/MeshPDA-CE/issues/9)

  **What:** Keep MC and MT choices separate. **How:** B110 stores shared UI plus two checked profile snapshots with legacy migration, named COM and independent recovery. **Done when:** Native restart/protocol choices restore correctly and shared screen choices remain consistent; isolation/locked-save/recovery fixtures pass.

- [ ] [Add local-only T1000-E GPS updates and position privacy controls](https://github.com/Iron-panda666/MeshPDA-CE/issues/12)

  **What:** Read local GPS without silently broadcasting it. **How:** B110 keeps NodeDB refresh separate, writes all-active-channel precision0 for OFF, preserves GPS/raw config and verifies secure channel/config readback. **Done when:** T1000-E local GPS movement plus RF capture confirms no position transmissions while OFF; production transaction/failure fixtures pass.

- [ ] [Reduce BLE discovery time without losing reliability](https://github.com/Iron-panda666/MeshPDA-CE/issues/14)

  **What:** Make BLE Scan faster on the PDA and bridge. **How:** Measure discovery timing, use compatible name/service filters and retain a full-scan fallback. **Done when:** supported MeshCore and Meshtastic nodes are found reliably across repeated scans with lower median time.

- [ ] [Add MeshCore self-advert and contact sharing](https://github.com/Iron-panda666/MeshPDA-CE/issues/17)

  **What:** Complete physical acceptance of self-advert and QR contact sharing. B94 displays the public identity QR, imports supported contact QR/text, adds compatible public contacts to a connected node with key readback, and offers guarded stale-repeater removal when full. **How:** On Honeywell, scan a phone/displayed QR with the hardware scan key; on a second MeshCore client, scan the PDA's own QR and confirm it adds the correct public identity. Test manual text import and a full contact table without removing a favorite/recent/message-bearing router. **Done when:** The other client adds the PDA identity, Honeywell scans a QR, and any full-table cleanup is explicitly confirmed and leaves the PDA copy intact. Physical scan acceptance remains open.

## Documentation

- [ ] [Rewrite the MeshPDA-CE photo connection guide](https://github.com/Iron-panda666/MeshPDA-CE/issues/13)

  **What:** Give a new user a visual route from node setup to first PDA connection. **How:** Capture current app/M5 screens for each ordinary BLE route, label the two Expert TCP modes separately and include disconnect/re-scan recovery. **Done when:** A first-time user can follow the guide without relying on old B-series screenshots.

## Project and release hygiene

- [ ] [Add focused comments to critical code paths](https://github.com/Iron-panda666/MeshPDA-CE/issues/3)

  **What:** Explain protocol assumptions that are not obvious from the code. **How:** Add English comments for security/session sequencing, transport state and preservation rules only where they prevent future mistakes. **Done when:** Critical paths are documented without restating simple operations.

- [ ] [Reconstruct missing historical release entries](https://github.com/Iron-panda666/MeshPDA-CE/issues/4)

  **What:** Make the historical version record consistent across README, changelog, tags and package index. **How:** Use repository/build evidence and mark unknown source or binary identity honestly. **Done when:** Every retained milestone has a traceable evidence record and no inferred hashes or deployment claims.

- [ ] [Create the GitHub development board and first milestone](https://github.com/Iron-panda666/MeshPDA-CE/issues/5)

  **What:** Provide a live view of accepted work and device validation. **How:** Create one board grouped by Backlog, Ready, In progress, Waiting for device test and Done. **Done when:** Open Issues are linked and hardware-blocked work remains visible until tested.

- [ ] [Tie shipped builds to annotated tags and GitHub Releases](https://github.com/Iron-panda666/MeshPDA-CE/issues/6)

  **What:** Bind each intentionally distributed A-series build to exact source and binary inputs. **How:** Build, hash and tag only after a release has been requested and validated. B-series source candidates such as B94 stay out of product packages/releases unless the user explicitly requests one. **Done when:** An A-series release has an auditable source tag, matching package and clear physical-validation status.

- [ ] [Triage the legacy handoff and bridge backlog](https://github.com/Iron-panda666/MeshPDA-CE/issues/11)

  **What:** Remove ambiguity from old handoff notes and bridge work. **How:** Compare them with current source, mark superseded plans and link active work to its issue. **Done when:** One handoff describes the current architecture and paused hardware concepts are clearly labeled.

## TODO maintenance

Keep each checklist item linked to an accepted issue and give it a short **What / How / Done when** note. Do not turn this file into a transcript or a place for unaccepted ideas. Keep `NAVRH-EN.md` and developer-facing documentation in English; `NAVRH-CZ.md` is the Czech-language counterpart.
