# Historical record — see current status for installation

# Codex handoff for MeshPDA-CE

## Portable contact import candidate — 2026-10-26

Isolated branch codex/portable-contact-import started from PR #66 head d09fee9 and now includes the current main installation documentation, not unpublished local A117. PDA candidate 0.3.116.1 removes the Honeywell reference and uses the verified official ZXing.Net CF binary. See docs/development/PORTABLE_CONTACT_IMPORT.md and issue #67. M5/accepted archives remain unchanged; device acceptance and independent license reviews stay open.

## 2026-10-26 - Main first-installation documentation

Route audit: main A116 and local A117 lack M5 Wi-Fi discovery/PDA SSID setup; legacy PMB WIFI does not support SSIDs containing spaces (#72). Document TCP steps and Set target's wrong Wi-Fi dispatch in BT mode (#73); Connect already uses SPP correctly. Local A117 names/help match the M5 full names (#74), with unchanged numeric route IDs/PMB strings and a genuine CF Release build. Native changes remain local; downloaded A116 still says BT COM->TCP. See [TCP guide](../../docs/user-guides/BRIDGE_TCP_SETUP.md).
WPA2 clarification: WiFi>Bridge>TCP is primarily a legacy-PDA Wi-Fi compatibility gateway. Existing WIFI_AP_STA plus WiFi.begin supports the home-WLAN station side; A116 soft-AP remains WPA-PSK/TKIP. Document preservation of the router's WPA2 setting separately from the first link's weaker security, with no isolation/Internet-router or completed device-test claim. Documentation only.

TCP clarification: RebuildConnectModeOptions exposes M5 TCP targets only in Expert, with BT labelled BT COM->TCP in the app. PrepareMeshtasticTcpBridge configures native Meshtastic targets; MeshCore Connect rejects modes 1/2. PC/USB and NT/BLE proxy are separate PC-helper paths, not mandatory helpers for a native TCP node. README/BRIDGE_SETUP distinguish them and explain reachable addresses versus local 127.0.0.1. Source inspection only; no device/RF operation.

User requests an ordered M5/Windows Mobile/PDA first-install guide and removal of obsolete hx4700 gallery images on main. README now starts from prepared A116 and separate 0.3.116.1 QR downloads, not an A87 build. PlatformIO is the maintained M5 path; the supplied A116 BIN is an application-only compatible-layout update at 0x10000. Blank-device upload and Arduino IDE portability are not asserted as device-tested. Node Android initialization and explicit BLE disconnection remain required. Historical setup images retain their aspect/preview sizes; both PDFs are rebuilt with project metadata. No replacement gallery claims current hardware acceptance.

Publish only documentation, sanitized guide assets, selected license texts, the publication-audit helper and exact already prepared ZIPs. Native A116 PDA/M5 source is unchanged; QR implementation stays in open PR #68, privacy/source maintenance stays in #66, local A117 is not bundled or overwritten. No hardware operation, RF send, tag or GitHub Release. Historical Honeywell-linked A116 and Meshtastic/LGPL review remain open; official candidate ZXing bytes are distinguished from the historical main DLL.


Publication maintenance 2026-10-25: the current downloadable package now contains the exact accepted A116 pair with license/source materials; older ordinary ZIPs are historical. See [maintenance evidence](../../docs/development/PRIVACY_RELEASE_20261025.md). Historical build/deployment statements below describe their original dates.

## Current working main promotion — A116

2026-10-14 user confirms A116 is the working A-series and requests replacing A87 as primary. Integrate deployed A116 source with main; resolve only documentation conflicts, retaining meaningful main plan additions and privacy rules. PDA/M5 code remains identical to installed source 307c989; existing hashes/deployment evidence remain valid. Current working table/badge is A116; A87 files/tags remain historical rollback. Pending feature-specific Issues stay open; no new package/tag/release, device write or RF operation in this promotion.

## Current A116 paired update

2026-10-14 user explicitly requests A-series naming, synchronized PDA/M5 labels, deployment and clean source publication. Do not ship internal logs/settings/channels/favorites/node/router/Room records; every user makes their own. AGENTS forbids exact GPS in images; two old mock PNGs replaced by safe SVG references. Preserve PDA data/maps and latest two rollback archives. First next-build TODO priorities: regions #57, automatic advert #64 and MT receipts #65.

A116 retains B116 and adds explicit SET DATA PDA/node/both list cleanup (#63), local/node favorite and own-key protection, private backup-before-delete, MC full-key verification and MT secure fresh-NodeDB removal/readback. No actual list cleanup executed. Production MT transaction 14 and local cleanup cases plus previous suites pass with generic/Honeywell CF builds. Deploy Previous B113, because B116 never reached PDA.

M5 COM3 confirmed CH9102/ESP32-PICO-V3-02. B100 8MB flash backed up privately on PC, partitions matched, A116 application written at 0x10000/hash-verified. Firmware SHA256 215878043BBD916E47D896064FC20738F67D2BFC393454BC114E1755C83A1224; UART A116. NVS 149 vs149 values: only boot count changed; settings/bonds preserved. COM4 Dual not flashed. PDA dock now connected; private history/log captured confirms one identical incoming-message/sender-time pair, without proving RF cause. PDA A116 subsequently installed/readback verified at both EXE paths, SHA256 06904CA14F851764BB9E71CBA62B3B649AC29908BC585B174F7768471C3CD4AF, source 307c989. Native bootstrap chooser/APP start pass. Current metadata at both paths updated/readback; root settings/profile byte-identical after launch. Card cleanup removed 52 obsolete files/one old rollback folder, 9,964,372 bytes after independent PC backup/hash verification. Exactly two rollbacks: before-A116 (B113), before-B113 (B112). Maps and private stores preserved; no actual list-clearing action executed.

## Current B116 work — contact reception and message details

2026-10-14: user provides actual B113 Echo duplicate screenshots and says dock connected. Services RapiMgr/WcesComm run, but PnP exposes no connected PDA and repeated read-only RAPI attempts return PDA connection unavailable. Asked user to verify WMDC Connected/reseat. Fresh private history/log capture and deployment are not complete; last verified device remains B113 / M5 B100. Do not claim a cause for the Echo duplication without frames; preserve existing history.

B116 retains B115's guard, hides Add to node using current full-key node membership (Room Join/Leave preserved), reserves a second-row unread badge, and uses max(actual advert epoch, local incoming DM/telemetry time) for Last heard. Cache upsert/restore no longer resets reception age to advert age. MC/MT bubble/header hold opens a menu with Message details; MC sender actions remain. A scrollable readonly details form shows only supplied fields, and chat-reception.tsv uses existing checked .new/.previous stores and compatible 16-field history. MC packed path bytes retain 128–191 as 3B Flood, 255 as non-flood; unknown routes/RSSI remain unavailable. No radio/node settings, sends, firmware flash, file cleanup or app closure in this turn.

36 production packet metadata/packed-path/recovery cases pass with prior receipt/features/admin/composer/routing/map/navigation/preferences/health cases and generic/Honeywell Compact Framework builds. EXE 0.3.116.0, CF 3.5, 36 embedded emoji; SHA256 636D0E6B3F961ADDD542D8157B40C489ECC0BBF46539547194640CD5575EFB99. Native deployment/appearance and #59–#62 stay pending. To deploy use Previous B113, not B115 (never deployed), preserve current settings/data/maps and retain only the last two rollback archives after verified PC backup of the oldest.

## Previous B115 work — received-message duplicate guard

User confirms two received copies in Echo_snp_L1, excluding outgoing-plus-echo. Current RAPI attempts report PDA connection unavailable; fresh frames/history cannot establish the exact cause. B113 parser had no message-level duplicate filter. B115 guards valid MC inbox messages before chat/unread/Room insertion, using receiver/sender/channel/author/timestamp/type/exact decoded content and ignoring v2/v3/path/SNR differences. Cache is 512/30min, monotonic with rollover, and recent receipt fingerprints/UTC times use the existing protocol-store recovery mechanism for reconnect/restart continuity. Timestamp-zero messages remain visible; distinct sender time/content/type/author/scope is retained. An ignored frame still completes/drains the inbox command. Existing duplicate history and MT handling are unchanged.

Production 21 received-message cases plus generic/Honeywell CF builds and prior feature/admin/composer/routing/navigation/map/preferences/health checks pass. EXE 0.3.115.0, CF mscorlib 3.5, 36 embedded PNGs; SHA256 061315A690EEDA9C98DDE98449DB907F77CFF7E25D15EC48221266E471E93AFA. B115 is not deployed while dock is unavailable; last verified PDA is B113, M5 B100. #59 remains open for actual Echo packet and native acceptance. No node settings, firmware, RF sends or history deletion occurred. B114 routes/regions and #53–#57 acceptance remain pending; no automatic-after-sync advert has been implemented.

2026-10-13 #58 resolved: the default GitHub main page now contains the approved Field Amber banner, centered local badges/navigation and 160 px click-through gallery, plus the explicit four-step Android-first initialization in README and the A87 setup guide (main docs commits e9aa61f and 759651b). Verified using the GitHub file API with ref omitted (default branch), fetched origin/main, and local 1120/736/360/320 rendering/link checks. B114 application code stays on its development branch; no candidate promotion is implied.

Renewed card retention is exactly two rollback folders: _archive-before-B112-20261013 (B111 EXEs/metadata restored from the verified PC archive) and _archive-before-B113-20261013 (B112 EXEs/metadata). Old B98 contained only five preserved B88 rollback artifacts; all were independently backed up/hash-verified to PC before removing that folder, reclaiming another 2,502,964 bytes. Maps and private data remain. Both current metadata sets now correctly identify B113 instead of stale B112; the root EXE still hashes AF2F94673CF03C164E9EEB68037882E6BB9ABA5B88E3673DA3DFB4B033C0F4F2. No app close, binary replacement, firmware flash or RF test occurred in this correction.

## Current B114 work

MC MSG exposes actual Direct/Flood and DELIVERED only on existing hash-correlated ACK; NO ACK is bounded and permits a late ACK. A separate delivery row shares scroll-height geometry. MC route/scope preferences are identity/peer scoped in routes.tsv; actual message modes are a bounded checked sidecar retaining the existing 16-field history for rollback compatibility. Restoring history clears stale ACK hashes. Auto/Flood/learned Direct/manual route modes prepare full-key contact snapshots with favourite/name/GPS preservation and verify node readback before explicit text. Checked continuations run ahead of polls with fixed-start deadlines, capability-gated node-global scope and reset; session loss discards preparation. The ordered map picker is a stored-position geographical overview, not the tiled map. Public hashtag scopes only; repeater ACL/private transport-key management is not claimed.

SET NETWORK / REGIONS exposes checked default-scope and radio writes. Official offline preset snapshot from api.meshcore.nz on 2026-10-13 includes Czech Narrow; no PDA Internet fetch or automatic radio change. MT retains its existing NODE region settings; no new MT delivery receipts or MC manual routes are inferred for MT. No M5/COM4 flash, auto advert, text or telemetry was sent. User-authorized Dual coordinate change already read back with all other self-info fields preserved; private location/raw logs remain ignored.

Genuine generic/Honeywell CF builds and 163 feature, 31 admin, 104 composer and 121 routing assertions pass, alongside navigation/map/preferences/health checks. EXE is 0.3.114.0, CF mscorlib 3.5, 36 embedded PNGs; SHA256 D41EDFF2F30E1B087536AE5020440E325D44A60592AF0CB4D08279006490E666. README link/layout checks pass. B114 is not yet deployed: the PDA stays running B113 during DM investigation. Sgd's 08:27 send has node acceptance but no subsequent captured ACK; its historical radio mode is unknown. The 08:05 Direct send to Tomket-mobile did receive ACK. Do not claim Android displayed/read either message from node ACK alone. Native/RF acceptance #53–#57 remains open; see the route/region/delivery guide.

The earlier B113 follow-ups below are retained as preparation notes; their date/picker changes are included in the B114 source candidate.

User-authorized card cleanup completed after independently hash-verified PC backup of every enumerated artifact: 238 old files, 15 archive directories, 47,123,993 bytes reclaimed. Manifest has zero map/data/backup/current-EXE paths. Both current EXEs still read back AF2F94673CF03C164E9EEB68037882E6BB9ABA5B88E3673DA3DFB4B033C0F4F2 (deployed B113), maps/Evropa - EP8-12 and both B112 rollback EXEs in _archive-before-B113-20261013 remain. Host manifest/deletion journal/location captures stay private outside Git. Current helper executables are in _tools; retired helpers in older archives were backed up before deletion. No app close occurred during cleanup. B114 date/picker/routes/regions still require deployment/device acceptance.

B113 picker follow-up (#54): compact 32 px small-screen / 48 px VGA cells, up to 12 columns, conditional 10/20 px right rail, HW selection reveal, Enter insertion and Done/Escape dismissal. Shell SIP button is hidden on picker activation and main fullscreen policy restored in finally. Existing 36-entry catalog and one-draft Unicode insertion remain unchanged. Feature checks now 163, composer 104; generic/Honeywell CF builds pass. Native QVGA/VGA and shell restoration remain pending; picker/date updates are not yet on PDA.

B113 working-tree follow-up (#53): shared chat painting now shows stored local `dd.MM.yyyy HH:mm` for MC/MT incoming/outgoing private/channel history, preserving delivery and repeat metadata. Generic and Honeywell Compact Framework builds and focused checks pass. Desktop QVGA width estimate: 160 px including SENT/R12/ACK ticks versus 186 px available at the normal font. This date change has not been deployed; avoid stopping the running PDA during the current private-message diagnostic session. Physical small-display acceptance remains pending.

Current source: **PDA B114 / M5 B100 development candidate**, branch `codex/node-reconnect`, based on B95 `568f33bf`. A87 remains the retained working milestone.

## Previous task: B112 inline emoji composer

User asks to draw the emoji inside the input field instead of native surrogate squares (#50, related #47/#46). A buffered visible composer shares the existing native Unicode TextBox draft/caret/selection, with its focusable window clipped offscreen for SIP/HW input and clipboard shortcuts. No second draft or ASCII alias/wire conversion. Shared measured token layout drives text/PNG painting, stylus caret/drag selection and HW moves; selection's active end scrolls into view. Whole-cluster replacement/backspace/delete protects surrogate/variation/skin/CRLF. Fallback keyboard edits through the same routines. Remove the separate preview row; retain picker and conversation/history logic.

Production composer checks pass 96 assertions, plus 159 feature/31 admin and previous navigation/preferences/health checks; genuine generic/Honeywell CF builds pass. Native SIP/HW/fallback typing, inline image, selection, deletion, long drafts and wider MC/MT/VGA remain separate device acceptance. Timer/bitmap/regions are disposed; positions invalidate on font/width/text change. SHA256 058B170551482F55D5B5812A05D7D4615801788491FADC83A4DB9F41A9984FA3. See [B112 editor](../../docs/development/B112_INLINE_EMOJI_COMPOSER.md). M5 B100 and COM4 stay unchanged.

B112 is staged/readback verified at both Storage Card2 EXE paths with B111 rollback in _archive-before-B112-20261013. Native bootstrap confirms 0.3.112.0/CLR 3.5.9198.0 chooser/start; launch screenshot shows protocol choice. User has been asked to verify a mixed Ahoj/emoji/test draft and whole-emoji Backspace, leaving the field open for dock inspection. No test message is sent automatically. Private raw captures stay ignored.

## Previous task: B111 compact emoji picker

2026-10-13 user confirms B110 emoji rendering, advert confirmed/OK and scrolling works. Record those scopes; full MC/MT/VGA, restart-history and RF acceptance remain separate. B111 removes each caption, centers larger pictograms and expands 24 to 36 using 12 original PNGs from the same pinned Apache Noto revision. A shared column calculation drives paint/touch/HW navigation (six on QVGA, up to eight landscape/VGA). Preserve lazy decode/disposal and actual Unicode in editor/storage/wire. Two native editor squares can represent one supplementary Unicode scalar as two UTF-16 units; the PNG preview remains the readable representation. No custom editor or ASCII alias replacement.

Expanded feature suite passes 159 assertions, production transaction 31 and prior navigation/preferences/bridge-health checks; generic/Honeywell CF builds pass. Candidate binary SHA256 A88D3C2FCB0D7FD8EFF60742D4E059982DD7F42ADC52700B486FB49EBD4103EF. See [B111 changes/evidence](../../docs/development/B111_EMOJI_PICKER.md). B111 native layout is separate from B110 acceptance. M5 B100 and COM4 remain unchanged.

Both B111 executable copies and accompanying metadata read back verified on Storage Card2; previous B110 is archived in _archive-before-B111-20261013. Fresh bootstrap confirms 0.3.111.0/CLR 3.5.9198.0 chooser/start. User opened the picker; private native capture shows 36 unclipped centered icons in 6x6 on Honeywell QVGA. HW/caret/landscape/VGA and Android exchange remain separate. Implementation source 4c985a4956e53a20ec4e18b5ad9fd819036d90fa; no automated RF send.

## Previous task: B110 telemetry, profiles, emoji and RF feedback

User accepted improved B109 input but reported oldest MSG reach; B110 aligns pixel/font/emoji row extent with actual top/bottom dock overlap and pointer capture. Implements real MC tagged BASE/ENV telemetry (self 0x27, remote 0x32/0x8C), MT typed requests with firmware Data.request_id field6 correlation, full reading modal and local private MSG entries. No app auto-responder: incoming MC requests are not exposed by Companion; observed MT requests remain node-owned. One request, monotonic timeout/session guard, no replay; defer MC async commands that would replace the node's pending slot.

Three preference files keep shared UI separate from MC/MT endpoint/COM/map/conversation choices, with legacy migration and checked recovery; startup still explicitly chooses protocol. COM uses its name. CONT My detail/Advert has requested/type/accepted/result history keyed by full identity; no inferred remote delivery. 24 pinned Apache2 Noto PNGs, touch/HW picker and composer preview render Unicode while preserving on-air UTF8. Supplementary emoji matching compares code units, not old Windows collation.

MC repeats reconstruct only own ciphertext and match 0x88 flood logs, dedup unique paths, resolve 1/2/3-byte prefixes only when unique and bound 32 packets/64 paths/15 minutes. DEV shows paths and MSG R counts; no ACK/delivery claim. MT Share/interval Off writes all-active-channel precision0 with secure readback before merged position config and final WantConfig verification; local NodeDB refresh never requests RF position. Preserve unknown config/PSK fields; fix the old compound raw-field length-prefix skip. Pending admin keys wipe on stop; no replay/automatic rollback on partial failure.

2026-10-13 dock steering: user reports Wi-Fi stays on after reapplying WMDC allow-data checkbox; existing inbound TCP5721 desktop-passthrough block remains enabled. M5 UART is B100/ready/authenticated BLE but no current AP client. Separate B109 reconnect log contains no_response at Profile/Mode/Select/PIN, incorrectly labeled a PIN rejection. B110 validates each ack and uses bounded DataAvailable/monotonic reply polls; user subsequently confirmed radio on but no AP association, then successful MeshCore reconnection after joining MeshPDA-Bridge. Full Wi-Fi/SPP regression remains #49. Do not erase bonds/change PIN/COM4 or weaken internet isolation. The separate older M5 acceptance report does not close this new case.

See [B110 contract/tests](../../docs/development/B110_TELEMETRY_AND_PROFILES.md) and [user guide](../../docs/user-guides/TELEMETRY_PROFILES_AND_EMOJI.md). Feature suite 133 assertions, production transaction 31, prior preference/health/navigation checks and generic/Honeywell CF builds pass; 24 resources and CF mscorlib metadata are verified. Both SD EXEs are hash-verified as 7077086A6194BB337CC9CE7BEAC6C74C5110DFDA27E1487B98E75B0A40293511, with B109/initial-B110 rollback in _archive-before-B110-20261013. An old B109 modal stayed open at the first launch attempt; Fresh bootstrap confirms app 0.3.110.0/CLR 3.5.9198.0, chooser and APP start. User confirmed normal exit/relaunch and successful MeshCore Wi-Fi reconnection after restoring AP association; native capture shows ON/contact detail. Feature-specific acceptance is still pending; the preceding B110 is preserved in _archive-before-B110-20261013-r2. M5 firmware, private maps/contact keys/history and protected baselines stay untouched. No CAB/ZIP/tag/Release; Project board tooling remains unavailable. Earlier task sections are historical.

## Current task: B109 MSG touch and hardware navigation

User reports #test/other MSG channels fail scrolling and HW Up/Down. The editable-field guard preceded chat routing; pointer drag existed only on MC sender hits and the rail was paging-only. B109 passes the empty/closed editor guard, preserves actual draft/keyboard keys, and adds common MC/MT body/thumb drag with sender-long-press/tap preservation. Per-conversation message/pixel anchors preserve matching RX and hidden-view reading position, releasing evicted message references on RAM trimming; latest view and outgoing live-follow remain. Explicit/blank line breaks now count in both painting and scroll height. Production-model focus/thumb/overflow/multiline/RX/trim/view tests and genuine CF build pass. Both SD EXEs read-back SHA256 8888849B073CA928A2FB9EE315CD94CE4B7EAAAED86DD3FA8017BDBFD12D5F4C; B108 rollback retained, native chooser/start passes. Interactive #46 acceptance pending; no automated message sending/history cleanup. M5 B100/COM4/user data unchanged; see [B109 notes](../../docs/development/B109_MSG_NAVIGATION.md).

## Current task: B108 first SET transition and favorite-safe local clear

User video confirms native SET headers over the old CONTACT canvas during the first transition. B108 prepares captions/selection before visibility, skips unchanged native writes, caches logical ordering and guards layout reentry; SET clears its complete background and refreshes the first page with a private duration log. Preserve B107 chooser, 24-row contact restore, accepted Amber/RAW and SET keyboard semantics. Clear now commits a staged active-protocol kept-row snapshot before removing authoritative MC/MT records; Favorite and own-node metadata survive, original stores remain in unique backups, incomplete restore/Demo block cleanup, and subset-export failures are reported separately. Synthetic plan/reload/staging/locked-file/promotion/rollback tests and genuine CF build pass. Both Storage Card2 EXEs read back as SHA256 486A521C4795D4F1884854B8A116F7D018831676D1C4B5047C41B4A75FEA1C72; B107 rollback retained. Native chooser-ready and APP start pass; first transition and actual clear/restart acceptance remain #40/#44. No real contact clear was automated. See [B108 notes](../../docs/development/B108_SET_AND_CLEAR.md) and [cleanup guide](../../docs/user-guides/LOCAL_CLEANUP.md).

Separate read-only telemetry diagnosis: private B107 MC log records a request at 09:34:44, but RequestMeshCoreTelemetryForSelected sends SyncNextMessage 0x0A and gets inbox-empty. No remote telemetry request was sent by that action. Push 0x8B is also only generically logged. Track supported request/response/error/timeout implementation in #45; do not claim this is repaired by B108. Keep private contact identifiers and message contents out of Git. M5 B100/COM4/maps/settings/history remain unchanged.

## Current task: README centered header and thumbnails

User requested badges side by side when possible, centered wrap/stack at narrow widths, centered navigation/actions with about 1.5 cm spacing, and smaller click-to-enlarge screens. README uses one `p align="center"`, scaled inline linked badges and three breaks between groups (local gaps 53–56 px). No custom README CSS/scripts. Gallery is centered 160 px linked thumbnails opening original PNGs. Local 1120/736/360/320 checks confirm centered rows, stacking, no page overflow and full-image navigation. Original images/PDA B107/M5 B100 unchanged. Source/design review remains #42; see branding notes. No binary rebuild, device writes, package or release.

## Current task: B107 chooser regression after normal exit

Saved screen selection restoration invoked ScreenSettingChanged → ShowPanel and hid the launch chooser. Initial B106 startup/theme checks missed that navigation failure; user confirms normal SET EXIT, not forced shutdown. Guard restore callbacks, preserve chooser visibility during genuine screen changes, explicitly show chooser after all preferences/PINs load. Genuine CF build/both SD readback pass; SHA256 BE3ED7995CA5362C5E3D064B5CD4465077134D2FD8D0A99597AAFF4860F8974A. Native bootstrap records chooser ready after settings, then APP start; subsequent capture shows MC incremental contact restore. User confirms chooser returned and selected protocol/app works again; wider both-choice/screen-option/lifecycle checks remain #43. B106 rollback retained; no settings resets. M5 B100/COM4/data unchanged; [B107 notes](../../docs/development/B107_PROTOCOL_CHOOSER.md).

## Current task: B106 Field Amber and approved README

User now explicitly authorized implementing Field Amber and publishing the new README/banner/badges (the earlier proposal-only restriction no longer applies to Amber/README). Theme stable ID 2 preserves Dark 0/Light 1 and Light default. Separate accent-ink/navigation/header/RAW tokens avoid white text on pale amber and stale blue fills; shared MC/MT selection controls and cached DEV repaint update on theme changes without resetting unread state. User specifically reported initial B106 RAW too dark; revised RAW uses #34363A/#4E5054 with ivory text and leaves other original Amber surfaces unchanged. After dock connectivity returned, revised B106 was staged/read-back verified on both SD EXEs; SHA256 86713624AAA0737198F3ADB073A514BFE5666A4F8FCC752CABCB50F48DDAC49F. B105 and initial B106 rollback retained. Genuine CF/native APP start pass; saved root Theme decodes to 2 and fresh capture shows Amber selection after restart. User confirms revised RAW is much more readable on the Honeywell; wider theme/native acceptance remains #41.

README now integrates approved Field Amber as PNG plus editable self-contained SVG (user-supplied original art, vector labels and faint 19% mesh), local badges and native GitHub navigation. Windows Mobile 5/6 · CE label, working A87/current B106-M5 B100 distinction, screenshot provenance, retained hidden version evidence and AI credit are explicit. Root LICENSE absent, so badge correctly says pending; no license invented. Banner/text/image/link checks and 1120/736/360/320px local Markdown previews pass. Remaining review #42; first SET repaint #40 unchanged. M5 B100/COM4/maps/data preserved; no package/tag/release/hosting. See [B106 notes](../../docs/development/B106_FIELD_AMBER.md).

## Current task: B105 invisible SET navigation stops

B104 native feedback exposed CLOCK / UTC and MY ADVERT registered as headers but omitted from the older layout caption whitelist. SET layout and scroll-to-header now use registry membership; navigation/selection require the logical layout-cache entry. Both headers render as standalone sections and MY ADVERT is MC-only. This preserves B104 selection/expansion separation. Genuine CF build and native startup pass; both SD EXEs hash-verified with B104 rollback. User confirms Honeywell/MC navigation is good; full matrix remains #39. The separate 1–2s first CONT-to-SET redraw is #40, waiting on recording/measurement; no cause or fix claimed. M5 B100/COM4/data unchanged; see [B105 notes](../../docs/development/B105_SET_HEADERS.md).

## Current task: B104 SET hardware navigation

SET selection is independent of expansion. Up/Left and Down/Right select available headers; Enter opens, stylus toggles. Arrow selection updates only highlight/needed scroll, never the full layout. Logical header y positions are cached during layout; focused settings retain native keys. Genuine CF build and native APP start pass; both Storage Card2 EXEs hash-verified with B103 rollback. Interactive acceptance remains #39. M5 B100/COM4/data unchanged; B103 small-batch loading/DEV behavior retained. See [B104 notes](../../docs/development/B104_SET_KEYBOARD.md). Banner/theme work remains proposal only.

## Current task: B103 RAW navigation and CONTACT startup

RAW now has a bounded six/ten-row viewport and independent left vertical/bottom horizontal scroll. All CAN-style rails paint with the complete DEV image (9 px small LCD/18 large); native bars are hidden models. Tap RAW to route vertical HW arrows to the log, tap outside for DEV; Left/Right scroll long lines. `DevScrollMath` edge/drag tests pass. User explicitly required preserving startup small batches: 24-row slices remain; per-record repaint is suppressed and intermediate view/count updates coalesced at 150 ms. CONTACT has its own reusable completed-image buffer.

Genuine CF Release passes. Both Storage Card2 EXEs updated with read-back SHA256 and B102 rollback. Native MC log confirms 519 loaded/skipped 0; QVGA capture shows correct rails/cards and user confirms startup flicker/DEV acceptable. Wider keyboard/touch/MT/theme/VGA acceptance remains in #37/#38/#35. M5 B100, COM4 and data untouched. See [B103 notes](../../docs/development/B103_RAW_NAVIGATION.md). Earlier sections below are historical.

## Current task: B102 RAW table and scrollbar flicker

User confirmed B101 looks good, requested unwrapped RAW with its own horizontal bar, alternating backgrounds and reduced main-scrollbar flicker. B102 measures each retained record, clips it through a small reusable line bitmap and paints theme-aware stripes. Embedded newlines flatten only in the table; SD logs/redaction unchanged. Events still wrap. Native scrollbar bounds/ranges/page/step/z-order now change only when needed; actual growth/resize still updates ranges. CF build and native startup pass; both SD EXEs staged with read-back hashes and B101 rollback. M5 B100 and COM4 untouched. Full native checks remain in #36/#35; see [B102 notes](../../docs/development/B102_RAW_TABLE.md). Earlier records below are historical.

## Current task: B101 DEV jumping and presentation

The user reported B100 DEV jumping. Two intermediate B101 native-control attempts (viewport offsets and WM_SETREDRAW) failed actual CE testing with overlap/clipping. B100 was restored before replacing DEV with one buffered viewport and independent scrollbar. Existing labels remain hidden data sources; changing content no longer relocates native children. Native QVGA cards/scroll display correctly and user confirms improved layout. Final refinements suppress background erasure, center header-band captions vertically with left inset, enlarge DEV header/alignment with Demo and anchor visible text. Painted buttons invoke original Demo/version/dismiss-notice handlers; notice dismissal does not stop recovery. CF Release passes; both Storage Card2 EXEs updated with read-back SHA256 and B100 rollback copies. M5 remains B100 and COM4 untouched. Live MC/MT/theme/VGA/residual flicker acceptance remains in #35; see [B101 notes](../../docs/development/B101_DEV_CARDS.md). Earlier deployment statements below describe historical B100.

## Current task: B100 paired health and fixed DEV

README now credits the human only as **Tomket/Iron-Panda666**, per user preference, and Codex as the AI development assistant. It documents AI-assisted/vibe coding with human code understanding, decisions and hardware tests. Do not fabricate a Codex GitHub identity or rewrite commit authorship to populate the automatic Contributors graph.

Both Storage Card2 EXEs and COM3 M5 are B100. Genuine CF/M5 builds, C# codec checks and C++ state assertions pass. Native startup reaches APP start after persisted settings restore; actual Honeywell 240x320 fixed DEV header fits Demo right and centered original version without horizontal overflow. B100 fixes string-dropdown restore/save InvalidCastException exposed during native validation. COM4 untouched. B98 archive slots deleted on explicit request; B95/B99 EXEs and full B88/B96 flash backups remain private. See [B100 contract/evidence](../../docs/development/B100_BRIDGE_DEV.md).

PMB v2 is capability-gated local framing (MT unknown protobuf field 2047), token/epoch scoped, with 20s app lease, 12s PDA expiry and 15s discovery freshness. Do not forward health frames to RF or inflate data counters. Throttle replies to avoid ACK loops. Fixed DEV contains sync/joke/status, Events, RAW, then telemetry/details; retained rows wrap fully. Own advert summary is session-only. Full native log and MC/MT/Wi-Fi/BT acceptance remain open in #28/#34/#33; board tooling unavailable. Slate, SET overhaul and new CONT controls remain proposals. Earlier sections below are historical.

2026-10-12 update: user authorized SD staging through the connected Honeywell Dolphin 6110. B98 is now on both existing executable paths on Storage Card2, built with the device-owned decoding assembly through `HoneywellSdkPath`. Old B95 EXEs and installation files are archived on SD and original binaries/configuration backed up on PC. Maps and all runtime data are retained. Read-back hashes match; physical acceptance and M5 B96 flashing remain separate.

## Current task: B99 startup regression and M5 deployment

B98 failed on missing Int64.Parse. B99 explicitly links CF mscorlib with NoStdLib and removes unsupported APIs exposed by this gate. Both Storage Card2 EXEs are updated with scan support and hash verification; native log reaches APP start after preferences. M5 COM3 is updated from user-confirmed working B88 to B96 after a complete 8 MB backup and matching partition-table check. COM4 is untouched. Save/restart and full MC/MT/reconnect acceptance remain pending. See [B99 evidence](../../docs/development/B99_CF_STARTUP.md) and #33.

## Current task: B98 local preferences, language preview and units

Source comments explain stable stored language IDs (Czech uses `cs`), partial catalog fallback, lifecycle/save debounce, modal-dialog ordering, checksum integrity limits and display-only unit conversion. The performance discussion remains analysis only; no performance profiles or asynchronous log writes were implemented.

General preferences now save choices immediately, text after 500 ms and pending edits on deactivation/close. `app-settings.ini` beside the EXE uses checksummed generation snapshots with `.bak`/`.new` recovery. A forced kill can lose a text edit within the debounce; total storage/power failure is not guaranteed. Existing background transport behavior is preserved. No credential or remote-radio configuration is added to this store.

OS UI language is detected through coredll with managed fallback; EN is complete, DE/PL/SK/CZ are partial previews. Distance/map scale supports metric default, imperial and nautical; altitude input/protocol geometry/CSV units stay metric. Six translated English jokes rotate on manual Imperial selection only. DEV API caption switches MC/MT. The English DEV preview now has Demo to the right of the header, but the redesigned live DEV/synchronization/advert history is still unimplemented. See [B98 notes](../../docs/development/B98_APP_PREFERENCES.md), #31 and #32. Core/build checks do not replace physical CE acceptance.

## Current task: B97 shared UI and DEV/SET proposal

Shared MC/MT map groups merge across cell boundaries with the same layout for paint/hit testing. Common painted/native buttons are centered and Light is the default. Release build and clustering tests passed; native CE rendering/device acceptance remains pending. The interactive DEV/SET preview and Slate palette are proposals only; no automatic DEV opening or live progress has been implemented. See [B97 review](../../docs/development/B97_UI_REVIEW.md), [issue #27](https://github.com/Iron-panda666/MeshPDA-CE/issues/27) and [issue #28](https://github.com/Iron-panda666/MeshPDA-CE/issues/28).

## Current task: B96 MeshCore node recovery

M5 owns retries to the pinned BLE node; PDA consumes the local PMB heartbeat and owns only its transport recovery. A returned node requires a new AppStart handshake. Tests cover state transitions, epoch changes, deadline rollover and actual fragmented stream parsing. [Issue #26](https://github.com/Iron-panda666/MeshPDA-CE/issues/26) remains open for physical acceptance. See [B96 notes](../../docs/development/B96_NODE_RECONNECT.md). Prior task sections below are historical.

## Current task: B94 MeshCore contact QR and Honeywell scan

B94 adds public MeshCore contact QR display/import, manual contact-key import, legacy packet import, and verified public contact transfer to a connected node. If the node contact table is full, a stale repeater is offered only after a complete node contact sync and conservative history/favorite/age checks. The user confirms removal; the PDA's local contact remains.

The Honeywell DecodeAssembly SDK is detected from a local installation at build time and is not committed. The hardware scan key is active only in the contact import dialog after the user arms scanning. The decoder assembly is staged beside the executable on H:. Runtime availability and physical QR scanning still need device validation.

The B94 Release executable is staged on H:. `H:\maps` contains about 5 GB of tiles and remains because the local file-operation guard rejected recursive deletion. The Honeywell downloader archive, logs, app data, backups, settings, and nested map documentation are intact. M5 firmware was not changed. See [B94 implementation notes](../../docs/development/B94_MESHCORE_CONTACT_QR.md) and the [contact QR guide](../../docs/user-guides/MESHCORE_CONTACT_QR.md).

## Current task: B93 Meshtastic channel management

B93 adds a Meshtastic channel editor to CAN:

- Add a channel in an available SECONDARY slot, edit slot settings and delete a secondary slot.
- Generate or enter no-encryption/default/simple/AES-128/AES-256 PSKs using the Meshtastic channel model.
- Reuse the cryptographically secure random-byte helper used by MeshCore private-channel key generation.
- Authenticate writes with the node's session passkey, then request the slot again and verify the returned role, name and PSK.
- Preserve unrelated channel settings on edit, generate a new channel identity for an edited configuration and protect PRIMARY from deletion.
- Keep secrets transient: do not write PSK/passkey values to PDA protocol stores or logs.

The B93 PDA Release build must be rerun after the final source changes. Physical PDA/node validation remains pending. B93 is a source candidate only: no package, CAB, firmware download, tag, GitHub Release, SD-card write or M5 flash is included in the current work.

Implementation notes: [B93 channel management](../../docs/development/B93_MESHTASTIC_CHANNELS.md). User steps and protocol differences: [Channels and conversations](../../docs/user-guides/CHANNELS_AND_CHAT.md).

## Retained A87 working milestone

A87 is the user's retained working reference, with PDA metadata `03-A87` / `0.3.87.0` and a matching unified M5 identifier `A87`. Its documented MeshCore scope includes hashtag/private channels, Room conversations, contact actions, self-advert options and centered map cluster counts. See [A87 evidence](../../docs/development/A87_WORKING.md).

The unified M5 firmware has four selectable routes:

- Normal use: WiFi>Bridge>BLE or BT>Bridge>BLE.
- Expert TCP routes: WiFi>Bridge>TCP or BT>Bridge>TCP.
- Button A cycles modes; holding B locks physical switching. The single Bluedroid host serves Classic SPP and BLE/GATT.

## B90-B92 Meshtastic source work

- [B90](../../docs/development/B90_MESHTASTIC_UI_EVENTS.md): callback and worker/session event handling.
- [B91](../../docs/development/B91_MESHTASTIC_UI_AND_RX.md): stable node details, RX packet/port diagnostics, receipt-time chat handling and centered cluster labels.
- [B92](../../docs/development/B92_BLE_FLOW_AND_MAP_DETAILS.md): BLE Conn/Disconnect flow and Meshtastic map details.

These changes are source candidates and still require physical regression checks across both protocols.

## Current repository rules

- Developer documentation and code comments are English. `NAVRH-CZ.md` is the only Czech documentation exception.
- Keep each TODO entry linked to its accepted Issue and include brief What/How/Done when guidance.
- A Git source push is distinct from a product release. Do not publish a B-series package/tag/Release or deploy it to hardware unless explicitly requested.
- Preserve the A87 working record and protected A74/A76/A77 firmware references. Do not include personal logs, contacts, credentials, channel keys or map tiles in Git.

## Historical implementation records

Earlier B86 and A82 deployment/build notes were kept in Git history and per-version documents. They describe historical state and do not establish the currently connected PDA, M5 or node version. For current hardware status, collect fresh device/log evidence before claiming a version is installed.
