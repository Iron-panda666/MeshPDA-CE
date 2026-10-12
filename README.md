# MeshPDA-CE

## Current development candidate: PDA B105 / M5 B100

B105 fixes invisible SET keyboard stops: CLOCK / UTC and MY ADVERT are now recognized by the same header registry as navigation, and arrows select only laid-out sections. MY ADVERT is MeshCore-only. Both Storage Card2 EXEs are updated; genuine CF build, native startup and the user's Honeywell/MC navigation check pass. See [B105 evidence](docs/development/B105_SET_HEADERS.md). The separate first-switch repaint report remains under investigation in [#40](https://github.com/Iron-panda666/MeshPDA-CE/issues/40).

B104 separates SET selection from opening: HW arrows select available sections without expanding them, Enter opens the selected section, and a stylus tap opens/closes it. Native keys remain available inside setting fields. Both Storage Card2 EXEs are updated; genuine CF build and native startup pass. Interactive device acceptance remains pending. See [B104 keyboard behavior](docs/development/B104_SET_KEYBOARD.md).

B103 gives RAW an independent vertical rail on the left and horizontal rail below. Small LCDs use narrow CAN-style painted rails, including DEV's main rail on the right; hardware arrows navigate the selected area. CONTACT startup still loads in 24-row slices, with coalesced buffered painting. On Honeywell, 519 contacts restore with no skipped rows and the user confirms flicker/DEV are acceptable. Both Storage Card2 EXEs updated; M5 stays B100. See [B103 behavior and evidence](docs/development/B103_RAW_NAVIGATION.md).

