# Proposal: PS Vita OLED first, PSP-3004 second

Status: design/research only, 2026-10-26. No web server or fifth route is enabled in A119. Preserve the four existing PDA routes and their wire formats. Palm integration is outside this scope.

## What the node and M5 would do

Recommended first prototype:

`Vita browser -- local HTTP/Wi-Fi --> M5 web UI -- Meshtastic BLE protobuf --> node -- LoRa --> other nodes`

HTML is generated/served by M5; the node supplies protocol messages, not HTML over BLE. An ESP32 Meshtastic node can expose an HTTP interface when Wi-Fi is enabled, but that is a different connection path. Official documentation says Wi-Fi disables Bluetooth on the node, Wi-Fi client mode needs a WLAN, and its standard firmware does not provide SoftAP. A TCP relay on 4403 is a protobuf stream, not an HTTP website. An HTTP reverse proxy to a Wi-Fi node could relay its web assets, but cannot make a modern JavaScript client compatible with Vita/PSP, and must handle absolute URLs, API paths and origin behavior. Prefer a small M5-native interface for old browsers and BLE/nRF52 nodes.

The official modern Meshtastic web client targets modern browser capabilities. Do not depend on Web Bluetooth, Web Serial, modern JavaScript, service workers, or WebSockets on these consoles. Start with plain HTML forms and explicit refresh, then test optional short polling using old XMLHttpRequest. No internet or console modification should be needed for an ordinary local website, subject to actual browser/association tests.

## Existing work found

- [MagHeater/PSP-Meshtastic](https://github.com/MagHeater/PSP-Meshtastic), inspected `MeshtasticPSPV24.ino` (blob `a8ad57e87796691a4175b08257a39f5eebe28f81`, 119368 text characters). It implements `WebServer(80)` on ESP32 and Meshtastic serial framing over `Serial2` at 38400 baud, with camera/image features. It is evidence for the local-web approach, not a drop-in BLE implementation for this bridge. No explicit license grant was identified in the inspected source/header and repository listing; do not copy code until permission/license is established.
- [Author's PSP demo](https://www.reddit.com/r/meshtastic/comments/1u37lfr/meshtastic_on_psp_sending_pictures_inbuilt/) reports browser/Wi-Fi use without custom firmware, with a separate ESP32 communicating with the radio node. Treat its device claims as the author's report; our Vita/PSP has not been tested.
- [Official web client](https://meshtastic.org/docs/software/web-client/) and [node network behavior](https://meshtastic.org/docs/configuration/radio/network/).

## Memory and flash feasibility

Our M5 PLUS2 has 8 MiB physical flash and 2 MiB PSRAM. The current partition permits a 3 MiB application; physical flash capacity does not enlarge it automatically. A119's linker reports 1,853,289 bytes used of 3,145,728 (1,292,439 bytes remaining), and 66,744 bytes statically allocated RAM. These static numbers exclude Bluetooth, Wi-Fi, tasks and buffers allocated at runtime. Idle measurements on the attached M5: internal free heap about 38 KiB with Wi-Fi on, about 76 KiB off; largest block 36 KiB, PSRAM free 1.86 MiB. This leaves little internal headroom for HTTP, so feasibility is conditional on streaming/PSRAM and reducing existing internal allocations. Read the [sanitized A119 device evidence](A119_DEVICE_VERIFICATION.json) for internal free heap, largest contiguous block and PSRAM with both stacks started; idle measurements cannot certify web-plus-node load.

A small text UI appears feasible from flash capacity. RAM remains the acceptance constraint. Initial engineering budgets, not measurements: HTML/CSS 20-60 KiB stored in flash; one HTTP client; bounded request body <=1 KiB; <=32 messages with fixed maximum lengths in PSRAM; streamed HTML output and <=2 KiB internal working chunks. Do not buffer complete pages or fetch/render map tiles. Measure the actual linked delta, internal heap minimum/largest block and PSRAM under load before claiming it fits. Keep at least 32 KiB internal free heap and a 16 KiB largest block as initial test gates, then adjust from observed stack/network requirements. These gates are not proof of reliability.

## Route and protocol design

Keep `WiFi>Bridge>BLE` as a binary PDA transport. Add a separately enabled presentation/service choice, provisionally `Web>Bridge>BLE`, only after prototyping. Web HTTP on port 80 and PDA binary 4403 must never be confused. Default web mode should use AP only, without home-WLAN STA, arbitrary upstream targets or internet forwarding. Disable unused 4403/4499 services in web mode; enable maintenance only by a physical action or USB. Do not expose the existing unauthenticated command channel through HTTP.

Use a single owner of the node/BLE session: PDA or web client, never both injecting commands concurrently. Reuse the existing GATT/framing and bounded receive queues through an event/transport adapter. Add only the needed protobuf parsing/writing for own identity, nodes, channels, text messages and ACK state; no protocol redesign. Keep MeshCore as a later separate adapter with its own contact/channel semantics; no automatic claim of compatibility.

## Implementation sequence and acceptance

1. On Vita OLED, connect to an isolated M5 test AP, open a fixed local HTTP page and submit a text form. Test keyboard, back button, encoding, screen layout, reconnect and local access without internet. Vita is primary; PSP-3004 association, supported WPA/TKIP and simple-page behavior follow separately. PSP-3004 should use Wi-Fi, not an assumed Bluetooth/SPP path.
2. Prototype a read-only M5 status page behind a build-time flag. Measure linked size and heap without changing the ordinary four routes. Use flash-resident templates, bounded parsing, timeouts, no external fonts/CDN. Keep user input HTML-escaped and form values bounded.
3. Connect one Meshtastic node over BLE. Synchronize minimal state and show received text. Confirm another phone is disconnected; handle occupied node, PIN, timeout and reconnect explicitly.
4. Add explicit POST send with anti-CSRF/session token, client request ID and duplicate suppression across refresh/back/retry. Never send on GET. Confirm selected channel/recipient, ACK/no-ACK distinction, UTF-8 and one physical received message on a second node. No automatic radio test traffic.
5. Soak test web refresh/send alongside BLE bursts, scan cancellation and all four PDA modes. Record minimum heap/largest block, stack headroom and watchdog/reboot counters. Exercise multiple browser reloads, request limits, stale sessions and low-memory failures. Verify web disabled in ordinary modes and Wi-Fi still off in BT_BLE.
6. Only then select the final mode naming and package a separate candidate with exact sources/notices. Do not ship camera, image transfer or maps initially: they add memory and radio airtime costs without proving text chat.

Wi-Fi security and HTTP privacy need an explicit device-tested choice. For Vita, try WPA2-PSK/AES on an isolated AP first. PSP compatibility may require a separate legacy WPA/TKIP option; do not weaken home Wi-Fi. HTTP is unencrypted beyond the local Wi-Fi link. Use per-device credentials, a physical opt-in and no LAN bridge; document the remaining trust boundary. Existing A119 Wi-Fi-enabled modes retain their known limits.

## Evidence still missing

Actual Vita OLED and PSP-3004 browser/Wi-Fi acceptance; loaded BLE+HTTP memory/stack measurements; exact node firmware compatibility; permission to reuse the demo source; final web authentication and maintenance isolation. This proposal is not an implemented console client.
