# Current status

| Version | Meaning |
|---|---|
| A119 / 0.3.119.0 | A118 plus Wi-Fi off in BT>Bridge>BLE; [radio lifecycle](A119_WIFI_RADIO.md). |
| A118 / 0.3.118.0 | Paired evaluation candidate: A117 fixes, portable import, Wi-Fi setup and chat-channel selection. |
| 0.3.116.1 | Earlier PDA-only QR candidate; no new M5 firmware. |
| A116 | Last device-accepted pair; historical binary-license reviews remain open. |

Use [downloads](../../ReleasePackages/README.md) and [first installation](../user-guides/INSTALLATION_AND_FIRST_START.md). Developers: [A118 evidence](A118_CONNECTION_SETUP.md). Older numbered notes describe their named versions, not current installation. [Earlier history](../archive/CHANGELOG_HISTORY.md) is preserved.

## Device acceptance still needed

- Both protocol connection paths; empty results, occupied BLE, authentication, timeout and disconnect. An empty scan cannot prove another client is connected.
- M5 Wi-Fi scan/cancel/save/association and Set target on SPP and Wi-Fi. AP+STA shares one radio; a home-WLAN channel change can interrupt the PDA AP connection.
- Actual selected-channel reception and one private message with ACK/duplicate observation using two nodes.
- Storage/restart, physical UI (SET, scroll, date, emoji, map), camera/ScanWedge, low-memory and CAB.

PSP/Vita web implementation and Palm are deferred. A [Vita/PSP proposal](VITA_PSP_WEB_PROPOSAL.md) is available. [Meshtastic provenance, historical Honeywell and LGPL distribution review](../../LICENSE_STATUS.md) remain open. No legal-clearance claim is made.