B102 makes RAW a single-line table with its own horizontal scrollbar and alternating theme-aware rows. Events remain wrapped. Native scrollbar settings are updated only when changed to reduce the remaining DEV-bar flicker. Both Storage Card2 EXEs are updated; M5 stays B100. See [B102 notes](docs/development/B102_RAW_TABLE.md) and [native acceptance #36](https://github.com/Iron-panda666/MeshPDA-CE/issues/36).

B101 draws fixed DEV as one buffered viewport with a separate scrollbar and theme-aware section cards. Changing log/state text no longer moves native child windows. The clickable version joke, Demo and full-wrap logs remain. Both Storage Card2 EXEs are updated; M5 remains B100. See [B101 notes](docs/development/B101_DEV_CARDS.md) and [native acceptance #35](https://github.com/Iron-panda666/MeshPDA-CE/issues/35).

B100 pairs **PDA 03-B100 / 0.3.100.0 and M5 B100** with verified PDA/LINK/NODE states and fixed DEV variant 2. DEV retains the centered clickable joke, puts Demo to the right, wraps Events/RAW in full and moves telemetry below logs. Real synchronization phases, TX/RX, last data RX and session own-advert status are visible. Both Storage Card2 executable paths and M5 COM3 are updated; native startup and QVGA DEV header pass. B98 is removed, maps/settings/backups retained and COM4 untouched. Full MC/MT and Wi-Fi/BT acceptance remains pending. See [B100 evidence and contract](docs/development/B100_BRIDGE_DEV.md). Earlier version records below are historical; B100 implements the fixed DEV portion of their proposal.

B99 fixes the B98 startup failure by enforcing Compact Framework core references and replacing unsupported APIs. **03-B99 / 0.3.99.0** is staged on the Honeywell Storage Card2 with scan support; native log reaches APP start. M5 on COM3 is updated to B96 after a full B88 backup. Settings restart and full MC/MT acceptance remain pending. See [B99 evidence](docs/development/B99_CF_STARTUP.md).

B98 was staged on the user's Honeywell Dolphin 6110 **Storage Card2** on 2026-10-12, using its Honeywell decoding assembly. Previous B95 binaries were archived and maps/user data preserved. Physical acceptance is pending; M5 was not flashed.

B98 saves local screen/connection/path/position-display preferences on change and when backgrounded, with checksummed snapshot recovery after interruption. SET adds system-language detection, partial DE/PL/SK/CZ preview translations, metric/imperial/nautical distance display and six English Imperial-selection jokes. English remains the complete UI; altitude inputs and exports remain metric. See [B98 behavior and limits](docs/development/B98_APP_PREFERENCES.md). PDA metadata is **03-B98 / 0.3.98.0**, paired with unchanged B96 M5 firmware. Build/core checks pass; native-device acceptance remains pending.

B97 improves shared MeshCore/Meshtastic map clustering across grid boundaries, centers shared controls and defaults to Light while retaining Dark. The [DEV/SET layout proposal](docs/development/B97_UI_REVIEW.md) and [interactive preview source](docs/development/B97_DEV_SET_PREVIEW.html) include a proposed Slate theme and synchronization view; those proposals are not implemented in the PDA yet. B97 PDA retains B96 automatic MeshCore node recovery and pairs with the unchanged B96 M5 firmware. Both components must be updated for recovery behavior; see [B96 recovery notes](docs/development/B96_NODE_RECONNECT.md). This is a **development candidate**, with physical acceptance pending; no SD deployment or M5 flash is performed by this source change. B95 QR functionality and earlier Meshtastic work remain included.

MeshPDA-CE is a lightweight Windows Mobile 5/6 client for HP iPAQ hx4700-class PDAs and Honeywell Dolphin devices. It supports MeshCore and Meshtastic, each with separate protocol state and channel models.

### Why bring an old PDA back?

The PDA still boots, has real buttons and a stylus, and deserves a more interesting job than being a drawer ornament. MeshPDA-CE gives it a second life as a mesh-radio console. It is built with Visual Studio 2008, C#, the Windows Mobile SDK and .NET Compact Framework 3.5 so it runs natively on the hardware. Yes, Windows Mobile is still getting new software in 2026.

## Contributors and development approach

- **Tomket/Iron-Panda666** — project creator and maintainer; requirements, design decisions, code review and testing on real PDA/radio hardware.
- **Codex (OpenAI)** — AI development assistant helping with implementation, state combinations, debugging, documentation and automated checks.

This project uses **AI-assisted development**, also commonly called **vibe coding**, with human review and hardware testing. Tomket/Iron-Panda666 understands the code and guides the project; AI helps cover the many combinations of protocols, connection modes and device states, and the debugging work they create.

> "I understand the code, but I do not have the time to work through every possible combination and then debug all of them by hand. AI helps me develop and investigate those cases; I make the decisions and test the result on the hardware."

The [GitHub Contributors graph](https://github.com/Iron-panda666/MeshPDA-CE/graphs/contributors) is generated from Git commit attribution. The explicit AI-assistance credit above is separate from that graph; it does not represent a separate Codex GitHub contributor account.

## Retained working milestone: A87

The retained working milestone is **A87**. Newer B-series work remains under device evaluation until its acceptance is complete. A87 remains the user's confirmed working reference. See the [A87 evidence](docs/development/A87_WORKING.md), [B94 notes](docs/development/B94_MESHCORE_CONTACT_QR.md), and [B93 channel notes](docs/development/B93_MESHTASTIC_CHANNELS.md).

PDA: **03-A87 / 0.3.87.0**. M5StickC PLUS2: **A87**. Promoted to the working A-series at the user's request; no B87 binary is distributed.

- [Download the complete A87 ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A87-Working.zip): portable EXE, matching ARM CAB, one unified M5 firmware, user guides, source/build record, checksums and empty maps/log/data/backup/UART folders.
- [A87 GitHub Release](https://github.com/Iron-panda666/MeshPDA-CE/releases/tag/meshpdace-A87). This repository remains private; downloads require member access.
- [Installation and validation](ReleasePackages/README.md), [bridge setup](docs/user-guides/BRIDGE_SETUP.md), [clock and messaging](docs/user-guides/CLOCK_AND_MESSAGES.md).
- Contacts, channel/DM messages, offline maps, standard-node MTU, PDA/node UTC synchronization, M5 backup RTC and selected-contact transfer.
- Actual hashtag/private node channel Add/Reload; separate channel/contact/Room conversations; per-node BLE PIN and native keyboard.
- SET self-advert Zero Hop/Flood, hold a sender for contact/message actions, and centered map cluster counts. [User guide](docs/user-guides/ADVERT_AND_CONTACT_ACTIONS.md).

The working designation follows the user's successful connection/message reports and promotion request. A87 physical acceptance is recorded separately in [A87 notes](docs/development/A87_WORKING.md). B94 is staged on SD for evaluation; this does not change M5 firmware or promote B94 to a product release. No B94 binary package, firmware image, version tag or GitHub Release is created by this work.

## One firmware, four modes

```text
WiFi>Bridge>BLE: PDA --Wi-Fi/TCP--> M5 --Bluedroid BLE/GATT--> node
BT>Bridge>BLE:   PDA --Classic SPP--> M5 --Bluedroid BLE/GATT--> node
WiFi>Bridge>TCP and BT>Bridge>TCP: M5 forwards to a configured TCP endpoint
```

The two normal PDA routes are **WiFi>Bridge>BLE** and **BT>Bridge>BLE**. The TCP target routes, **WiFi>Bridge>TCP** and **BT>Bridge>TCP**, are available in the PDA's Expert mode. Button A selects among the four M5 modes; hold B for three seconds to lock/unlock physical mode selection. Scan from the PDA app and match its connection mode to the M5 display. One Bluedroid host serves BLE and Classic SPP on the shared controller; `m5stickc_plus2_bt_bridge` is the single firmware image. Protected A74/A76/A77 rollback references remain intact.

First configure a standard node in its Android app: radio settings, name, channels/rooms and BLE PIN. Disconnect Android before the PDA connects. CAN is the Channels page. MeshCore supports hashtag and private channels; Meshtastic uses numbered radio slots. B93 adds Meshtastic slot editing with PSK generation and readback; B94 adds MeshCore contact QR sharing/import. See the [Channels and conversations guide](docs/user-guides/CHANNELS_AND_CHAT.md) and [contact QR guide](docs/user-guides/MESHCORE_CONTACT_QR.md). Overheard retransmission feedback remains [#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21); a node's send acceptance does not prove RF delivery or an answer from another user.

## Development and validation

The unified M5 firmware retains the A87 working identifier. B94 is an internal PDA candidate and is not a product release. No custom node firmware is required. Room permissions, clock/RTC/GPS, prolonged operation, TCP targets, more PDA models, Meshtastic channel writes, Honeywell QR scanning and CAB installation retain separate acceptance checks.

The project may be published later. The repository remains private for now.

## Documentation and repository

- [Documentation index](docs/README.md), [CHANGELOG](CHANGELOG.md), [TODO with task notes](TODO.md).
- [Development setup](docs/development/SETUP.md), [workflow](docs/development/WORKFLOW.md), [handoff](CODEX_HANDOFF.md).
- `MeshPDA-CE/`: C#/.NET Compact Framework 3.5 PDA application.
- `MeshPDA-Bridge-FW/`: ESP32 bridge source.
- `ReleasePackages/`: downloads, milestones and protected rollback references.

Annotated tag `meshpdace-A87` identifies the A87 build inputs; its ZIP includes BUILD_RECORD.json. A87 remains a milestone alongside protected baselines and retained packages. The optional custom Heltec observer firmware is distributed separately in its private repository; standard MeshCore nodes need no custom firmware for M5/PDA compatibility. Personal logs, contacts, channel/identity backups and map tiles are excluded.
