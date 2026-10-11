# B97 shared map/UI fixes and DEV/SET proposal

Date: 2026-10-11. PDA internal candidate `03-B97` / `0.3.97.0`, paired with unchanged B96 bridge source. A87 remains the retained working milestone. No product release, SD staging or M5 flash.

## Implemented

Both MeshCore and Meshtastic use the same map drawing and contact hit-test paths. Clustering already existed, as the user's photographed counts demonstrate. Fixed screen-grid cells could create overlapping groups across neighbouring cell boundaries. B97 merges nearby group centroids with a font-aware minimum spacing; drawing and hit testing use the same deterministic grouping. Counts above 99 remain complete internally, while labels retain `99+`. The local node stays individually visible and zoom 14+ preserves individual markers. The local node's label may still overlap a nearby group; this change does not promise complete label collision avoidance.

Shared painted action buttons, contact toolbar cells and inline tabs now use horizontal and vertical `StringFormat` centering rather than fixed top offsets. The common native-button theme traversal explicitly requests WinCE `BS_CENTER | BS_VCENTER`, preserving other styles. It covers menu/map/settings/connect buttons reachable through the shared form tree for both protocols. Native CE positioning and font metrics still need device inspection; this build PC cannot validate the photographed PDA rendering. Native dropdown/list text and multiline descriptive text remain left-aligned for readability.

Light is now selected by default. Dark remains available. Screen preferences are not persisted by the current screen-setting handler, so the new default takes effect on each app start; no stored preference is overwritten. The Slate alternative is a design proposal only.

## DEV proposal (not runtime implementation)

Track [issue #28](https://github.com/Iron-panda666/MeshPDA-CE/issues/28). The adjacent HTML preview contains illustrative values, not device readings.

Preferred layout: keep the existing overview bar, followed by a compact synchronization block, a node/route summary, and a communication log. Use one margin and full available width; no oversized blank local-info/telemetry labels. Wrap long IDs, keep the log panel aligned with the other blocks, and left-align monospace log entries. Log text should not be centered. Tabs switch Events / RAW, with optional telemetry details collapsed below. Preserve the existing clickable version joke and its event handler.

Alternative: synchronization stays visible at the top, while Node/connection, Telemetry and Log are collapsible sections. This saves vertical space but adds taps; the overview-and-log layout is preferable during connection debugging.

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
