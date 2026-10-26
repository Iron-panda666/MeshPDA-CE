# MeshPDA-CE

![MeshPDA-CE — Classic handhelds. Modern mesh.](docs/branding/field-amber-banner.png)

<p align="center">
  <a href="#current-version"><img src="docs/branding/badge-working.svg" alt="Device-accepted reference A116" width="108"></a>
  <a href="#requirements"><img src="docs/branding/badge-platform.svg" alt="Windows Mobile 5/6 and CE" width="229"></a>
  <a href="#requirements"><img src="docs/branding/badge-bridge.svg" alt="M5StickC PLUS2" width="166"></a>
  <a href="#license"><img src="docs/branding/badge-license.svg" alt="Original code GPL-3.0-only" width="168"></a>
</p>

**[Project](#project) · [Current version](#current-version) · [Downloads](#downloads) · [Installation](#installation) · [Preview](#preview) · [Help](#help-and-documentation) · [License](#license)**

## Project

Use a Windows Mobile / CE handheld for MeshCore or Meshtastic messages, contacts and offline maps. An M5StickC PLUS2 links the PDA's Wi-Fi or Classic Bluetooth to the mesh node. Each protocol keeps its own data and connection profile.

The normal BLE connection needs a PDA, M5 and a configured node. A PC is used for downloads/first flashing, not as a permanent helper.

## Current version

**A119 is the latest evaluation candidate.** It includes A118 and turns Wi-Fi fully off in **BT>Bridge>BLE**, restoring it when another route is selected, without reboot. [Radio behavior and checks](docs/development/A119_WIFI_RADIO.md).

**A118 features retained:** It combines the A117 fixes with clearer connection setup, M5 home-Wi-Fi configuration and a Meshtastic chat-channel picker. Both protocols start on the connection page. It also includes SDK-free contact import and safer local storage.

**A116 remains the last device-accepted pair.** A118 builds for the real Compact Framework and passes synthetic checks; PDA/M5/RF, camera/ScanWedge and CAB acceptance remain pending. [Exact scope and verification](docs/development/A118_CONNECTION_SETUP.md).

## Downloads

The [download catalog](ReleasePackages/README.md) contains paired **A119** and **A118 candidates** plus the **A116 reference**, with checksums and license-status notes. Sign in with access to this private repository. Protected BT A74 and Wi-Fi A76/A77 rollback baselines are listed separately. Ordinary older packages are retired from the current tree after verified backup; Git history remains available.

## Requirements

- Windows Mobile 5/6 or compatible CE handheld with **.NET Compact Framework 3.5**. Each model/OS needs verification. Targets include HP iPAQ hx4700 and Honeywell Dolphin 6110.
- **M5StickC PLUS2** with matching Unified firmware.
- MeshCore or Meshtastic node, initialized in its Android companion. Custom Dual node firmware is optional.
- Optional offline map tiles, prepared separately. No maps or personal records are included.

## Installation

### 1. Prepare the node in Android

Use the matching MeshCore/Meshtastic Android app. Set name, radio/region, channels/keys, privacy choices and BLE PIN; verify it works. **Disconnect Android before connecting the PDA.** Backgrounding Android may leave BLE occupied. Configure there again when needed, with the other client disconnected.

### 2. Download the app and install M5 firmware

Choose the ZIP from [ReleasePackages](ReleasePackages/README.md). Keep EXE, decoder DLL, notices and supplied folders together. Preserve maps, settings, contacts, history and backups when updating; evaluate A119 in a separate folder.

Follow [M5 first flash / update](docs/user-guides/M5_FIRMWARE_INSTALL.md). PlatformIO is the supported build/upload procedure; Arduino IDE is not a validated substitute for the pinned dependencies and patches. The supplied BIN is an **application at 0x10000**, not a complete image for blank hardware. Preserve NVS/bonds. Mode changes need no reflash.

Copy portable files to the PDA's card. The CAB is an optional alternative with separate pending installer acceptance. Run one app copy. Prepare [offline maps](docs/user-guides/OFFLINE_MAPS.md) if wanted; follow [Geofabrik → QGIS → PDA tiles](docs/user-guides/GEOFABRIK_TO_XYZ.md) for vector downloads, exact export steps, zoom/detail recommendations and map attribution.

### 3. Set up the PDA connection

For **BT>Bridge>BLE**, pair M5's Serial Port service in Windows Mobile and assign an outgoing PDA COM port. Follow the [illustrated guide and PDF](docs/user-guides/bluetooth-serial-port/README.md). The PC USB COM number is unrelated.

For **WiFi>Bridge>BLE**, join M5's AP using [bridge setup](docs/user-guides/BRIDGE_SETUP.md). Choose the same route on M5 and PDA.

### 4. First connection

Start the app and select the protocol. A118 opens **CON** for both; in A116 open CON manually if needed. Select the matching route/COM or bridge IP, scan BLE nodes, select the node and enter its current BLE PIN. Press **BLE Conn once**, then wait for synchronization and PDA/LINK/NODE readiness.

Use the [illustrated app guide and PDF](docs/user-guides/application-connection/README.md) and [complete installation steps](docs/user-guides/INSTALLATION_AND_FIRST_START.md).

### Common problems

- **No nodes:** check power, range, protocol and Android disconnection. Empty results cannot prove another client is connected; an occupied node may stop advertising.
- **Authentication:** use the node BLE PIN; M5's SPP PIN is separate.
- **Timeout / disconnect:** check PDA-to-M5 first, then node readiness. Read DEV / Status / RAW rather than repeatedly pressing Connect.
- **Home WLAN / TCP:** these are Expert routes. A118 can scan/configure M5's home Wi-Fi; the node must offer a reachable TCP API. [Both TCP procedures](docs/user-guides/BRIDGE_TCP_SETUP.md).

### Network security for Expert routes

**Do not use `WiFi>Bridge>TCP` or `BT>Bridge>TCP` on an unsegmented home, office or shared LAN. Use a dedicated VLAN/isolated network with enforced firewall rules instead.** Permit only the intended M5-to-node TCP connection (normally the node IP on port 4403); deny access to other trusted devices. A separate SSID or VLAN name alone is not isolation.

A118 has unauthenticated network command/data interfaces, no application TLS and a changeable TCP target. Expert mode is a UI setting, not access control. VLAN isolation limits exposure; it does not fix the firmware or protect traffic inside that segment. [Affected modes and setup requirements](docs/user-guides/BRIDGE_TCP_SETUP.md#security-scope-and-isolated-network-requirement).

## Preview

<img src="docs/screenshots/a118-preview/m5-wifi.png" alt="A118 M5 Wi-Fi dialog, desktop preview with synthetic data" width="300">

Actual A118 dialog rendered on desktop with synthetic networks. This is not a current PDA screenshot or device acceptance. The obsolete generated hx4700 gallery is removed. [Preview provenance](docs/screenshots/a118-preview/README.md).

## Help and documentation

- [Channels and private messages](docs/user-guides/CHANNELS_AND_CHAT.md): Meshtastic channels and MeshCore Room servers are different concepts.
- [Contact import](docs/user-guides/CONTACT_IMPORT.md): text/clipboard, ScanWedge, file and optional camera; no Honeywell SDK in A118.
- [All current guides](docs/README.md), [history](CHANGELOG.md) and [open work](TODO.md).
- Report version, device, protocol and route in [Issues](https://github.com/Iron-panda666/MeshPDA-CE/issues). Remove credentials, identities, locations and messages from shared logs.

## License

Original project code: **GPL-3.0-only**. Dependencies retain their licenses, including Apache-2.0 ZXing.Net and LGPL Arduino-ESP32. See [LICENSE](LICENSE), [notices](THIRD_PARTY_NOTICES.md) and [license/provenance status](LICENSE_STATUS.md).

No legal-clearance claim is made. Meshtastic source provenance, historical Honeywell-linked A116 binaries and applicable distribution/relink obligations remain open. A118 contains no Honeywell DLL/reference; its ZXing CF bytes match the recorded official upstream release.
