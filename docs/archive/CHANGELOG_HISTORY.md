# Historical record — see current status for installation

# Changelog

## Unreleased — portable contact import candidate (0.3.116.1)

- Replace Honeywell DecodeAssembly integration with text/ScanWedge, clipboard, file and optional camera sources; preserve the MeshCore contact parser and require current-text preview/confirmation.
- Preflight JPEG/PNG/BMP dimensions and memory before pixel allocation; serialize bounded QR/extended decoder attempts, reject detected multiple codes, and invalidate stale/cancelled source results.
- Use the official Apache-2.0 ZXing.Net CF binary with verified upstream/source provenance. Include the grant/attribution and corresponding sources in candidate ZIP/CAB materials; preserve historical A116/rollback archives and independent open license reviews.
- Record an independent upstream asset/tag/hash recheck and mark historical A116 downloads with their open binary-license review; preserve existing package bytes.
- Local build/synthetic checks are separate from pending native camera, ScanWedge, low-memory and QVGA/VGA acceptance (#67). M5 firmware is unchanged.

This is the concise, chronological product history. Git owns detailed implementation history; [ReleasePackages](../../ReleasePackages/README.md) owns downloads and their validation state.

## 2026-10-26 - First-installation documentation and downloads

- Record missing M5 Wi-Fi scan/SSID setup (#72), maintenance provisioning and exact BT/Wi-Fi TCP steps. Document the Set target SPP transport bug (#73). Local A117 aligns route names/help with M5 (#74); native source/binaries remain local and A116 downloads are unchanged.
- Explain WiFi>Bridge>TCP's main compatibility purpose: an older PDA uses the M5 AP while M5 reaches a Meshtastic TCP node on the WPA2 home WLAN. Keep the legacy AP's security and pending native acceptance explicit.
- Separate normal M5 BLE routes from Expert TCP forwarding and PC proxy modes. Document TCP target/helper requirements, the A116 MeshCore backend limitation and PDA-versus-PC loopback addressing.
- Replace obsolete A87-first instructions with the A116 package, M5 firmware, Windows Mobile transport and first-app-connection sequence. Keep Android node initialization/disconnection explicit for both protocols.
- Remove the main-page Screenshots gallery and six obsolete hx4700 images; no current physical-device capture is substituted. Keep illustrated setup preview dimensions and rebuild both PDFs from privacy-reviewed assets.
- Publish the already prepared A116 pair and separate PDA-only 0.3.116.1 QR candidate with checksums, GPL-3.0-only project grant and third-party notices. Preserve open provenance/distribution reviews and protected historical archives. QR implementation remains in PR #68; native source, firmware, tags and device state are unchanged.


## Maintenance — 2026-10-25

- Select GPL-3.0-only for original application/bridge code; add copyright/scope and a GPL badge. Carry notices into the current A116 ZIP/source/CAB without changing runtime bytes. Keep Meshtastic provenance and Honeywell SDK compatibility explicitly unresolved.

- Remove personal BLE-address examples and private device/contact screenshots; rebuild both PDF guides with project metadata and sanitize raster image metadata.
- Add third-party license texts and source-provenance inventory without assigning an unreviewed blanket MIT license.
- Repack the exact accepted A116 EXE/M5 binaries with a matching CAB, decoder, source materials and notices. Verify runtime hashes and CAB payload; retain device-installation/RF limits.
- Retire ordinary old ZIPs from the current catalog after private backup; preserve protected A74/A76/A77 references and all Git history. New commits use GitHub noreply.

## A116 - Promoted working main reference

- At the user's confirmation on 2026-10-14, promote the deployed A116 PDA/M5 pair to the current working milestone on main; retain A87 as an older rollback.
- Reconcile main documentation with the implemented A116 branch without changing PDA/M5 code or installed binaries. Align README, working badge, setup/workflow, plans, TODO and package inventory; preserve pending feature-specific acceptance.
- Source/reference promotion creates no new CAB/ZIP/tag/release and preserves existing protected package identities and private device records.

## A116 - Paired A-series PDA and M5 build

- Continue under the user-requested A-series label: PDA 03-A116 / 0.3.116.0 and unified M5 A116. M5 retains B100 bridge behavior; preserve NVS/bonds/settings with an application-only update. A87 stays a protected reference.
- SET DATA Clear lists separates PDA-only, connected-node-only and combined cleanup. Preserve local/node favorites, own identity, channels, settings and chat history. Privately back up snapshots, use MC full-key read/delete/readback or MT authenticated NodeDB removal/fresh verification, and stop partial/session-lost work without replay. Do not run cleanup on internal records automatically.
- Add AI privacy rules, broad personal-state ignores and a source/archive publication audit. Replace two coordinate-bearing historical mock images with safe vector illustrations. Real node/router/Room/channel/favorite/settings records remain internal; every user initializes their own configuration.
- Prioritize regions, optional advert after synchronization and correlated MT delivery confirmation for the next build. Preserve B116's message details/duplicate guard and all earlier app features. Generic/Honeywell CF and M5 builds pass; both devices deployed/readback verified with native PDA startup and M5 UART A116. Internal data/maps/settings preserved; 52 obsolete SD files removed only after verified PC backup. Full native/RF acceptance remains separate.

## B116 - Development candidate: message details and contact reception

- Hide Add to node after current MeshCore synchronization or full-key transfer readback verifies membership. Keep Room Join/Leave behavior and reset verification across sessions.
- Keep contact unread badges separate from last-heard text and IDs. Incoming MC messages update last heard; advert age remains a distinct value, including after cache restore or later synchronization.
- Hold a visible message bubble/header in MC/MT to open Message details; retain MC sender actions. Store actual inbox SNR/path/type or MT packet ID/RSSI/SNR in a recoverable protocol sidecar, preserving the rollback-compatible history. Unavailable routes/signal values remain explicitly unknown.
- Decode packed MC inbox paths without confusing hash width with hop count or 3-byte Flood with Direct. Keep B115's duplicate guard; existing duplicate history is not deleted.
- 36 new production metadata/path/recovery checks and generic/Honeywell CF builds pass. Dock currently reports unavailable; native QVGA acceptance and fresh Echo packet capture remain pending (#59–#62).

## B115 - Development candidate: received-message duplicate guard

- Suppress repeated MC inbox messages before adding bubbles, unread notifications or Room entries. Message identity includes receiver, sender/channel/author, sender timestamp, type and exact content; path/SNR and v2/v3 envelope differences do not create another message.
- Bound recent receipt fingerprints to 512 entries/30 minutes and retain recent snapshots for reconnect/restart continuity. Missing sender timestamps are displayed rather than guessed as duplicates. Existing history is retained; actual Echo_snp_L1 duplicate packets still need capture on PDA.
- Production replay/identity/expiry/eviction/recovery checks and genuine generic/Honeywell CF builds pass. B115 is not deployed while dock access is unavailable; M5 remains B100.

## B114 - Development candidate: routing, regions and delivery

- Show actual Direct/Flood on MC private messages and correlated DELIVERED/NO ACK states. Preserve historical mode separately from the compatible chat store; never equate channel repeats with delivery.
- Add per-companion/per-contact Auto, Flood, learned Direct and ordered repeater routes, selected from full-key contacts or a stored-position overview. Serialize snapshot-preserving route writes/readbacks before explicit Send; abort failed preparation and session loss.
- Add per-chat/channel public Flood scopes, checked persistent node default scope, and MC radio parameters with offline official presets/readback. Keep existing MT region configuration separate; preserve repeat/hash/PIN/keys.
- Include message dates, compact scrolling emoji picker, map-marker selection and baseline improvements prepared since B112. See the route/region/delivery guide; native QVGA/VGA/RF acceptance remains pending.

## B113 - Development candidate: map selection and message presentation

- Show each message's stored local date beside its time in MC/MT private and channel conversations, including retained history. Keep delivery ticks and heard-repeat indicators.
- Make the caption-free emoji picker compact and resolution-aware: 32 px cells on small screens, 48 px cells on VGA, up to 12 columns, and a right scroll rail when needed. HW arrows reveal the selected row; Enter inserts, Done/Escape close without insertion. Hide the shell keyboard button only during the modal picker.
- Allow tap/hold selection of individual map markers at every zoom; exclude merged clusters. Align composer emoji to the text baseline.
- Add a separate first-time Android node initialization step in the setup guide and README. Native device acceptance remains separate from compilation.

## B112 - Development candidate: inline emoji composer

- Draw supported emoji inside the actual message-entry field alongside text, caret and selection; replace the separate preview row. Retain one native Unicode draft for SIP/HW input, clipboard shortcuts, sending and conversation restoration.
- Use common measured visual positions for wrapping, stylus caret/drag selection and HW movement. Whole-cluster backspace/delete and selection replacement preserve surrogate pairs, variation selectors, skin modifiers and CRLF; scroll the editor to its active caret.
- Add production composer edit/layout/UTF-8 checks alongside the existing generic/Honeywell CF and navigation suites. M5 remains B100; native keyboard/editing acceptance is separate from B111 picker layout.

## B111 - Development candidate: compact emoji picker

- Remove per-emoji captions and center larger pictograms in a responsive 36-icon grid; add 12 faces/reactions/tools from the same pinned, Apache-licensed Noto source. Preserve Unicode, caret insertion, HW navigation and lazy image decoding.
- Explain native Windows Mobile editor squares: a supplementary emoji occupies two UTF-16 units, but remains one Unicode character on air. Keep the PNG composer preview and unchanged wire text.
- User confirms B110 emoji rendering, advert and scrolling on Honeywell. Record that scope separately from B111 layout and remaining MC/MT/VGA/RF acceptance; M5 remains B100.

## B110 - Development candidate: telemetry, profiles and emoji

- Replace MC inbox polling with real tagged BASE/ENV telemetry requests and local self readings; add full MC/MT sensor lists, deliberate MT metric requests and local private MSG results. Match peer/session/request tags, honor node permissions and never replay after reconnect.
- Split shared UI preferences from independent MC/MT checked profiles with migration/recovery and named COM ports. Add a 24-entry Unicode/PNG touch/HW picker and composer preview, preserving wire text and bounded caches.
- Expose own advert from CONT with identity-keyed requested/accepted history. Show exact-packet, unique flood-path observations in DEV/MSG separately from delivery. Improve oldest MSG reach using measured font/glyph/header bounds.
- Separate MT local map/GPS from mesh sharing, with all-active-channel precision-zero OFF and secure channel/config readback. Preserve raw unknown fields; fix a pre-existing protobuf length-prefix skip defect. Stop bridge preparation on missing acknowledgements and distinguish timeout from PIN refusal.
- Genuine CF and focused production storage/protocol/crypto/navigation/admin tests are recorded in [B110 evidence](../../docs/development/B110_TELEMETRY_AND_PROFILES.md). M5 B100 remains unchanged; new native/RF acceptance remains in the linked Issues. No CAB/ZIP/tag/Release.

## B109 - Development candidate: MSG touch and hardware navigation

- Let HW history keys pass the empty/closed chat-input guard while preserving actual editor keys. Add common MC/MT body/rail-thumb dragging and keep sender long press and tap paging.
- Retain a per-conversation message/pixel anchor across matching RX, channel switches and bounded history trims. Count explicit/blank lines equally in drawing and scroll extent; preserve pictogram wrap boundaries.
- Genuine CF and focused production navigation/model tests pass. Both SD EXEs are read-back verified with B108 rollback, native chooser/start passes. Interactive MSG acceptance remains #46; see [B109 notes](../../docs/development/B109_MSG_NAVIGATION.md). Retain B108 SET/favorite-safe clear and M5 B100.

## B108 - Development candidate: stable first SET and favorite-safe cleanup

- Prepare SET captions/selection before showing it, skip unchanged translations/bounds, cache logical ordering and guard reentrant layout. Paint the complete SET background and refresh the first page; video showed headers over CONTACT for about two seconds.
- Clear the authoritative active-protocol local cache through a staged kept-row snapshot, preserving Favorite and own-node metadata with rollback backup. Refresh MC indexes/subset exports, MT persistence and visible counts; block incomplete restore/Demo and report storage failures. No radio deletion or chat-history removal.
- Genuine CF build and synthetic favorite/reload/write-failure/rollback tests pass. Both SD EXEs are read-back verified with B107 rollback; native chooser/start passes. Transition/actual cleanup acceptance remains #40/#44. Separate telemetry diagnosis #45 confirms the existing MC button only polls the local inbox. See [B108 notes](../../docs/development/B108_SET_AND_CLEAR.md).

## Documentation - centered README header and linked thumbnails

- Put badges, navigation and primary links in a centered GitHub-compatible block. Scale badges for a wide single row and retain centered wrapping/stacking; add approximately 1.5 cm of spacing without unsupported inline CSS.
- Reduce gallery images to 160 px thumbnails linked to the original PNGs. Local desktop/narrow checks cover alignment, spacing, image/link targets and full-size navigation. PDA B107/M5 B100 and image originals unchanged; review tracked in #42.

## B107 - Development candidate: preserve startup protocol choice

- Defer screen-option callbacks during preference restoration, retain the visible chooser during genuine screen updates, and explicitly show it after startup settings load. This fixes saved Amber dismissing protocol selection after a normal EXIT APPLICATION.
- Genuine CF Release and native startup pass; log records chooser ready after settings. Both Storage Card2 EXEs hash-verified with B106 rollback. Normal exit/relaunch and both-choice device checks remain #43; see [B107 notes](../../docs/development/B107_PROTOCOL_CHOOSER.md). Retain accepted B106 lighter RAW and README; M5 B100/COM4/data unchanged.

## B106 - Development candidate: Field Amber and README branding

- Add stable saved Field Amber theme value 2 while retaining Dark/Light values and Light default. Shared panels, selections, headers, rails and chat surfaces use amber/graphite tokens with dark ink on filled accents; semantic health colors remain distinct. Refresh buffered DEV colors when switching themes.
- Following native feedback, lift both RAW stripes to lighter grays independently of the other Amber cards. Revised B106 is hash-verified on both Storage Card2 EXEs with B105/initial B106 rollback. Genuine CF builds, native APP start and saved Amber restoration pass; wider theme/device acceptance remains #41.
- Integrate the approved static banner, faint wordmark-colored mesh, Windows Mobile 5/6 · CE platform label, local badges and README navigation. Add overview/devices/architecture/installation/download sections, retain historical evidence/contributor credit and identify screenshot provenance. Local image/link/anchor/layout checks pass; see [B106 notes](../../docs/development/B106_FIELD_AMBER.md) and #42. M5 B100/COM4/data unchanged; no new release package.

## B105 - Development candidate: visible SET keyboard targets

- Replace SET layout's caption whitelist with its registered header controls. Restore CLOCK / UTC and MY ADVERT as standalone sections; restrict MY ADVERT to MeshCore. Navigation and selection restoration use only headers in the completed layout cache, eliminating invisible stops.
- Genuine CF build and native startup pass; both Storage Card2 EXEs hash-verified with B104 rollback. User accepts the current Honeywell/MC navigation. Wider acceptance remains #39; first-switch repaint is a separate investigation in #40. M5 B100/COM4/data unchanged. See [B105 notes](../../docs/development/B105_SET_HEADERS.md).

## B104 - Development candidate: SET selection without automatic expansion

- Separate selected and expanded SET sections. HW arrows change the highlight and reveal off-screen headers without relaying out or opening their contents; Enter opens, stylus taps toggle. Skip protocol-hidden headers and preserve focused setting-field keys.
- Genuine CF Release and native Honeywell APP start pass; both Storage Card2 EXEs hash-verified with B103 rollback. M5 remains B100, COM4/data untouched. Interactive and wider MC/MT/LCD/theme acceptance remains [#39](https://github.com/Iron-panda666/MeshPDA-CE/issues/39); see [B104 notes](../../docs/development/B104_SET_KEYBOARD.md).

## B103 - Development candidate: independent RAW navigation and contact paint

- Add RAW's bounded viewport, left vertical/bottom horizontal rails and HW arrows. Paint all CAN-style rails with the completed DEV image (9 px on small LCDs, 18 on larger); preserve all records, stripes and independent offsets.
- Keep startup's existing 24-row slices. Suppress per-record count/view repaint, coalesce visible updates at 150 ms and force final update; buffer the shared CONTACT canvas without background erasure.
- Genuine CF build and scroll-range/drag tests pass. Native Honeywell restores 519 contacts, skipped 0; user confirms startup flicker/DEV are acceptable. Both Storage Card2 EXEs hash-verified with B102 rollback; M5 B100 and COM4/data untouched. Wider acceptance remains #37/#38/#35; see [B103 notes](../../docs/development/B103_RAW_NAVIGATION.md).

## B102 - Development candidate: single-line RAW and stable scrollbars

- Show each RAW record on one unwrapped, clipped line with a dedicated horizontal scrollbar; alternate white/light gray in Light and two dark surfaces in Dark. Preserve the last 25 records, redaction and original SD logs; Events still wrap.
- Avoid unchanged native scrollbar bounds/range/page/step/z-order assignments to reduce residual bar flicker. Progress-track clicks no longer dismiss a reconnect notice.
- Genuine CF Release and native startup pass; both Storage Card2 EXEs verified by SHA256 with B101 rollback copies. M5 remains B100, COM4/data untouched. Full native acceptance remains in #36/#35; see [B102 notes](../../docs/development/B102_RAW_TABLE.md).

## B101 - Development candidate: stable DEV scrolling and section cards

- Render DEV as one buffered viewport with an independent scrollbar; changing text no longer moves native child windows. Two intermediate native-control attempts failed physical testing and were replaced after restoring B100 for rollback.
- Add fixed diagnostic cards, borders, accents and theme-aware header bands; preserve the original joke, Demo, truthful progress, status colors and full-wrap Events/RAW.
- Genuine CF Release passes; stage both Storage Card2 EXEs with hash verification and B100 rollback copies. M5 remains B100; COM4 and runtime data untouched. Native acceptance is tracked in #35; see [B101 notes](../../docs/development/B101_DEV_CARDS.md).

## B100 - Development candidate: paired health and fixed DEV

- Credit Tomket/Iron-Panda666 and Codex explicitly in README; describe the author's AI-assisted/vibe-coding workflow, code understanding, human decisions and hardware testing. Distinguish this credit from GitHub's automatic Contributors graph.

- Pair PDA/M5 B100: verified application lease, full-route LINK readiness, fresh scan/node states, forwarded TX/RX and last data RX. Capability-gated local MC/MT heartbeats never reach RF or inflate counters.
- Implement fixed DEV v2 with Demo right, original centered clickable joke, real synchronization, M5 states/colors, separate full-wrap Events/RAW and telemetry below. Own advert summary is session-only; automatic recovery does not steal focus.
- Fix persisted string-dropdown startup InvalidCastException and incorrect selection saving; retain genuine CF compile gate and log constructor settings failures.
- Flash COM3 after full B96 backup and partition comparison; hash verified and serial reports B100. Both Storage Card2 EXEs have verified read-back. Native startup and 240x320 DEV header pass. Remove requested B98 archive files; preserve maps/settings/backups and COM4. Broader device checks remain open. See [B100 notes](../../docs/development/B100_BRIDGE_DEV.md), #34, #28 and #33.

## B99 - Development candidate: Compact Framework startup fix

- Fix B98 missing Int64.Parse at startup; preserve preference format with bounded decimal/hex parsing. Explicit CF mscorlib/NoStdLib prevents desktop-only APIs passing compilation.
- Replace unsupported proxy/route/store/QR helper calls found by the CF compile gate. Detect Storage Card2 for diagnostics.
- Stage verified B99 with Honeywell scan support; native startup passes preferences loading. Retain B98. Back up complete working M5 B88 flash and update COM3 to B96 with verified upload and serial version. COM4 is untouched; broader device acceptance remains pending. See [B99 notes](../../docs/development/B99_CF_STARTUP.md) and #33.

## B98 - Development candidate: preferences, language preview and units

- 2026-10-12: at the user's request, stage B98 with device-owned Honeywell scan support to both existing executable paths on Dolphin 6110 Storage Card2. Read-back hashes verify transfer; retain B95 backups and archive obsolete installers/notes. Preserve maps/user data; M5 is not flashed. Allow a local `HoneywellSdkPath` build override without committing vendor binaries.
- Document persisted language IDs, CE language fallback, partial-translation behavior, save debounce/modal lifecycle, checksum limits and display-only unit conversion in source comments.
- Save general local preferences immediately for choices, after 500 ms for text and on deactivation/close; restore the newest valid checksummed snapshot after interruption. Existing position/PIN stores remain.
- Add automatic OS UI-language detection and manual English/DE/PL/SK/CZ preview choices. Add metric default, imperial and nautical distance/map-scale display, preserving metric protocol/export values.
- Translate six supplied Imperial jokes to English and rotate an OK popup on manual selection, without a startup popup. Switch the actual DEV API caption with MC/MT.
- Move Demo to the right of the English DEV/Synchronization preview heading. The larger DEV/SET redesign remains a proposal. See [B98 notes](../../docs/development/B98_APP_PREFERENCES.md); physical acceptance is pending in #31/#32. B96 M5 remains unchanged; the initial source push did not deploy to SD or create a product release.

## B97 - Development candidate: shared map and control layout

- Merge neighbouring map groups for both MeshCore and Meshtastic, using the same font-aware groups for rendering and hit testing. Preserve full counts, local marker and high-zoom individual nodes.
- Center shared painted controls and explicitly center native WinCE buttons. Light is the default; Dark remains selectable. Physical layout acceptance is pending.
- Document two DEV layouts, real-event synchronization, a proposed Slate theme and organized SET navigation with a separate Time/UTC page. These remain proposals. PDA B97 pairs with unchanged B96 bridge firmware. See [B97 notes](../../docs/development/B97_UI_REVIEW.md), [issue #27](https://github.com/Iron-panda666/MeshPDA-CE/issues/27) and [issue #28](https://github.com/Iron-panda666/MeshPDA-CE/issues/28).

## B96 - Development candidate: MeshCore node recovery

- M5 retries only the selected MeshCore node with asynchronous discovery and bounded backoff, without an overall charging deadline. Explicit disconnect and route/target/protocol changes cancel retries.
- PDA displays WAIT for an absent node and verifies a fresh handshake before ON. Bridge heartbeat loss displays OFF and reopens the PDA transport. Preserve chat/contacts and do not replay interrupted commands.
- Fix the existing camera-only compile error when the optional Honeywell SDK is absent. Compilation is separate from device acceptance; no SD deployment or firmware flash is included. See [B96 notes](../../docs/development/B96_NODE_RECONNECT.md) and [issue #26](https://github.com/Iron-panda666/MeshPDA-CE/issues/26).

## B95 - Development candidate: automatic QR reader selection

- Extend MeshCore contact import with a source selector: **Auto**, **Honeywell scanner**, or **Camera**. Auto uses the Honeywell scanner when its SDK and device decoder connect; otherwise it opens the Windows Mobile still-camera dialog.
- Decode captured JPEG QR images locally with the ZXing.Net Windows CE/.NET Compact Framework 3.5 build. Captured photos are temporary and are removed after decoding; no photo is retained. Manual QR text entry remains available.
- Add the 532,480-byte ZXing.Net decoder beside the PDA executable. B95's built EXE plus Honeywell and ZXing decoder DLLs total 1,253,576 bytes, about 75% above B94's 717,000-byte EXE-plus-Honeywell payload. Camera use also allocates image memory, so behavior on low-memory PDA models still needs device acceptance.
- B95 remains a development candidate. Build validation does not confirm camera availability or QR decoding on each PDA model. See [B95 camera QR notes](../../docs/development/B95_CAMERA_QR.md) and [MeshCore contact QR guide](../../docs/user-guides/MESHCORE_CONTACT_QR.md).

## B94 - Development candidate: MeshCore QR contacts and Honeywell scanner

- Display the connected MeshCore identity as a `meshcore://contact/add` QR. Import standard contact QR/text, a full public key, or a legacy MeshCore contact-packet QR. Standard contacts are saved locally and added to a connected node with public-key readback verification.
- When node contact storage is full, only offer a repeater after a complete node contact sync and only if it is non-favorite, at least 30 days unheard, and has no unread messages or direct-message history. Ask before removing it from the node; keep the PDA's local contact record.
- Use the Honeywell DecodeAssembly SDK only in the contact import dialog, after the user arms scanning. Builds without the local SDK retain manual import. Vendor SDK binaries are not committed.
- The B94 Release EXE and Honeywell decode assembly are staged on SD card H:. `H:\maps` was measured at 528,528 files (about 5.0 GB); the local file-operation guard rejected the requested recursive deletion, so the map tiles remain. The downloader archive and PDA app data/logs/backups were preserved. M5 firmware is unchanged. Physical Honeywell scan acceptance is still pending, and B94 is not an A-series product release.
- See [B94 implementation notes](../../docs/development/B94_MESHCORE_CONTACT_QR.md) and the [contact QR user guide](../../docs/user-guides/MESHCORE_CONTACT_QR.md).

## B93 - Development candidate: Meshtastic channel management

- Add Meshtastic channel add/edit/delete controls to CAN. New channels use an empty secondary slot; the primary slot cannot be deleted. Edits preserve unrelated channel settings, and name/key writes use the node's authenticated admin session.
- Read the target channel first to obtain the session passkey, apply the change, then request the channel again and compare the returned name, role and PSK. The app reports success only after the readback matches.
- Add no-encryption, default/simple-key and AES-128/AES-256 choices. AES keys are generated with the same cryptographic random generator already used for MeshCore private-channel keys. Channel secrets remain in memory for the live operation; they are not written to protocol stores or logs.
- B90 captures Meshtastic UI callbacks safely and adds worker/session receive telemetry. B91 adds stable node details, RX packet/port diagnostics, chat receipt time and centered map cluster labels. B92 unifies BLE Conn/Disconnect behavior and Meshtastic map details. See the [B90](../../docs/development/B90_MESHTASTIC_UI_EVENTS.md), [B91](../../docs/development/B91_MESHTASTIC_UI_AND_RX.md), [B92](../../docs/development/B92_BLE_FLOW_AND_MAP_DETAILS.md) and [B93](../../docs/development/B93_MESHTASTIC_CHANNELS.md) notes.
- B93 was source development only. Physical UI, PSK agreement, node readback and RF reception still need PDA/node acceptance.

## B89 - Development: Meshtastic Bluetooth SPP receive reliability

- Use `SerialPort.ReadByte`/`Read` with a bounded 500 ms idle timeout for Meshtastic SPP framing, retaining partial frame-header and payload state across idle periods. TCP framing and MeshCore behavior are unchanged. Physical retest through the PDA is pending; Meshtastic over Wi-Fi remains unverified.
- M5 firmware has no functional change; the B89 identifier is paired for build/package provenance. Do not reflash M5 for this PDA-side candidate.

## B88 - Development: protocol transport, storage and advert refresh

- B88 development candidate: Meshtastic FromNum/read queue, confirmed
  512-byte ATT operations, PDA SPP routes, TCP partial-write handling and
  protocol-specific restart data/DEV logs. Both components remain B-series;
  hardware acceptance is pending. [Implementation notes](../../docs/development/B88_MESHTASTIC_PROTOCOL_STORAGE.md).
- Handle known-contact advert `0x80`: bounded, deduplicated low-priority `0x1E`
  readbacks refresh contact/map data while preserving local notes and favorites.
  Validate the complete public key and contact payload; defer SD persistence.
- The observed 365 entries were 364 cached contacts plus the local node, not a
  demonstrated capacity limit. Keep existing capacity settings unchanged.
- Remaining device acceptance and planned features are tracked in TODO; overheard-repeat feedback and QR/contact sharing are not part of A87.

## A87 - Working milestone: adverts, channels and chat contacts

Date: 2026-10-05

- Promote the current development line to **A87 / working**, as requested by the user. PDA display/assembly/native metadata is `03-A87` / `0.3.87.0`; matching unified M5 identifies as A87. No B87 package is distributed.
- Include B83-B86 control lock, per-node BLE PIN/native keyboard, channel switching, actual hashtag/private-channel Add/Reload and Room conversations.
- SET My Advert offers Zero Hop/Flood with the connected node's name/location-policy preview, standard command queue and explicit accepted/error/unknown result. No automatic RF retry or custom node firmware.
- Hold an incoming sender name for contact detail or private conversation. Key prefixes resolve uniquely; channel names require selection, duplicates/unknown senders offer a picker. Dragging cancels the hold and scrolls.
- Center map cluster counts using measured text size, including `99+`; fix SelfInfo name offset after SF/CR. M5 functional source is unchanged; existing B84/B86 supports these app features.
- Complete ZIP contains EXE, identical CAB executable, one M5 image, user guides, build record and checksums. Release stays private. Publication does not update SD/M5. New physical UI/advert checks remain explicit in [A87 notes](../../docs/development/A87_WORKING.md); working status follows the user's reports and release request.

## B83-B86 - Internal development history (not distributed)

- Internal B86: CAN Add now configures hashtag or private-key channels in a free node slot, protects Public/existing channels and verifies name/key readback. CAN Reload follows advertised capacity and refreshes current node slots. Rooms adds server selection, masked login, confirmed permissions, selected-server import if absent, separate chats, author prefixes, direct posting, periodic keepalive and local Leave. Native SIP editors and credential-buffer redaction are included. PDA/M5 compile; [implementation notes](../../docs/development/B86_CHANNELS_ROOMS.md); physical acceptance remains open. M5 functional behavior is unchanged; only paired metadata advances.

- Internal B85: MSG Channels cycles configured node slots with wraparound, hardware Left/Right and a title picker with unread counts. CAN rows open their chat; channel/contact drafts and scroll positions survive view switching during the session. Background DMs no longer silently change the recipient. M5 changes only its paired version identifier; current B84 firmware remains compatible. [Implementation notes](../../docs/development/B85_CHANNEL_CHAT.md); physical UI acceptance pending.

- Internal B84: per-node six-digit MeshCore BLE PIN, redacted transport commands and automatic Windows Mobile keyboard with visible Hotovo, portrait/landscape geometry and QVGA/VGA support. Unified M5 retains B83 physical B lock and all four modes. [Implementation notes](../../docs/development/B84_PIN_KEYBOARD.md); device acceptance pending.

- Internal B83: replace M5 hardware scan with a three-second B control lock, show header/footer LOCK and block physical A/joystick mode changes. Keep app scan and forwarding active during holds; PDA changes are version metadata only. [Issue #23](https://github.com/Iron-panda666/MeshPDA-CE/issues/23) / [implementation notes](../../docs/development/B83_BUTTON_LOCK.md).
- B86 implements real CAN Add and Reload; device acceptance remains #19/#20. Room acceptance is #24. Overheard-repeat UI remains #21 and controlled visible Public/#test ping/pong remains #22.
- Clock/SNTP/RTC/GPS, selected-contact/DM checks, prolonged operation, reverse switching, TCP targets, exit/reconnect, Meshtastic regression and CAB installation remain device-validation work.
- Internal B80-B82 diagnosed MTU ordering/capacity, hidden DM failures/missing node contacts and a stale node clock used for our timestamps. Their fixes ship in A82; debug packages remain local. [MTU](../../docs/development/MESHCORE_BLE_MTU.md), [chat/contact](../../docs/development/B81_CHAT_CONTACT.md) and [clock](../../docs/development/B82_CLOCK.md) notes retain the detailed evidence.

## A82 - Clock, chat and selected contacts

Date: 2026-10-04

- Pair PDA `03-A82` / `0.3.82.0` with one unified M5 firmware reporting `A82`; retain all four A-button modes and the Bluedroid host.
- Request local MTU517 once after OPEN, accept the peer's actual negotiated capacity and check completed writes. Reject oversize frames explicitly instead of truncating them. Preserve the complete-frame PSRAM queue and partial transport writes.
- On connection read node UTC, set native PDA UTC and read back; show refusal, mismatch and timeout. Never add a stale node offset to outgoing timestamps. Add explicit SNTP and Sync node controls in SET.
- Mirror PDA UTC in M5 BM8563 as a checked backup only. It never independently overwrites node time. Fresh-GPS policy belongs to the optional private Companion, not a requirement for ordinary MeshCore nodes.
- Preserve correct incoming sender timestamps after the user's clarification. Use PDA time for our own local/transmit timestamps; retain arrival order and separate receipt metadata.
- Add MSG hardware/touch scrolling. Show direct-send bubbles before enqueueing, route failures to the recipient chat and correlate direct ACKs by hash.
- Add one selected stored contact to the node only if absent, using full-key preflight/readback and a new flood route. No bulk overwrite, identity transfer or automatic RF resend.
- The user reports hardware current after B82 preparation. Initial B80 BT/CONT/CAN responsiveness and fresh Public/#test application parsing are recorded. A82 is a metadata rebuild; publication does not flash hardware or update SD. Detailed clock/SNTP/RTC/GPS, selected-contact/DM, prolonged-mode and CAB checks remain pending.
- Complete ZIP includes portable EXE, matching CAB, one unified M5 BIN, empty maps/log/data/backup/UART folders, instructions, checksums and exact source/build record. Retain A79/A82 milestones, latest three A78/A79/A82 and permanent A74/A76/A77 references. Debug B-series packages are not distributed.
- Build anchor `ccdcd903b9888eaef663d4ecb9cccd778e905053`, tag `meshpdace-A82`; PDA/unified M5/CAB compile and CAB embeds identical EXE. ZIP 1,963,208 bytes, SHA256 `6a7c463d37eae45aa37554e8c12f2559156ec492a4d9a0109b130eec7a74c75e`; all23 prior ZIP/protected files retain their hashes.
- Uploaded source/docs/package to main and published A82 as a private GitHub prerelease while specific device acceptance remains pending. Authenticated repository and Release ZIP downloads match the local hash; repository member manifest also matches. Separate private Heltec clock distribution is published with its own source tag/verified checksum. Publication performs no hardware flashing or SD changes.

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
