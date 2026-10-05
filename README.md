# MeshPDA-CE

## B88 development candidate

B88 adds Meshtastic transport/storage isolation and refreshes contact details on
known MeshCore adverts. It remains a **B-series candidate**, with physical
acceptance pending. A87 and protected earlier firmware packages remain available.
See [B88 implementation and validation](docs/development/B88_MESHTASTIC_PROTOCOL_STORAGE.md).

Lightweight Windows Mobile 5/6 client for HP iPAQ hx4700-class PDAs and Honeywell Dolphin devices. Supports MeshCore and Meshtastic; current development focuses on MeshCore.

## Current paired build: A87 — working milestone

Local source is now a **B88 development candidate** for Meshtastic transport
and protocol storage. It has not been uploaded or deployed; A87 remains the
working release. [B88 implementation and pending device checks](docs/development/B88_MESHTASTIC_PROTOCOL_STORAGE.md).

PDA: **03-A87 / 0.3.87.0**. M5StickC PLUS2: **A87**. Promoted to the working A-series at the user's request; no B87 binary is distributed.

- [Download the complete A87 ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A87-Working.zip): portable EXE, matching ARM CAB, one unified M5 firmware, user guides, source/build record, checksums and empty maps/log/data/backup/UART folders.
- [A87 GitHub Release](https://github.com/Iron-panda666/MeshPDA-CE/releases/tag/meshpdace-A87). This repository remains private; downloads require member access.
- [Installation and validation](ReleasePackages/README.md), [bridge setup](docs/user-guides/BRIDGE_SETUP.md), [clock and messaging](docs/user-guides/CLOCK_AND_MESSAGES.md).
- Contacts, channel/DM messages, offline maps, standard-node MTU, PDA/node UTC synchronization, M5 backup RTC and selected-contact transfer.
- Actual hashtag/private node channel Add/Reload; separate channel/contact/Room conversations; per-node BLE PIN and native keyboard.
- SET self-advert Zero Hop/Flood, hold a sender for contact/message actions, and centered map cluster counts. [User guide](docs/user-guides/ADVERT_AND_CONTACT_ACTIONS.md).

The working designation follows the user's successful connection/message reports and promotion request. New A87 UI/advert features compile and are packaged; their physical acceptance is recorded separately in [A87 notes](docs/development/A87_WORKING.md). This publication does not flash devices or change SD. Last deployment is B86; existing B84/B86 unified M5 firmware supports these PDA features. The paired A87 M5 image changes its version identifier only.

## One firmware, four modes

```text
WiFi>Bridge>BLE: PDA --Wi-Fi/TCP--> M5 --Bluedroid BLE/GATT--> node
BT>Bridge>BLE:   PDA --Classic SPP--> M5 --Bluedroid BLE/GATT--> node
WiFi>Bridge>TCP and BT>Bridge>TCP: M5 forwards to a configured TCP endpoint
```

Button A selects the mode. Hold B for three seconds to lock/unlock physical mode selection; scan from the PDA app. Match PDA SET to M5. One Bluedroid host serves BLE and Classic SPP on the shared controller; `m5stickc_plus2_bt_bridge` is the only packaged image. Protected A74/A76/A77 rollback references remain intact.

First configure your ordinary MeshCore companion in Android: radio settings, name, channels and BLE PIN. Disconnect Android before the PDA connects. CAN reads the node's channels; Add writes a free slot with readback and Reload refreshes them. [Channel/Room guide](docs/user-guides/CHANNELS_AND_CHAT.md). Overheard retransmission feedback remains [#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21); receiving other people's fresh messages and node acceptance are distinct from RF delivery confirmation.

## Development and validation

Source and build identifiers are unified at A87. B83-B86 remain concise development history with detailed evidence in the development notes; candidate binaries stay internal. No custom node firmware is required. Room permissions, clock/RTC/GPS, prolonged operation, TCP targets, more PDA models and CAB installation retain their own acceptance checks.

The project may be published later. The repository remains private for now.

## Documentation and repository

- [Documentation index](docs/README.md), [CHANGELOG](CHANGELOG.md), [TODO](TODO.md).
- [Development setup](docs/development/SETUP.md), [workflow](docs/development/WORKFLOW.md), [handoff](CODEX_HANDOFF.md).
- `MeshPDA-CE/`: C#/.NET Compact Framework 3.5 PDA application.
- `MeshPDA-Bridge-FW/`: ESP32 bridge source.
- `ReleasePackages/`: downloads, milestones and protected rollback references.

Annotated tag `meshpdace-A87` identifies the build inputs; the ZIP includes BUILD_RECORD.json. A87 is retained as a milestone alongside protected baselines and the latest three builds. The optional custom Heltec observer firmware is distributed separately in its private repository; standard MeshCore nodes need no custom firmware for M5/PDA compatibility. Personal logs, contacts, channel/identity backups and map tiles are excluded.
