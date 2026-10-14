# Bridge development status

The accepted work index is [`../TODO.md`](../TODO.md), the release inventory is [`../ReleasePackages/README.md`](../ReleasePackages/README.md), and chronological changes belong in [`../CHANGELOG.md`](../CHANGELOG.md). This file records current implementation and remaining work only; obsolete B-series debugging notes remain in Git history.

## Current paired build

- Current working main/device pair is **A116**. A87 remains an older rollback; an A116 source promotion does not create a new product ZIP/tag/Release.
- Current local candidate is **B117**: PDA `03-B117` / `0.3.117.0`, unified M5 label `B117`. PDA adds optional MC advert after sync and MT private receipts; M5 operational behaviour is unchanged from A116. See [B117 scope](../docs/development/B117_ADVERT_AND_DELIVERY.md).
- B117 source/build remains local under the user's instruction. No SD write, firmware deployment, node setting or RF command is part of its preparation. Separate compilation/deployment/feature evidence is retained in [`../CODEX_HANDOFF.md`](../CODEX_HANDOFF.md).

## Implemented bridge paths

- `m5stickc_plus2`: historical Wi-Fi-only NimBLE reference; not distributed in the current pair.
- `m5stickc_plus2_bt_bridge`: one Bluedroid image for all four WiFi/BT-to-TCP/BLE routes, without restart/reflash when changing modes.
- BT SPP is enabled in the BT environment. MeshCore and Meshtastic scan/connect, MTU negotiation, companion synchronization and bridge health are implemented. MC and MT payload limits/semantics remain distinct.
- The M5 LCD reports PDA/link/node stages, selected mode and TX/RX counters. B83 replaces `B SCAN` with `B LOCK`; a three-second B hold toggles physical A/joystick protection. Scans remain initiated by PDA.
- Wi-Fi data/command endpoints are `192.168.77.1:4403` and `192.168.77.1:4499`.
- BLE data uses a protected 512-frame PSRAM queue on PLUS2 (32-frame internal fallback) and explicit rejection/reset counters. PDA forwarding preserves partial write offsets and reports completed frames/failures; the app drains inbox messages only after completing the preceding request.

## Remaining work

- Follow the current open issue index instead of stale historical deployment TODOs. The maintainer closed #18/#19/#20/#23/#24; preserve that state without inferring unrecorded physical coverage. Current reconnect/PIN error reporting ([#49](https://github.com/Iron-panda666/MeshPDA-CE/issues/49)) and paired health ([#34](https://github.com/Iron-panda666/MeshPDA-CE/issues/34)) retain their explicit acceptance scopes.

- Complete current paired-build checks with fresh incoming messages; compare M5 drop/write counters and PDA parsed/displayed messages. Compilation or socket acceptance alone does not prove delivery.
- Test CAB installation on the target PDA separately from the portable EXE path.
- Continue physical checks for long-running reconnects and session recovery; retain sanitized PDA/M5 logs for regressions.
- Both current BLE routes use Bluedroid; historical NimBLE changes need separate validation. Do not extrapolate MeshCore BLE results to Meshtastic or TCP target modes.
- Improve low-impact bridge status visibility and setup documentation through accepted GitHub Issues.

## Version and packaging rule

Use a shared paired identifier; A-series marks a user-confirmed working reference, B-series a development candidate. PDA assembly/file metadata encodes the number as `0.3.##.0`; M5 displays/reports its A/B identifier. Source/build/device acceptance are separate. Only an explicit product-release request permits a downloadable EXE/CAB/M5 package, version tag or GitHub Release. B117 implementation/binaries stay local; documentation may be shared separately. Preserve protected A74/A76/A77 and A87 rollback references and never package internal device records.
