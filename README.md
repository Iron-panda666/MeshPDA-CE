# MeshPDA-CE

![MeshPDA-CE — Classic handhelds. Modern mesh. Windows Mobile 5/6 · CE.](docs/branding/field-amber-banner.png)

<p align="center">
  <a href="https://github.com/Iron-panda666/MeshPDA-CE/pull/30"><img src="docs/branding/badge-working.svg" alt="Current paired build: A116" width="108"></a>
  <a href="#devices"><img src="docs/branding/badge-platform.svg" alt="Platform: Windows Mobile 5/6 · CE" width="229"></a>
  <a href="#architecture"><img src="docs/branding/badge-bridge.svg" alt="Bridge: M5StickC PLUS2" width="166"></a>
  <a href="#features"><img src="docs/branding/badge-mesh.svg" alt="Mesh: MeshCore · Meshtastic" width="202"></a>
  <a href="#license"><img src="docs/branding/badge-license.svg" alt="Project license: pending" width="122"></a>
  <br><br><br>
  <a href="#overview">Overview</a> · <a href="#features">Features</a> · <a href="#devices">Devices</a> · <a href="#architecture">Architecture</a> · <a href="#screenshots">Screenshots</a> · <a href="#installation">Installation</a> · <a href="#downloads">Downloads</a> · <a href="#documentation">Documentation</a>
  <br><br><br>
  <strong><a href="ReleasePackages/MeshPDA-CE-Ver-03-A87-Working.zip">Get the A87 working package</a> · <a href="docs/user-guides/BRIDGE_SETUP.md">Read the setup guide</a> · <a href="https://github.com/Iron-panda666/MeshPDA-CE/pull/30">Review current development</a></strong>
</p>

| Build | PDA | M5 |
|---|---|---|
| Working reference | **03-A87 / 0.3.87.0** | **A87** |
| Current paired A-series / PR #30 | **03-A116 / 0.3.116.0** | **A116** |

The repository and its downloads are private; sign in with repository access. A116 pairs the PDA and M5 identifiers and adds explicit PDA/node list cleanup. Both devices are deployed under A116; see [paired-build evidence](docs/development/A116_PAIRED_BUILD.md). It retains B116 MC/MT message reception details on stylus hold, verified Add-to-node visibility and corrected contact last-heard/unread layout, retaining B115's received-message duplicate guard. Source is in [PR #30](https://github.com/Iron-panda666/MeshPDA-CE/pull/30); native feature acceptance is tracked separately. It retains B114's explicit MeshCore delivery/route states, per-contact repeater routes, Flood scopes and checked radio configuration. It also draws emoji inside the composer with text, caret and selection; see [routes, regions and delivery](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/user-guides/ROUTES_REGIONS_AND_DELIVERY.md). It retains the B111 caption-free 36-icon picker and B110 telemetry, independent profiles, own advert history and RF feedback. The user confirms B110 emoji/advert/scrolling, and B111 QVGA picker layout is captured; wider physical acceptance remains in progress. A116 continues the A-series; no new packaged release is created here; see [B112 composer](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B112_INLINE_EMOJI_COMPOSER.md), [B111 picker](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B111_EMOJI_PICKER.md), [B110 implementation evidence](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B110_TELEMETRY_AND_PROFILES.md), [controls and limits](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/user-guides/TELEMETRY_PROFILES_AND_EMOJI.md) and [open tasks](TODO.md).

