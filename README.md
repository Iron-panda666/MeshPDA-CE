# MeshPDA-CE

## Current development candidate: B93

B93 adds Meshtastic channel add/edit/delete, secure PSK generation and node readback verification. It also carries the B90-B92 Meshtastic diagnostics, BLE flow and map detail work. This is a **source-only development candidate**; physical channel-management acceptance is pending. B93 has not been packaged as a product version or deployed to the SD card/M5.

MeshPDA-CE is a lightweight Windows Mobile 5/6 client for HP iPAQ hx4700-class PDAs and Honeywell Dolphin devices. It supports MeshCore and Meshtastic, each with separate protocol state and channel models.

### Why bring an old PDA back?

The PDA still boots, has real buttons and a stylus, and deserves a more interesting job than being a drawer ornament. MeshPDA-CE gives it a second life as a mesh-radio console. It is built with Visual Studio 2008, C#, the Windows Mobile SDK and .NET Compact Framework 3.5 so it runs natively on the hardware. Yes, Windows Mobile is still getting new software in 2026.

## Retained working milestone: A87

The retained working milestone is **A87**. The current B93 source candidate is newer, but its Meshtastic channel editor has not yet passed physical PDA/node acceptance. A87 remains the user's confirmed working reference. See the [A87 evidence](docs/development/A87_WORKING.md) and the current [B93 notes](docs/development/B93_MESHTASTIC_CHANNELS.md).

PDA: **03-A87 / 0.3.87.0**. M5StickC PLUS2: **A87**. Promoted to the working A-series at the user's request; no B87 binary is distributed.

- [Download the complete A87 ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A87-Working.zip): portable EXE, matching ARM CAB, one unified M5 firmware, user guides, source/build record, checksums and empty maps/log/data/backup/UART folders.
- [A87 GitHub Release](https://github.com/Iron-panda666/MeshPDA-CE/releases/tag/meshpdace-A87). This repository remains private; downloads require member access.
- [Installation and validation](ReleasePackages/README.md), [bridge setup](docs/user-guides/BRIDGE_SETUP.md), [clock and messaging](docs/user-guides/CLOCK_AND_MESSAGES.md).
- Contacts, channel/DM messages, offline maps, standard-node MTU, PDA/node UTC synchronization, M5 backup RTC and selected-contact transfer.
- Actual hashtag/private node channel Add/Reload; separate channel/contact/Room conversations; per-node BLE PIN and native keyboard.
- SET self-advert Zero Hop/Flood, hold a sender for contact/message actions, and centered map cluster counts. [User guide](docs/user-guides/ADVERT_AND_CONTACT_ACTIONS.md).

The working designation follows the user's successful connection/message reports and promotion request. A87 physical acceptance is recorded separately in [A87 notes](docs/development/A87_WORKING.md). The B93 source upload does not change the SD card or either device. No B93 release, binary package, firmware image or Git tag is created by this work.

## One firmware, four modes

```text
WiFi>Bridge>BLE: PDA --Wi-Fi/TCP--> M5 --Bluedroid BLE/GATT--> node
BT>Bridge>BLE:   PDA --Classic SPP--> M5 --Bluedroid BLE/GATT--> node
WiFi>Bridge>TCP and BT>Bridge>TCP: M5 forwards to a configured TCP endpoint
```

The two normal PDA routes are **WiFi>Bridge>BLE** and **BT>Bridge>BLE**. The TCP target routes, **WiFi>Bridge>TCP** and **BT>Bridge>TCP**, are available in the PDA's Expert mode. Button A selects among the four M5 modes; hold B for three seconds to lock/unlock physical mode selection. Scan from the PDA app and match its connection mode to the M5 display. One Bluedroid host serves BLE and Classic SPP on the shared controller; `m5stickc_plus2_bt_bridge` is the single firmware image. Protected A74/A76/A77 rollback references remain intact.

First configure a standard node in its Android app: radio settings, name, channels/rooms and BLE PIN. Disconnect Android before the PDA connects. CAN is the Channels page. MeshCore supports hashtag and private channels; Meshtastic uses numbered radio slots. The B93 Meshtastic editor can add, edit and remove secondary slots and verify a node readback; generated PSKs must be shared with the other participating nodes. See the [Channels and conversations guide](docs/user-guides/CHANNELS_AND_CHAT.md). Overheard retransmission feedback remains [#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21); a node's send acceptance does not prove RF delivery or an answer from another user.

## Development and validation

The unified M5 firmware retains the A87 working identifier. B93 is an internal PDA candidate and is not a product release. No custom node firmware is required. Room permissions, clock/RTC/GPS, prolonged operation, TCP targets, more PDA models, Meshtastic channel writes and CAB installation retain separate acceptance checks.

The project may be published later. The repository remains private for now.

## Documentation and repository

- [Documentation index](docs/README.md), [CHANGELOG](CHANGELOG.md), [TODO with task notes](TODO.md).
- [Development setup](docs/development/SETUP.md), [workflow](docs/development/WORKFLOW.md), [handoff](CODEX_HANDOFF.md).
- `MeshPDA-CE/`: C#/.NET Compact Framework 3.5 PDA application.
- `MeshPDA-Bridge-FW/`: ESP32 bridge source.
- `ReleasePackages/`: downloads, milestones and protected rollback references.

Annotated tag `meshpdace-A87` identifies the A87 build inputs; its ZIP includes BUILD_RECORD.json. A87 remains a milestone alongside protected baselines and retained packages. The optional custom Heltec observer firmware is distributed separately in its private repository; standard MeshCore nodes need no custom firmware for M5/PDA compatibility. Personal logs, contacts, channel/identity backups and map tiles are excluded.
