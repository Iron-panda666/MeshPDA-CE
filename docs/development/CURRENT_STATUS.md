# Current status

A119 / 0.3.119.0 is the latest test pair. It contains the A118/A117 changes and switches Wi-Fi off in BT>Bridge>BLE. Other routes turn Wi-Fi back on without rebooting the M5. [The A119 record](A119_WIFI_RADIO.md) includes the app-only flash/readback, 13 same-boot mode changes and the SD update. Running A119 on the PDA and checking the full PDA-to-node connection still need testing.

A118 / 0.3.118.0 is the previous test pair. A116 remains the last confirmed working pair; its historical binary-license questions are still open. The older 0.3.116.1 build was a PDA-only QR candidate, not a matching firmware update.

Use [downloads](../../ReleasePackages/README.md) and [first installation](../user-guides/INSTALLATION_AND_FIRST_START.md). When building, use the source branch recorded in the package. Main's native source remains A116 while the feature PRs are open.

## Next checks

Test both protocol connections, reconnect and the failure paths: empty scan, unavailable/occupied node, PIN, timeout and disconnect. Empty discovery can't identify another client by itself. The wider CONNECT UI work in #69 is only partly done.

Run one private-message test with two nodes, recording peer reception, ACK and duplicates. For Meshtastic, also check selected-channel TX/RX and the explicit private target.

Local Clear/restart and shared UI checks remain, followed by QR camera/ScanWedge, low-memory and CAB installation. M5 Wi-Fi scan/cancel/save/association and Set target need tests over SPP and Wi-Fi; AP+STA channel changes can interrupt the PDA AP connection.

The checked-in legacy regression runner needs its source dependencies repaired (#80). TCP/LAN restrictions are tracked separately in #81 and the [TCP guide](../user-guides/BRIDGE_TCP_SETUP.md).

The [Vita/PSP design](VITA_PSP_WEB_PROPOSAL.md) is still a proposal; its implementation and Palm are deferred. [Meshtastic provenance, historical Honeywell and LGPL distribution/relink review](../../LICENSE_STATUS.md) remain open.

[Older numbered notes](../archive/CHANGELOG_HISTORY.md) describe their own versions, not the current installation. The [A118 notes](A118_CONNECTION_SETUP.md) retain its implementation and test details.
