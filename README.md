# MeshPDA-CE

Lightweight Windows Mobile 5/6 client for HP iPAQ hx4700-class PDAs and Honeywell Dolphin devices. Supports MeshCore and Meshtastic; current development focuses on MeshCore.

## Current paired build: A79

**A79 is the unified bridge connection milestone.** PDA: `03-A79` / `0.3.79.0`. M5StickC PLUS2: `A79`.

- [Download the complete A79 ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A79-UnifiedBridgeMilestone.zip): portable EXE, matching ARM CAB, **one unified M5 firmware**, instructions, source/build record, checksums and empty maps/log/data/backup/UART folders.
- [Installation and validation notes](ReleasePackages/README.md); [bridge setup](docs/user-guides/BRIDGE_SETUP.md).
- The user confirmed contacts, channels and responsive menus through both BLE routes in the internal B79 candidate. WiFi-to-BT selection with A worked without reboot. A79 promotes that candidate with public version metadata; publication rebuilds binaries and does not update SD/M5.

Fresh Public/#test replies remain unresolved ([#22](https://github.com/Iron-panda666/MeshPDA-CE/issues/22)). Connection and node command acceptance do not establish delivery to another radio. Long-duration operation, reverse switching, TCP-target routes, exit/reconnect, Meshtastic regression and CAB installation still require hardware checks.

## One firmware, four modes

```text
WiFi>Bridge>BLE: PDA --Wi-Fi/TCP--> M5 --Bluedroid BLE/GATT--> node
BT>Bridge>BLE:   PDA --Classic SPP--> M5 --Bluedroid BLE/GATT--> node
WiFi>Bridge>TCP and BT>Bridge>TCP: M5 forwards to a configured TCP endpoint
```

M5 button **A selects the mode**, B scans; select the same mode in PDA SET. One Bluedroid host serves BLE and Classic SPP on the shared ESP32 controller. A79 uses `m5stickc_plus2_bt_bridge` for all four choices. Historical Wi-Fi-only A76/A77 images used NimBLE; those protected references are retained. The current package has no alternative firmware to swap or reflash when selecting a mode.

CAN already reads configured node channels. Add currently saves only a local shortcut ([#19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19)); configure real channels in Android, disconnect Android and reconnect PDA. Reliable reload/handoff is tracked in [#20](https://github.com/Iron-panda666/MeshPDA-CE/issues/20). Overheard retransmission feedback is planned in [#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21); stale node time remains [#18](https://github.com/Iron-panda666/MeshPDA-CE/issues/18).

## Documentation and repository

- [Documentation index](docs/README.md), [CHANGELOG](CHANGELOG.md), [TODO](TODO.md).
- [Development setup](docs/development/SETUP.md), [workflow](docs/development/WORKFLOW.md), [handoff](CODEX_HANDOFF.md).
- `MeshPDA-CE/`: C#/.NET Compact Framework 3.5 PDA application.
- `MeshPDA-Bridge-FW/`: ESP32 bridge source.
- `ReleasePackages/`: complete downloads, milestones and protected rollback references.

Annotated tag `meshpdace-A79` identifies the exact committed build inputs; the ZIP includes `BUILD_RECORD.json`. B-series candidates are internal debug history, not downloadable releases. Private logs, contacts, credentials, identity backups and map tiles are excluded.
