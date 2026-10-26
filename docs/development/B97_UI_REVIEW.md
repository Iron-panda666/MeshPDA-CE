> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B97 shared map/UI fixes and DEV/SET proposal

Date: 2026-10-11. PDA internal candidate `03-B97` / `0.3.97.0`, paired with unchanged B96 bridge source. A87 remains the retained working milestone. No product release, SD staging or M5 flash.

## Implemented

Both MeshCore and Meshtastic use the same map drawing and contact hit-test paths. Clustering already existed, as the user's photographed counts demonstrate. Fixed screen-grid cells could create overlapping groups across neighbouring cell boundaries. B97 merges nearby group centroids with a font-aware minimum spacing; drawing and hit testing use the same deterministic grouping. Counts above 99 remain complete internally, while labels retain `99+`. The local node stays individually visible and zoom 14+ preserves individual markers. The local node's label may still overlap a nearby group; this change does not promise complete label collision avoidance.

Shared painted action buttons, contact toolbar cells and inline tabs now use horizontal and vertical `StringFormat` centering rather than fixed top offsets. The common native-button theme traversal explicitly requests WinCE `BS_CENTER | BS_VCENTER`, preserving other styles. It covers menu/map/settings/connect buttons reachable through the shared form tree for both protocols. Native CE positioning and font metrics still need device inspection; this build PC cannot validate the photographed PDA rendering. Native dropdown/list text and multiline descriptive text remain left-aligned for readability.

Light is now selected by default. Dark remains available. Screen preferences are not persisted by the current screen-setting handler, so the new default takes effect on each app start; no stored preference is overwritten. The Slate alternative is a design proposal only.

## DEV proposal (not runtime implementation)

