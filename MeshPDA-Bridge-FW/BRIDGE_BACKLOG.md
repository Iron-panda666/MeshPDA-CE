# Bridge development status

The accepted work index is [`../TODO.md`](../TODO.md), the release inventory is [`../ReleasePackages/README.md`](../ReleasePackages/README.md), and chronological changes belong in [`../CHANGELOG.md`](../CHANGELOG.md). This file records current implementation and remaining work only; obsolete B-series debugging notes remain in Git history.

## Current paired build

- Shared PDA and M5 PLUS2 test package identifier: `A78`; complete tracked ZIP in ReleasePackages. Source is anchored by `meshpdace-A78`.
- PDA metadata: `03-A78` / `0.3.78.0`.
- M5 display and status response: `A78` in both Wi-Fi/NimBLE and BT/Bluedroid builds.
- PDA, both firmware builds and CAB compile. SD preparation is copied and hash-verified; actual M5 deployment and validation are recorded in `../CODEX_HANDOFF.md`. A76 remains the retained pair with a user-confirmed Wi-Fi connection/data/UI check.
- The CAB compiles but has not been separately installed on the PDA.

## Implemented bridge paths

- `m5stickc_plus2`: Wi-Fi TCP bridge and BLE central using NimBLE-Arduino 1.4.x.
- `m5stickc_plus2_bt_bridge`: Bluetooth Classic SPP to the PDA and BLE central/GATT to a MeshCore node, both using Bluedroid.
- BT SPP is enabled in the BT environment. MeshCore scan/connect, companion handshake, contact/message synchronization, and bridge status are implemented.
- The M5 LCD reports PDA/link/node stages, selected mode, TX/RX counters, and `B SCAN` / `A MODE` footer hints.
- Wi-Fi data/command endpoints are `192.168.77.1:4403` and `192.168.77.1:4499`.
- BLE data uses a protected 32-frame queue and explicit rejection/reset counters. PDA forwarding preserves partial write offsets and reports completed frames/failures; the app drains inbox messages only after completing the preceding request.

## Remaining work

- Fix stale node clock usage ([#18](https://github.com/Iron-panda666/MeshPDA-CE/issues/18)) and real node-channel creation ([#19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19)); neither is fixed in A78.

- Field-check the paired A78 builds with fresh incoming Public/#praha messages; compare M5 drop/write counters and PDA parsed/displayed messages. Compilation or socket acceptance alone does not prove delivery.
- Test CAB installation on the target PDA separately from the portable EXE path.
- Continue physical checks for long-running reconnects and session recovery; retain sanitized PDA/M5 logs for regressions.
- Test Wi-Fi/NimBLE independently when that path changes. Do not extrapolate MeshCore BT results to Meshtastic or BT_TCP.
- Improve low-impact bridge status visibility and setup documentation through accepted GitHub Issues.

## Version and packaging rule

Use one shared `A##` release identifier for the paired PDA and M5. PDA assembly/file metadata encodes the ID as `0.3.##.0`; the M5 displays/reports `A##`. B-series builds were unstable internal debug experiments and are not release artifacts. Publish the PDA EXE, M5 image, CAB, instructions, scaffold folders and hashes together; retain named milestones plus only the latest three A-series packages.
