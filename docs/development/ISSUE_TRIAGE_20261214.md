# Legacy issue triage before publication

Reviewed on **2026-12-14** against the open GitHub issues and the A119 source at `3747abd9835e24488bbf52d91c648f39a36b2877`. The publication-preparation branch may add the separately recorded connection-flow and regression-runner fixes. This is a source and evidence review, not a new PDA, M5 or RF test.

## Maintenance direction

MeshPDA-CE remains the functional C#/.NET Compact Framework application. Development resources are moving to a separate native C++ successor, **MeshPDA-CE-Native**. That successor remains private until it has a functional version. Publishing this legacy project does not publish or promise a working Native build.

For this legacy publication, prioritize reproducible defects, usable documentation, provenance and an honest acceptance scope. New hardware targets and optional new interfaces are backlog work; they do not have to be implemented to describe the existing application accurately.

## Current issue snapshot

The repository has **27 open issues**, excluding pull requests. Of those, 20 already have implementations and recorded build/synthetic evidence but still require their named device checks. Issue closure is not interchangeable with a successful compilation.

| Group | Issues | Action before calling them complete |
|---|---|---|
| Reproducible desktop defect | [#80](https://github.com/Iron-panda666/MeshPDA-CE/issues/80) | Added MeshtasticDelivery.cs to the shared test sources. The full tools/check_b117.ps1 -Regression run passed, including the SDK-free CF build. This issue can be closed after that evidence is committed. It does not need an RF test. |
| Incomplete connection UI | [#69](https://github.com/Iron-panda666/MeshPDA-CE/issues/69) | Remove duplicate connection actions for BLE routes and stop sending initial successful Meshtastic connections straight to DEV. Preserve offline access, saved profiles, Disconnect and Expert TCP routes. [Source changes](CONNECTION_FLOW_PUBLICATION.md) passed 19 static checks; native input/layout/failure acceptance remains separate. |
| Unresolved radio exchange | [#52](https://github.com/Iron-panda666/MeshPDA-CE/issues/52) | Obtain a deliberate new two-node DM exchange with peer reception and correlated receipts. Source changes and a local send acknowledgement do not establish that the original failure is fixed. Keep open. |
| Existing network trust limits | [#81](https://github.com/Iron-panda666/MeshPDA-CE/issues/81) | Control authentication, interface exposure, provisioning and target restrictions remain unimplemented. Keep the issue open and the existing isolated-network limitation visible. A separate SSID or Expert checkbox is not authentication. |
| Optional/new platform work | [#76](https://github.com/Iron-panda666/MeshPDA-CE/issues/76), [#78](https://github.com/Iron-panda666/MeshPDA-CE/issues/78), [#82](https://github.com/Iron-panda666/MeshPDA-CE/issues/82) | Map-credit assistance, the Vita/PSP web proposal and generic ESP-WROOM-32 validation are backlog. They are not existing-app acceptance failures. Do not copy their scope into the private Native repository or close them without a maintainer decision. |

### Implemented; waiting for device acceptance

| Issue | Source/evidence checked | Remaining acceptance |
|---|---|---|
| [#44](https://github.com/Iron-panda666/MeshPDA-CE/issues/44) Local Clear | `MainForm.LocalCleanup.cs` separates local stores from node deletion, protects favorites/own identity and commits a staged snapshot first. | Confirm Clear/restart with a safe test copy; verify MC and MT, failure and rediscovery. Never clear actual records automatically. |
| [#45](https://github.com/Iron-panda666/MeshPDA-CE/issues/45) MC telemetry | `MainForm.TelemetryRequests.cs` sends actual self/remote requests and checks reply/session identity. | Supported peer reply, refusal, timeout and reconnect. |
| [#46](https://github.com/Iron-panda666/MeshPDA-CE/issues/46) History scrolling | Shared chat navigation, anchoring and measured history extent are implemented; earlier positive Honeywell feedback is retained. | Channel/private/Room, active draft, live receive and VGA regression. |
| [#47](https://github.com/Iron-panda666/MeshPDA-CE/issues/47) Unicode picker | Unicode storage/wire data and bounded PNG rendering are implemented. | Bidirectional Android exchange on MC/MT and remaining caret/VGA cases. |
| [#48](https://github.com/Iron-panda666/MeshPDA-CE/issues/48) Own advert/history | `MainForm.AdvertChatActions.cs` and `MainForm.OwnDetail.cs` implement deliberate advert and identity-keyed history. | Both modes, refusal/timeout and restart history; remote RF reception remains a separate fact. |
| [#49](https://github.com/Iron-panda666/MeshPDA-CE/issues/49) PIN/timeout reporting | Bridge preparation stops on missing acknowledgements and uses `BridgeCommandReply` failure classification. | Both transports with unavailable/occupied node, incorrect PIN and reconnect. An empty scan cannot identify another connected client. |
| [#50](https://github.com/Iron-panda666/MeshPDA-CE/issues/50) Inline composer | Shared draft/caret/selection and Unicode-safe editing are implemented. | Stylus, SIP, hardware input, mid-draft insertion and deletion on actual screens. |
| [#51](https://github.com/Iron-panda666/MeshPDA-CE/issues/51) Map selection | Shared painted groups and hit testing implement unclustered marker selection at every zoom. | MC/MT tap/hold, drag cancellation, popup and Details at low/high zoom. |
| [#53](https://github.com/Iron-panda666/MeshPDA-CE/issues/53) Message dates | Shared renderer formats stored timestamps with a date. | Long names, delivery information and saved histories on QVGA/VGA. |
| [#54](https://github.com/Iron-panda666/MeshPDA-CE/issues/54) Adaptive picker | Adaptive cells, visible hardware selection, scrollbar and explicit close are implemented. | Last-row selection, thumb drag and keyboard-policy restoration. |
| [#55](https://github.com/Iron-panda666/MeshPDA-CE/issues/55) Delivery/mode | `MainForm.Routing.cs` records Direct/Flood from the node result and distinguishes local send acceptance from a peer receipt. | Combine with #52/#59: normal receipt, no receipt, late receipt and saved state. |
| [#56](https://github.com/Iron-panda666/MeshPDA-CE/issues/56) Repeater routes | Checked Auto/Flood/learned/manual paths, ordered repeater selection and full-contact readback are implemented. | Real repeater order, hash ambiguity/capacity and loss of session. Geographic selection is an overview, not the tiled map. |
| [#57](https://github.com/Iron-panda666/MeshPDA-CE/issues/57) Flood/radio regions | Scope preparation and radio/default-scope readback are implemented and API-gated. | Default, Unscoped and named scopes on actual node firmware; deliberate radio preset readback. |
| [#59](https://github.com/Iron-panda666/MeshPDA-CE/issues/59) Received duplicates | Bounded message identity and richer replay metadata merge are implemented. | Fresh original/repeated frames and reconnect/restart; do not rewrite old history as proof. |
| [#67](https://github.com/Iron-panda666/MeshPDA-CE/issues/67) SDK-free import | Portable text/clipboard/ScanWedge/image/camera flow, explicit preview confirmation and image preflight replace the Honeywell assembly. | Dolphin wedge focus/punctuation, each camera, hx4700 file import, low memory and CAB. |
| [#70](https://github.com/Iron-panda666/MeshPDA-CE/issues/70) MT chat destination | `MainForm.MeshtasticChatChannels.cs` selects a fresh enabled channel; private and read-only Events views are separate. | Two real channels plus a private peer; displayed destination, wire channel and actual reception must agree. |
| [#72](https://github.com/Iron-panda666/MeshPDA-CE/issues/72) M5 Wi-Fi setup | A119 includes capability-gated scan/status/list/cancel, manual UTF-8 SSID and masked password entry with association readback. | SPP/Wi-Fi scan/cancel/save, incorrect password, IP/recovery and AP+STA channel changes on an isolated network. BT_BLE deliberately rejects these Wi-Fi operations. |
| [#73](https://github.com/Iron-panda666/MeshPDA-CE/issues/73) BT Set target | `BridgeSetTargetClick` dispatches over the selected command transport; BT no longer requires PDA Wi-Fi for this command. | Test SPP with Wi-Fi disconnected, then Wi-Fi TCP route, using the network limitations of #81. |
| [#74](https://github.com/Iron-panda666/MeshPDA-CE/issues/74) Route names | The four PDA route names match the M5 while retaining numeric IDs and Expert visibility. | QVGA/VGA readability and saved-profile restore. |
| [#77](https://github.com/Iron-panda666/MeshPDA-CE/issues/77) Wi-Fi off in BT_BLE | A119 source and its recorded M5 test show shutdown/restoration, 13 same-boot route changes and saved-mode boot behavior. | Actual PDA/SPP/BLE data, return to Wi-Fi and battery measurement if making a battery-runtime claim. |

## What can be resolved now

1. Close #80 only after the actual checked-in command succeeds and its fix is available in the reviewed branch.
2. Record the completed code portion of #69 with the exact source revision and checks. Keep its device scope explicit; do not turn an unperformed PDA test into a closed acceptance claim.
3. Keep the 20 implemented device-acceptance issues open, preferably identified as waiting for device tests. A user-confirmed working project can still be published with these clearly stated limits; it does not prove every optional feature on every screen/node.
4. Leave #52 and #81 open as genuine unresolved behavior/trust boundaries. The root publication audit distinguishes source availability from binary redistribution/provenance responsibilities.
5. Keep #76/#78/#82 as optional backlog instead of spending the legacy release on unrelated new features.

## Minimal remaining acceptance sessions

- One controlled two-node message session for #52/#55/#59/#70, including a late/missing receipt and selected-channel checks.
- One connection/recovery session for #49/#69/#72/#73/#74/#77 across the two normal PDA routes; check Expert TCP separately on an isolated network.
- One offline safe-data session for local Clear/restart and saved history, followed by a QVGA/VGA/keyboard/map/picker pass.
- Separate deliberate advert/telemetry/route/radio checks; none is sent automatically by this review.
- Optional scanner/camera/CAB checks on each model claimed as supported.

## Additional small source risk noted

`MainForm.BridgeWifiSetup.cs` starts its worker with `Thread.IsBackground = true`, while other code records that this setter is absent on some deployed Compact Framework runtimes. On those runtimes, the Wi-Fi setup worker can fail before its command starts. This is a concrete compatibility inconsistency worth a small guarded/plain-thread fix; this read-only triage did not alter it or reproduce it on a PDA. It is not evidence that every Honeywell fails.

No issue was closed, no Native source was read or published, and no device operation was performed by this triage.