Track [issue #28](https://github.com/Iron-panda666/MeshPDA-CE/issues/28). The adjacent HTML preview contains illustrative values, not device readings.

Selected layout after user review: **Collapsible sections**. Keep the existing overview bar. Directly below the DEV / Synchronization heading, center the existing version button, API label, Demo button and original credits on the available LCD width. Preserve `VersionClick`, its ten-tap threshold and the existing Easter Egg animation; do not replace them with a new joke button or new text. The API label must follow the active protocol.

Then show synchronization followed by collapsible **Node/connection**, **Events / RAW**, and finally **Telemetry**, in that order. Use one margin and full available width; no oversized blank local-info/telemetry labels. Wrap long IDs and log lines. Keep the log panel aligned with the other blocks and left-align monospace entries.

### Full logs and real M5 status

Current `AppendRawLog` writes the redacted full line to the session file, but truncates the on-screen line at 42 characters and retains 25 entries. The proposed replacement must retain full redacted entries in a bounded ring, wrap them to the LCD width and offer an expandable full-entry view. Events and RAW are two views of the same recorded timeline; changing tabs must not stop capture or change the persisted log format. Follow the newest entry only while the user is already at the bottom. File-write failure must be visible; no promise of full disk retention if that write fails. Limit memory independently from visual wrapping on low-memory CE devices.

Replace the route-only line with M5-style **PDA OK / WAIT / OFF**, **LINK READY / unavailable**, and **NODE BLE OK / WAIT NODE / OFF** rows. Match M5's status colours with green=OK/READY, amber=WAIT, red=OFF/error, and neutral=unknown/stale. Show the actual route and refresh age. LINK READY describes M5's local transport/control readiness; it does not prove the node is connected. Bridge-reported state and the PDA's independently verified handshake must remain distinguishable. Unsupported routes show unavailable fields, not fabricated M5 state.

Show TX/RX separately for **PDA ↔ M5** and **M5 ↔ node (BLE)**, with units and explicit direction, plus last RX age. These are transport bytes and must not be presented as radio packet counts. Node-reported RF TX/RX belong in Telemetry only when the protocol actually supplies them. Useful additional collapsed diagnostics are connection duration, queued commands, retries/timeouts, and last error. Counter scope/reset epoch must be visible when M5 reboots; unavailable or stale values display `—`.

### My advert in CONT

The existing action is currently **SET → MY ADVERT (MeshCore) → Advert: Zero Hop / Flood**. It has a preview/confirmation dialog and checks the live node/session before sending. Success currently means accepted by the node; remote reception is explicitly unconfirmed. There is no structured persisted last-advert timestamp/type in the current implementation, only the status/log result.

Propose the primary action in **CONT → My detail**, using a dedicated entry for the currently connected self identity even when the node is absent from its own contact list. Show last request time, node-acceptance time/result and **Zero Hop / Flood** type, keyed by node identity. Add a compact read-only summary in DEV. Do not confuse a contact's last received advert with our last requested outbound advert, or infer outbound radio transmission from a command ACK. Preserve the existing confirmation and no-replay behavior. SET may retain a shortcut to the same detail/action.

Zero Hop means nearby radios only without repeater forwarding; Flood permits repeater forwarding. These send actions are MeshCore-specific and must not be exposed as working Meshtastic actions. MT may use the same My detail navigation with its own supported information. Automatic or externally initiated adverts must remain unknown unless there is an actual observable event; do not infer them from the local button history.

After a successful **manual** connection, open DEV after the verified handshake and before initial data synchronization, for both MC and MT. Once synchronization completes, keep the screen visible until the user chooses CONT/MAP/MSG. Background reconnect must update status without stealing focus or opening DEV again. This avoids interrupting chat/map usage.

Synchronize from actual protocol events:

- MC: AppStart verified → device/channels → contacts → initial inbox. Use actual received/expected contacts only when the contacts-start reply supplies a reliable total; display `24/80, 30% contacts`, not 30% overall. Mark completion only after the relevant end replies. Unknown totals show phase/activity, including retries/errors.
- MT: configuration request → local info/channels/nodes → matching configuration-complete reply. The stream has no reliable advertised total for all nodes; show phase/activity until the matching completion marker. Do not invent an overall percentage from time or queue length. Optional telemetry arriving later is not an incomplete initial sync.
- OFF/WAIT, timeout, cancellation and resumed synchronization have distinct text. Do not convert a failed or partial sync to 100%. Connection ON and data synchronization complete are separate facts.

## SET proposal (not runtime implementation)

Use a short index of full-width rows, each opening one subpage. Keep DEV a subpage:

1. Connection — protocol, normal route, node selection; advanced routes under Expert.
2. Node and radio — name, role, radio settings, channels and position where supported by that protocol.
3. Time / UTC — source, last verification, offset, sync-to-node and optional SNTP PDA.
4. Display — Light default, Dark optional, proposed Slate, brightness, scale, orientation/fullscreen; internal PC layout modes under Expert.
5. Data and maps — map folder/cache, contacts/storage, backup/import/export, memory information.
6. DEV / Diagnostics — sync, route, telemetry details, events/RAW, demo controls.
7. About — version, attribution and the preserved clickable joke; Exit as a separated final action.

Keep NTP/SNTP in its own **Time / UTC** subpage under SET. Telemetry can display the clock status but should not own clock configuration. The isolated M5 network does not provide Internet: SNTP is optional and must never force Internet access or be required for a connection. Fresh GPS time retains priority, then PDA UTC, with M5 RTC as backup. Current CLOCK / UTC is already a separate settings section; the proposal changes navigation, not time priority.

## Verification

- `tools/check_map_clusters.cs` passes on the actual shared clustering class: neighbouring cells, negative viewport coordinates, separated groups, iterative merging, preserved counts above 99 and empty maps.
- B96 heartbeat/parser tests are retained and rerun with B97.
- PDA Release compilation passed with native resource version `0.3.97.0`; the optional Honeywell SDK is unavailable on this PC.
- Preview interaction checks passed at 736px and 320px: MC/MT switch, clickable joke, SET Time/UTC and no horizontal overflow. Rendered preview was visually inspected.
- Physical acceptance remains pending for MC and MT: zoom/pan, local node visibility, tap/long-press selection, native buttons on VGA/QVGA, Light/Dark readability and reconnect regression. Map [issue #27](https://github.com/Iron-panda666/MeshPDA-CE/issues/27) and control [issue #29](https://github.com/Iron-panda666/MeshPDA-CE/issues/29) stay open until device validation.
- DEV automatic opening, live synchronization progress, Slate and SET restructuring are proposals only. No simulated preview value is shipped as a runtime progress indicator.