**Main keeps the A87 working source and downloads. A116 source is on the separate branch in [PR #30](https://github.com/Iron-panda666/MeshPDA-CE/pull/30); its new features still require device validation. This README presents the project and does not promote a new application or firmware release.**

## Overview

MeshPDA-CE brings **MeshCore and Meshtastic to classic Windows Mobile / Windows CE handhelds**. Use real buttons and a stylus for contacts, messages, offline maps and bridge diagnostics. Each protocol retains its own state and channel model.

B114 shows the stored local date and time (`dd.MM.yyyy HH:mm`) beside each private/channel message in both protocols, including saved history. Small-display device acceptance is tracked in [#53](https://github.com/Iron-panda666/MeshPDA-CE/issues/53).

The B114 emoji picker uses compact cells, more columns on wider displays and a right scrollbar when needed. Select with hardware arrows and insert with Enter or a stylus tap; Done/Escape returns without inserting. The system keyboard button is hidden only while this picker is open. Device acceptance: [#54](https://github.com/Iron-panda666/MeshPDA-CE/issues/54).

The PDA still boots, has real buttons and a stylus, and deserves a more interesting job than being a drawer ornament. Built in C# with Visual Studio 2008 and .NET Compact Framework 3.5, MeshPDA-CE gives it a second life as a mesh-radio console. Windows Mobile is still getting new software in 2026.

## Features

| Area | What you can do |
|---|---|
| Contacts and nodes | Browse the local contact/node store, details, favorites and notes; MeshCore contact QR sharing/import supports an optional Honeywell scanner or camera. |
| Messages and channels | Channel and direct conversations, unread indicators and sender actions. MeshCore hashtag/private channels and Rooms remain separate from Meshtastic radio slots. |
| Telemetry and own advert | Full received-readings list, deliberate requests and local private MSG results. CONT My detail exposes MC Zero Hop/Flood advert and saved node-acceptance history. |
| Emoji and RF feedback | 36 Unicode pictograms in a caption-free stylus/HW picker and PNG rendering; MC overheard flood-path observations in DEV and MSG, separate from delivery ACK. |
| Offline maps | Local map tiles, node positions, zoom/pan, cluster counts and metric/imperial/nautical distance display. |
| DEV diagnostics | Synchronization phases, separate PDA/LINK/NODE states, TX/RX and last data RX, Events and independently scrollable RAW. |
| Recovery | MeshCore node-loss waiting and automatic bridge recovery, with a fresh handshake after node return. |
| Personalization | **Light** by default, **Dark**, or **Field Amber**; saved local preferences, system/EN language and partial DE/PL/SK/CZ previews. |
| Protocol profiles | Shared screen/language choices, separate MC/MT route/endpoints/COM and position choices, with checked snapshot recovery. |

Field Amber uses graphite surfaces, ivory text and amber accents with dark text on filled selections. RAW uses two lighter gray row surfaces for readability. Health states keep their green/yellow/red meanings. Choose **SET → SCREEN → Theme → Field Amber**; see the [theme guide](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/user-guides/THEMES.md).

Capabilities have separate acceptance scopes. Current Honeywell testing does not establish every protocol/transport/device combination; see [development and validation](#development-and-validation).

## Devices

| Component | Role and current evidence |
|---|---|
| **HP iPAQ hx4700-class PDA** | Original VGA target with Windows Mobile/Pocket PC controls. |
| **Honeywell Dolphin 6110** | Current physical QVGA test device; native Compact Framework startup and selected MeshCore interactions verified. |
| **M5StickC PLUS2** | Wi-Fi or Classic Bluetooth SPP connection to the PDA; BLE or configured TCP connection to the node. One unified firmware. |
| **MeshCore / Meshtastic node** | Standard supported node firmware; custom Heltec firmware is optional and maintained separately. |

The PDA needs a compatible **Windows Mobile 5/6 or Windows CE environment with .NET Compact Framework 3.5**. Build tools use the Windows Mobile 6 SDK. The platform label describes the target family; every model/OS combination still needs its own device check.

## Architecture

```mermaid
flowchart LR
    PDA["Windows Mobile / CE PDA"] -->|"Wi-Fi / TCP or Bluetooth SPP"| M5["M5StickC PLUS2 bridge"]
    M5 -->|"BLE / GATT"| MC["MeshCore node"]
    M5 -->|"BLE / GATT"| MT["Meshtastic node"]
    M5 -.->|"Expert TCP target route"| TCP["Configured TCP endpoint"]
```

| M5 route | PDA side | Node side |
|---|---|---|
| `WiFi>Bridge>BLE` | Wi-Fi / TCP | BLE companion |
| `BT>Bridge>BLE` | Classic Bluetooth SPP | BLE companion |
| `WiFi>Bridge>TCP` | Wi-Fi / TCP | Configured TCP endpoint |
| `BT>Bridge>TCP` | Classic Bluetooth SPP | Configured TCP endpoint |

The BLE routes are the normal PDA choices; TCP target routes appear in Expert mode. M5 button A cycles the four routes; hold B for three seconds to lock/unlock physical mode selection. Match the PDA route to the M5 display. One Bluedroid host serves Classic SPP and BLE; switching routes does not require reflashing. See [bridge setup](docs/user-guides/BRIDGE_SETUP.md).

**PDA**, **LINK** and **NODE** report separate readiness. A node can remain connected while the PDA app is closed. TX/RX show activity independently of readiness; a quiet healthy link need not turn yellow. Radio send acceptance does not prove delivery to another user.

## Screenshots

<details>
<summary>Browse the historical VGA interface references</summary>

These are generated interface references, not physical captures or current B106 Field Amber screenshots. Private device logs and contact screenshots are not included.

<p align="center">
  <a href="docs/screenshots/hx4700-vga/01-map.png"><img src="docs/screenshots/hx4700-vga/01-map.png" alt="Historical VGA map interface reference — open full size" width="160"></a>
  <a href="docs/screenshots/hx4700-vga/03-node-list.png"><img src="docs/screenshots/hx4700-vga/03-node-list.png" alt="Historical VGA contact list interface reference — open full size" width="160"></a>
  <a href="docs/screenshots/hx4700-vga/05-dev.svg"><img src="docs/screenshots/hx4700-vga/05-dev.svg" alt="Historical VGA DEV interface reference — open full size" width="160"></a>
</p>

Click a thumbnail to open the original image at full size.

[Screenshot index and provenance](docs/screenshots/README.md)

</details>

## Installation

Before connecting the PDA for the first time:

1. Prepare the node in the corresponding **Android application — MeshCore or Meshtastic**.
2. Complete the initial setup and verify the configuration, radio settings, channels and **BLE PIN**.
3. **Disconnect Android from the node**; do not merely leave its app in the background.
4. Only then connect the **PDA through the M5 bridge**.

See the [separate first-initialization step](docs/user-guides/BRIDGE_SETUP.md#first-use-initialize-the-node-in-android).

1. Download and extract the [complete A87 working ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A87-Working.zip), or build the intended candidate using the [Windows build guide](docs/development/SETUP.md).
2. Copy the portable EXE and its dependencies to the PDA's storage card. Preserve existing maps, data, logs, backups and settings when updating. Run one executable copy.
3. Use the matching unified M5 firmware. Configure the node's name, radio settings, channels and BLE PIN in its companion app; disconnect that companion before connecting the PDA.
4. Connect the PDA to the M5 using Wi-Fi or Bluetooth SPP. In SET, choose the matching route and protocol, scan/select the node and connect.
5. Check DEV synchronization and PDA/LINK/NODE readiness, then browse CONT/NODE, CAN, MAP and MSG.

The ARM CAB is included in A87, but CAB installation remains a separate unvalidated path. Follow the [setup guide](docs/user-guides/BRIDGE_SETUP.md) for addresses, ports, PIN handling and troubleshooting, and the [offline map guide](docs/user-guides/OFFLINE_MAPS.md) for tiles.

## Downloads

**A87 is the retained working milestone.** Newer B-series builds remain development candidates until their acceptance is complete.

- [Complete A87 ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A87-Working.zip) — portable EXE, ARM CAB, matching unified M5 image, user guides, source/build record, checksums and empty data/map folders.
- [A87 GitHub Release](https://github.com/Iron-panda666/MeshPDA-CE/releases/tag/meshpdace-A87) and [working-milestone evidence](docs/development/A87_WORKING.md).
- [Package inventory and checksums](ReleasePackages/README.md) — earlier milestones and protected A74/A76/A77 rollback references.

No maps, personal contacts, credentials or private logs are bundled. This README update does not create a new ZIP, CAB, tag or GitHub Release.

## Documentation

- [Documentation index](docs/README.md) · [Channels and chat](docs/user-guides/CHANNELS_AND_CHAT.md) · [Clock and messaging](docs/user-guides/CLOCK_AND_MESSAGES.md).
- [MeshCore contact QR](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/user-guides/MESHCORE_CONTACT_QR.md) · [Advert and contact actions](docs/user-guides/ADVERT_AND_CONTACT_ACTIONS.md) · [Themes](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/user-guides/THEMES.md).
- [Clear local contacts/nodes while keeping favorites](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/user-guides/LOCAL_CLEANUP.md).
- [Telemetry, protocol profiles, emoji, My advert and local position privacy](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/user-guides/TELEMETRY_PROFILES_AND_EMOJI.md).
- [Build setup](docs/development/SETUP.md) · [Development workflow](docs/development/WORKFLOW.md) · [Changelog](CHANGELOG.md) · [Open tasks](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/TODO.md) · [Handoff](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/CODEX_HANDOFF.md).
- [Banner and badge sources](docs/branding/README.md).

| Repository area | Contents |
|---|---|
| `MeshPDA-CE/` | C# / .NET Compact Framework 3.5 PDA application |
| `MeshPDA-Bridge-FW/` | Unified ESP32 bridge firmware source |
| `docs/` | User guides, development evidence and branding |
| `ReleasePackages/` | Working downloads, milestones and protected rollback references |

## Development and validation

Current candidate: **PDA B114 / M5 B100** on `codex/node-reconnect`, reviewed in [PR #30](https://github.com/Iron-panda666/MeshPDA-CE/pull/30). B114 adds explicit MC delivery/mode, per-contact routes and public Flood scopes with checked radio configuration. B109 added shared MSG body/thumb dragging, corrects empty-editor HW routing and retains per-conversation reading anchors. It retains B108 first SET/favorite-safe local cleanup, B107 startup choice, B106 Amber/README and B103 small-batch contact restoration. See [B109 evidence](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B109_MSG_NAVIGATION.md), [B108 evidence](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B108_SET_AND_CLEAR.md) and [B106 theme notes](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B106_FIELD_AMBER.md).

Full MC/MT, Wi-Fi/BT, QVGA/VGA, settings lifecycle, QR/CAB and long-runtime acceptance remains tracked in [TODO](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/TODO.md). Native checks for MSG navigation [#46](https://github.com/Iron-panda666/MeshPDA-CE/issues/46), the first CONT-to-SET transition [#40](https://github.com/Iron-panda666/MeshPDA-CE/issues/40) and favorite-safe cleanup [#44](https://github.com/Iron-panda666/MeshPDA-CE/issues/44) remain separate from build/synthetic test results.

<details>
<summary>Earlier development candidates and their recorded evidence</summary>

B105 fixes invisible SET keyboard stops: CLOCK / UTC and MY ADVERT are now recognized by the same header registry as navigation, and arrows select only laid-out sections. MY ADVERT is MeshCore-only. Both Storage Card2 EXEs are updated; genuine CF build, native startup and the user's Honeywell/MC navigation check pass. See [B105 evidence](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B105_SET_HEADERS.md). The separate first-switch repaint report remains under investigation in [#40](https://github.com/Iron-panda666/MeshPDA-CE/issues/40).

B104 separates SET selection from opening: HW arrows select available sections without expanding them, Enter opens the selected section, and a stylus tap opens/closes it. Native keys remain available inside setting fields. Both Storage Card2 EXEs are updated; genuine CF build and native startup pass. Interactive device acceptance remains pending. See [B104 keyboard behavior](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B104_SET_KEYBOARD.md).

B103 gives RAW an independent vertical rail on the left and horizontal rail below. Small LCDs use narrow CAN-style painted rails, including DEV's main rail on the right; hardware arrows navigate the selected area. CONTACT startup still loads in 24-row slices, with coalesced buffered painting. On Honeywell, 519 contacts restore with no skipped rows and the user confirms flicker/DEV are acceptable. Both Storage Card2 EXEs updated; M5 stays B100. See [B103 behavior and evidence](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B103_RAW_NAVIGATION.md).

B102 makes RAW a single-line table with its own horizontal scrollbar and alternating theme-aware rows. Events remain wrapped. Native scrollbar settings are updated only when changed to reduce the remaining DEV-bar flicker. Both Storage Card2 EXEs are updated; M5 stays B100. See [B102 notes](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B102_RAW_TABLE.md) and [native acceptance #36](https://github.com/Iron-panda666/MeshPDA-CE/issues/36).

B101 draws fixed DEV as one buffered viewport with a separate scrollbar and theme-aware section cards. Changing log/state text no longer moves native child windows. The clickable version joke, Demo and full-wrap logs remain. Both Storage Card2 EXEs are updated; M5 remains B100. See [B101 notes](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B101_DEV_CARDS.md) and [native acceptance #35](https://github.com/Iron-panda666/MeshPDA-CE/issues/35).

B100 pairs **PDA 03-B100 / 0.3.100.0 and M5 B100** with verified PDA/LINK/NODE states and fixed DEV variant 2. DEV retains the centered clickable joke, puts Demo to the right, wraps Events/RAW in full and moves telemetry below logs. Real synchronization phases, TX/RX, last data RX and session own-advert status are visible. Both Storage Card2 executable paths and M5 COM3 are updated; native startup and QVGA DEV header pass. B98 is removed, maps/settings/backups retained and COM4 untouched. Full MC/MT and Wi-Fi/BT acceptance remains pending. See [B100 evidence and contract](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B100_BRIDGE_DEV.md). Earlier version records below are historical; B100 implements the fixed DEV portion of their proposal.

B99 fixes the B98 startup failure by enforcing Compact Framework core references and replacing unsupported APIs. **03-B99 / 0.3.99.0** is staged on the Honeywell Storage Card2 with scan support; native log reaches APP start. M5 on COM3 is updated to B96 after a full B88 backup. Settings restart and full MC/MT acceptance remain pending. See [B99 evidence](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B99_CF_STARTUP.md).

B98 was staged on the user's Honeywell Dolphin 6110 **Storage Card2** on 2026-10-12, using its Honeywell decoding assembly. Previous B95 binaries were archived and maps/user data preserved. Physical acceptance is pending; M5 was not flashed.

B98 saves local screen/connection/path/position-display preferences on change and when backgrounded, with checksummed snapshot recovery after interruption. SET adds system-language detection, partial DE/PL/SK/CZ preview translations, metric/imperial/nautical distance display and six English Imperial-selection jokes. English remains the complete UI; altitude inputs and exports remain metric. See [B98 behavior and limits](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B98_APP_PREFERENCES.md). PDA metadata is **03-B98 / 0.3.98.0**, paired with unchanged B96 M5 firmware. Build/core checks pass; native-device acceptance remains pending.

B97 improves shared MeshCore/Meshtastic map clustering across grid boundaries, centers shared controls and defaults to Light while retaining Dark. The [DEV/SET layout proposal](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B97_UI_REVIEW.md) and [interactive preview source](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B97_DEV_SET_PREVIEW.html) include a proposed Slate theme and synchronization view; those proposals are not implemented in the PDA yet. B97 PDA retains B96 automatic MeshCore node recovery and pairs with the unchanged B96 M5 firmware. Both components must be updated for recovery behavior; see [B96 recovery notes](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/docs/development/B96_NODE_RECONNECT.md). This is a **development candidate**, with physical acceptance pending; no SD deployment or M5 flash is performed by this source change. B95 QR functionality and earlier Meshtastic work remain included.

</details>

## Contributors and development approach
- **Tomket/Iron-Panda666** — project creator and maintainer; requirements, design decisions, code review and testing on real PDA/radio hardware.
- **Codex (OpenAI)** — AI development assistant helping with implementation, state combinations, debugging, documentation and automated checks.

This project uses **AI-assisted development**, also commonly called **vibe coding**, with human review and hardware testing. Tomket/Iron-Panda666 understands the code and guides the project; AI helps cover the many combinations of protocols, connection modes and device states, and the debugging work they create.

> "I understand the code, but I do not have the time to work through every possible combination and then debug all of them by hand. AI helps me develop and investigate those cases; I make the decisions and test the result on the hardware."

The [GitHub Contributors graph](https://github.com/Iron-panda666/MeshPDA-CE/graphs/contributors) is generated from Git commit attribution. The explicit AI-assistance credit above is separate from that graph; it does not represent a separate Codex GitHub contributor account.

## License

A project-wide license file has not been added yet; the badge records that status. Bundled third-party components retain their own notices, including [ZXing.Net](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/ThirdParty/ZXing.Net-0.16.11/LICENSE.txt) and the [pinned Noto Emoji PNGs](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/node-reconnect/ThirdParty/NotoEmoji/README.md). See the [branding provenance](docs/branding/README.md) for the supplied illustration.
