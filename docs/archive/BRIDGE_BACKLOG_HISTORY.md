# Bridge development status

Publication maintenance 2026-10-25: the current downloadable package now contains the exact accepted A116 pair with license/source materials; older ordinary ZIPs are historical. See [maintenance evidence](../development/PRIVACY_RELEASE_20261025.md). Historical build/deployment statements below describe their original dates.

The accepted work index is [`../TODO.md`](../../TODO.md), the release inventory is [`../ReleasePackages/README.md`](../../ReleasePackages/README.md), and chronological changes belong in [`../CHANGELOG.md`](../../CHANGELOG.md). This file records current implementation and remaining work only; obsolete B-series debugging notes remain in Git history.

## Current paired build

- Latest published pair is `A82`, anchored by `meshpdace-A82`; its complete ZIP remains in ReleasePackages.
- Current source candidate is `B86`: PDA `03-B86` / `0.3.86.0` and unified PLUS2 M5 `B86`. PDA implements channel configuration/Rooms; M5 functional behavior remains B84-compatible and only its metadata advances. See [B86 notes](../development/B86_CHANNELS_ROOMS.md).
- Compilation and physical deployment/validation are separate records in [`../CODEX_HANDOFF.md`](../../CODEX_HANDOFF.md). B86 was subsequently copied to H: and flashed app-only to M5 COM3 on 2026-10-05 at the user's request; matching hashes and live `fw=B86` were confirmed. Actual PDA/UI/RF and Room acceptance remain pending.

## Implemented bridge paths

- `m5stickc_plus2`: historical Wi-Fi-only NimBLE reference; not distributed in the current pair.
- `m5stickc_plus2_bt_bridge`: one Bluedroid image for all four WiFi/BT-to-TCP/BLE routes, without restart/reflash when changing modes.
- BT SPP is enabled in the BT environment. MeshCore scan/connect, companion handshake, contact/message synchronization, and bridge status are implemented.
- The M5 LCD reports PDA/link/node stages, selected mode and TX/RX counters. B83 replaces `B SCAN` with `B LOCK`; a three-second B hold toggles physical A/joystick protection. Scans remain initiated by PDA.
- Wi-Fi data/command endpoints are `192.168.77.1:4403` and `192.168.77.1:4499`.
- BLE data uses a protected 512-frame PSRAM queue on PLUS2 (32-frame internal fallback) and explicit rejection/reset counters. PDA forwarding preserves partial write offsets and reports completed frames/failures; the app drains inbox messages only after completing the preceding request.

## Remaining work

- Validate B83 lock/communication behavior ([#23](https://github.com/Iron-panda666/MeshPDA-CE/issues/23)). A82 implements PDA UTC synchronization ([#18](https://github.com/Iron-panda666/MeshPDA-CE/issues/18)); physical acceptance remains pending. B86 implements node-channel creation/reload and Rooms; validate [#19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19)/[#20](https://github.com/Iron-panda666/MeshPDA-CE/issues/20)/[#24](https://github.com/Iron-panda666/MeshPDA-CE/issues/24).

- Complete current paired-build checks with fresh incoming messages; compare M5 drop/write counters and PDA parsed/displayed messages. Compilation or socket acceptance alone does not prove delivery.
- Test CAB installation on the target PDA separately from the portable EXE path.
- Continue physical checks for long-running reconnects and session recovery; retain sanitized PDA/M5 logs for regressions.
- Both current BLE routes use Bluedroid; historical NimBLE changes need separate validation. Do not extrapolate MeshCore BLE results to Meshtastic or TCP target modes.
- Improve low-impact bridge status visibility and setup documentation through accepted GitHub Issues.

## Version and packaging rule

Use one shared `A##` release identifier for the paired PDA and M5. PDA assembly/file metadata encodes the ID as `0.3.##.0`; the M5 displays/reports `A##`. B-series builds were unstable internal debug experiments and are not release artifacts. Publish the PDA EXE, M5 image, CAB, instructions, scaffold folders and hashes together; retain named milestones plus only the latest three A-series packages.
