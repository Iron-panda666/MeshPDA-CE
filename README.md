# MeshPDA-CE

Lightweight Windows Mobile 5/6 client for HP iPAQ hx4700-class PDAs and Honeywell Dolphin devices. Supports MeshCore and Meshtastic; current development focuses on MeshCore.

## Current paired build: A82

PDA: **03-A82 / 0.3.82.0**. M5StickC PLUS2: **A82**.

- [Download the complete A82 ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A82-ClockChatContact.zip): portable EXE, matching ARM CAB, one unified M5 firmware, instructions, source/build record, checksums and empty maps/log/data/backup/UART folders.
- The same verified ZIP is attached to the [A82 GitHub prerelease](https://github.com/Iron-panda666/MeshPDA-CE/releases/tag/meshpdace-A82).
- [Installation and validation](ReleasePackages/README.md), [bridge setup](docs/user-guides/BRIDGE_SETUP.md), [clock and messaging](docs/user-guides/CLOCK_AND_MESSAGES.md).
- Accept standard MeshCore nodes' negotiated MTU, synchronize node UTC from PDA, mirror PDA UTC in M5's backup RTC, scroll MSG with hardware keys and transfer one selected stored contact into the connected node.

The user reports the hardware is current after the B82 preparation. A82 promotes that work with paired A-series metadata and a fresh build; this Git publication does not flash devices or change SD. Incoming times from other people were correct: preserve their timestamps, and correct our own local/transmit timestamps. Precise clock/SNTP/RTC/GPS checks, contact-transfer/DM acceptance, prolonged sessions and CAB installation remain pending.

## One firmware, four modes

```text
WiFi>Bridge>BLE: PDA --Wi-Fi/TCP--> M5 --Bluedroid BLE/GATT--> node
BT>Bridge>BLE:   PDA --Classic SPP--> M5 --Bluedroid BLE/GATT--> node
WiFi>Bridge>TCP and BT>Bridge>TCP: M5 forwards to a configured TCP endpoint
```

Button A selects the mode. In published A82, B scans; internal B83 and later replace this with a three-second B lock/unlock and app-only scanning. Match PDA SET to M5. One Bluedroid host serves BLE and Classic SPP on the shared controller; `m5stickc_plus2_bt_bridge` is the only packaged image. Protected A74/A76/A77 rollback references remain intact.

CAN reads configured node channels. Add currently saves only a local shortcut ([#19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19)); configure real channels in Android, disconnect Android and reconnect PDA. Reliable reload is tracked in [#20](https://github.com/Iron-panda666/MeshPDA-CE/issues/20). Overheard retransmission feedback remains [#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21). Fresh Public/#test parsing was observed; a controlled visible ping/pong remains [#22](https://github.com/Iron-panda666/MeshPDA-CE/issues/22). Node acceptance does not establish RF delivery.

## Current development source: B86

B86 implements real CAN Add for hashtag/private-key channels with protected free-slot selection and verified readback, plus explicit Reload of node slots. MSG switches channels/contacts/Rooms with separate conversation state. Rooms adds standard server login, permissions, posts, keepalive and local Leave; missing selected server contacts are imported individually. No custom node firmware is required. PDA and unified M5 compile; device acceptance remains pending. Existing deployed B84 M5 supports these app features; B86 M5 changes version metadata only.

See the [channel/Room user guide](docs/user-guides/CHANNELS_AND_CHAT.md) and [B86 implementation/acceptance notes](docs/development/B86_CHANNELS_ROOMS.md). Source/docs are on GitHub; B-series binary candidates stay local/internal, and A82 downloads remain unchanged until an A-series release is prepared.

## Documentation and repository

- [Documentation index](docs/README.md), [CHANGELOG](CHANGELOG.md), [TODO](TODO.md).
- [Development setup](docs/development/SETUP.md), [workflow](docs/development/WORKFLOW.md), [handoff](CODEX_HANDOFF.md).
- `MeshPDA-CE/`: C#/.NET Compact Framework 3.5 PDA application.
- `MeshPDA-Bridge-FW/`: ESP32 bridge source.
- `ReleasePackages/`: downloads, milestones and protected rollback references.

Annotated tag `meshpdace-A82` identifies the build inputs; the ZIP includes BUILD_RECORD.json. B-series candidates remain internal history. The optional custom Heltec observer firmware is distributed separately in its private repository; standard MeshCore nodes need no custom firmware for M5/PDA compatibility. Personal logs, contacts, channel/identity backups and map tiles are excluded.
