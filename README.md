# MeshPDA-CE

![MeshPDA-CE - Classic handhelds. Modern mesh.](docs/branding/field-amber-banner.png)

<p align="center">
  <a href="https://github.com/Iron-panda666/MeshPDA-CE/raw/b86908529758aa3dfaeabcc9fb5edd7fa936acde/ReleasePackages/MeshPDA-CE-A116-Stable.zip"><img src="https://img.shields.io/badge/Download-A116%20Stable-197344?style=for-the-badge&amp;logo=github&amp;logoColor=white" alt="Download A116 Stable" height="36"></a>
</p>

<p align="center">
  <a href="#current-version"><img src="docs/branding/badge-working.svg" alt="Device-accepted reference A116" width="108"></a>
  <a href="#requirements"><img src="docs/branding/badge-platform.svg" alt="Windows Mobile 5/6 with .NET CF 3.5" width="229"></a>
  <a href="#requirements"><img src="docs/branding/badge-bridge.svg" alt="M5StickC PLUS2" width="166"></a>
  <a href="#license"><img src="docs/branding/badge-license.svg" alt="Original code GPL-3.0-only" width="168"></a>
</p>

[Project](#project) · [Current version](#current-version) · [Downloads](#downloads) · [Installation](#installation) · [Preview](#preview) · [Help](#help-and-documentation) · [License](#license)

<a name="development-paused"></a>

## $\color{#E5484D}{\textsf{Development paused}}$

MeshPDA-CE remains functional. I have paused active development of this C# and .NET Compact Framework edition to focus on **MeshPDA-CE-Native**, a C++ rewrite.

On older handhelds, memory is tight and every redraw counts. I wanted more control over how the app draws maps, scrolls through messages and fits controls onto small screens than I could comfortably achieve with the current Windows Forms interface. The goal is to use less memory and make the interface feel smoother on the hardware these devices already have.

The Native project will stay private until a working version is ready to share. For now, **A116** is the last PDA and bridge pair confirmed on hardware. **A119** is available for testing.

## Project

MeshPDA-CE brings MeshCore and Meshtastic to older Windows Mobile handhelds. It supports messaging, contacts and offline maps, with an M5StickC PLUS2 handling the connection between the PDA and the node. Each protocol keeps its own data and connection profile.

For the usual BLE setup, you don't need a PC running alongside it. Configure the node first, then connect the PDA to the M5 over Wi-Fi or Bluetooth SPP.

## Current version

| Version | Status | Evidence |
| --- | --- | --- |
| **A116** | **Stable** | Last confirmed PDA and M5 pair. New builds need separate testing. |
| **A119** | **Experimental** | M5 route switching tested. Full PDA sync and radio delivery pending. |

See the [distribution review](LICENSE_STATUS.md) before sharing any package.

A119 is available for testing. It keeps the A117 and A118 changes, including contact import without the Honeywell SDK, M5 Wi-Fi setup and channel selection for Meshtastic chat. Both protocols open the connection page after startup.

The main change in A119 is on the M5: Wi-Fi switches off in `BT>Bridge>BLE` because neither connection needs it. Selecting another route turns it back on without restarting the M5.

The M5 passed 13 route changes in one session without a reboot. The PDA app builds against Compact Framework 3.5 and A119 has been copied to the storage card. The complete PDA-to-node connection and message delivery still need testing. See the [test record](docs/development/A119_WIFI_RADIO.md) for the checks that have been done.

A116 remains the last confirmed working pair. A118 is also kept for rollback.

## Downloads

The [download folder](ReleasePackages/README.md) has A119, A118 and A116, with checksums and license notes. A119 includes the PDA app, matching M5 firmware, an ARM CAB and the source files used for the build. Get [A116 Stable](https://github.com/Iron-panda666/MeshPDA-CE/releases/latest) for normal use.

If you're building from source, use the branch linked in [PR #79](https://github.com/Iron-panda666/MeshPDA-CE/pull/79). The changes haven't been merged yet, so the C# app and firmware sources on `main` are still A116.

Protected BT A74 and Wi-Fi A76/A77 milestones are kept separately. Older ordinary ZIPs were backed up before removal from the current folder; their Git history is still available.

## Requirements

### PDA

- **System:** ARM touchscreen handheld running Windows Mobile 5 or 6 with **.NET Compact Framework 3.5** installed. The project targets Windows Mobile 6 Professional. Other Windows CE images may lack required components even with the runtime installed.
- **Display:** QVGA (240 × 320) is the smallest layout tested on a handheld. The app also has a VGA (480 × 640) layout.
- **Storage:** Keep the app and its decoder DLL together in a writable folder for settings, contacts and message history. Offline maps need additional space.

The Honeywell Dolphin 6110 was used for on-device testing. The HP iPAQ hx4700 is a target device. Check the installed OS and runtime before trying it. No minimum CPU speed or RAM size has been established.

> [!WARNING]
> **MeshCore contact QR scanning is experimental.** Built-in scanners and cameras vary by PDA/MDA model and driver. Scanning may fail or be unavailable on your device. If that happens, paste the contact text instead.

### Live messaging with the standard BLE setup

1. Connect the PDA to an **M5StickC PLUS2** running the matching bridge firmware over **Wi-Fi or Bluetooth Classic SPP**. For SPP, assign an outgoing COM port on the PDA.
2. Connect the M5 to a **configured MeshCore companion or Meshtastic node** over BLE. Disconnect any phone using the node first.

The M5 handles BLE, so the PDA does not need built-in BLE. Standard node firmware is sufficient. Custom Dual firmware and offline maps are optional. The download includes no map tiles or personal records.

## Installation

### 1. Prepare the node in Android

Connect the node in its MeshCore or Meshtastic Android app. Set its name, radio/region, channels/keys, privacy choices and BLE PIN, then check that it works.

Disconnect Android before connecting the PDA. Leaving the app in the background can keep BLE occupied. Use Android again when you need to change the node configuration, with the PDA disconnected.

### 2. Download the app and install M5 firmware

Choose a ZIP from [ReleasePackages](ReleasePackages/README.md). Keep the EXE, decoder DLL, notices and supplied folders together. Try A119 in a separate folder and keep the existing installation, including settings, maps, contacts and history. Run only one copy of the app.

Follow the [M5 first-flash and update guide](docs/user-guides/M5_FIRMWARE_INSTALL.md). PlatformIO is the supported build/upload method; Arduino IDE hasn't been checked with these pinned dependencies and patches. The supplied BIN is an application image for `0x10000`, not a complete image for blank hardware. Preserve NVS and bonds when updating. Changing bridge modes needs no reflash.

Copy the portable files to the PDA's card. The CAB is another option, but installation on a PDA still needs testing.

### 2.1 Prepare offline maps (optional)

For maps, see [offline tiles](docs/user-guides/OFFLINE_MAPS.md) or the [Geofabrik -> QGIS -> PDA guide](docs/user-guides/GEOFABRIK_TO_XYZ.md), which covers vector data, rendering and practical zoom/storage choices.

### 3. Set up the PDA connection

For `BT>Bridge>BLE`, pair the M5's Serial Port service in Windows Mobile and assign an outgoing COM port. The [illustrated Bluetooth guide and PDF](docs/user-guides/bluetooth-serial-port/README.md) show the steps. This PDA COM number is separate from the USB COM number on the PC.

For `WiFi>Bridge>BLE`, join the M5's access point as described in [bridge setup](docs/user-guides/BRIDGE_SETUP.md). Select the same route on the M5 and PDA.

### 4. First connection

Start the app and choose the protocol. A118/A119 open CON for both; in A116 you may need to open it manually. Select the route and COM port or bridge IP, scan for BLE nodes, choose the node and enter its BLE PIN. Press BLE Conn once and wait for synchronization and PDA/LINK/NODE readiness.

The [illustrated app guide and PDF](docs/user-guides/application-connection/README.md) show the screens. The full procedure is in [installation and first start](docs/user-guides/INSTALLATION_AND_FIRST_START.md).

### Common problems

If no nodes appear, check power, range, protocol and whether Android is still connected. An empty scan can't tell you why a node is missing. A node already in use may stop advertising.

The node's BLE PIN and the M5's SPP PIN are different. For a timeout or disconnect, check the PDA-to-M5 link first, then node readiness. DEV / Status / RAW can show where it stopped; repeatedly pressing Connect makes that harder to follow.

Home-Wi-Fi and TCP settings are under Expert. A118/A119 can configure the M5's upstream Wi-Fi, but the node must also provide a reachable TCP API. Follow the [TCP setup guide](docs/user-guides/BRIDGE_TCP_SETUP.md).

### Network security for Expert routes

Use `WiFi>Bridge>TCP` and `BT>Bridge>TCP` only on an isolated network with enforced firewall rules. Allow the intended M5-to-node TCP connection, normally the node IP on port 4403, and block access to other trusted devices. A separate SSID or a VLAN name alone doesn't provide that isolation.

Wi-Fi-enabled routes still have unauthenticated command/data interfaces, no application TLS and a changeable TCP target. Expert mode only reveals settings in the UI. A119 switches Wi-Fi off in `BT>Bridge>BLE`; it doesn't fix these limits in the other modes. See [affected routes and network requirements](docs/user-guides/BRIDGE_TCP_SETUP.md#security-scope-and-isolated-network-requirement).

## Preview

### On the PDA

| Choose a protocol | Browse channels | Read messages |
| :---: | :---: | :---: |
| [<img src="docs/screenshots/current/images/Screen_20261010_195805_000018-bordered.png" width="220" alt="MeshCore and Meshtastic startup screen">](docs/screenshots/current/images/Screen_20261010_195805_000018-bordered.png) | [<img src="docs/screenshots/current/images/Screen_20261010_195839_000022-bordered.png" width="220" alt="Demo channel list">](docs/screenshots/current/images/Screen_20261010_195839_000022-bordered.png) | [<img src="docs/screenshots/current/images/Screen_20261010_195901_000023-bordered.png" width="220" alt="Demo conversation on Public">](docs/screenshots/current/images/Screen_20261010_195901_000023-bordered.png) |

These [A87 screenshots](docs/screenshots/current/README.md) show the startup screen and two views with demo data. Later versions may look different.

### M5 Wi-Fi setup in A118 and A119

<img src="docs/screenshots/a118-preview/m5-wifi.png" alt="A118 M5 Wi-Fi dialog rendered on desktop with sample networks" width="300">

This window is part of the PDA app in A118/A119, not a separate PC utility. To open it: **Meshtastic -> CON -> Expert mode -> WiFi>Bridge>TCP or BT>Bridge>TCP -> Set M5 home Wi-Fi...**. Disconnect the app data session first. The button is hidden for BLE routes and in the MeshCore profile. It configures the M5's upstream Wi-Fi, not the PDA's Wi-Fi. See the [step-by-step setup](docs/user-guides/BRIDGE_TCP_SETUP.md#2-configure-m5-home-wi-fi-in-a118).

The image is a desktop preview with sample networks, not a PDA capture or a real scan. [Preview details and menu path](docs/screenshots/a118-preview/README.md).

## Help and documentation

For chat behavior, read [channels and private messages](docs/user-guides/CHANNELS_AND_CHAT.md). Meshtastic channels and MeshCore Room servers work differently. The [contact-import guide](docs/user-guides/CONTACT_IMPORT.md) covers pasted text, ScanWedge, image files and the optional camera path; A118/A119 don't need the Honeywell SDK.

The [documentation index](docs/README.md) links the other guides. [Changes](CHANGELOG.md) and [open work](TODO.md) track development.

When reporting an [issue](https://github.com/Iron-panda666/MeshPDA-CE/issues), include the version, PDA model, protocol and route. Remove credentials, identities, locations and message contents from shared logs.

## License

Original project code uses GPL-3.0-only. Dependencies keep their own licenses, including Apache-2.0 for ZXing.Net and LGPL for Arduino-ESP32. Read [LICENSE](LICENSE), [third-party notices](THIRD_PARTY_NOTICES.md) and the [remaining review items](LICENSE_STATUS.md).

The license review isn't finished. Meshtastic source provenance, historical Honeywell-linked A116 binaries and applicable distribution/relink obligations remain open. The current SDK-free build contains no Honeywell DLL/reference; its ZXing CF DLL matches the recorded official release.
