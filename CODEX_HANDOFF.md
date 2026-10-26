# Current handoff

Start with [current status](docs/development/CURRENT_STATUS.md), [A118 evidence](docs/development/A118_CONNECTION_SETUP.md) and [downloads](ReleasePackages/README.md).

A118 includes the complete local A117 source snapshot and portable import. A116 remains the last device-accepted pair. Preserve dirty local work and protected BT A74 / Wi-Fi A76/A77 baselines. Never package card settings, credentials, maps or logs. Keep native PRs unmerged pending review and acceptance.

Scope: PDA/M5 and documentation. PSP/Vita and Palm integration are deferred. Next: both protocol startup/connection paths, Wi-Fi setup on both transports, reconnect/storage, private message/ACK/duplicates, channel reception, QVGA/VGA, camera/ScanWedge and CAB.

[Previous handoff history](docs/archive/HANDOFF_HISTORY.md) is retained as evidence.

Security: current A118 TCP routes require an isolated VLAN/network with verified firewall restrictions. See [security scope](docs/user-guides/BRIDGE_TCP_SETUP.md#security-scope-and-isolated-network-requirement). Network authentication/TLS, fixed-target enforcement and disabling unneeded services are not implemented by this documentation change. Do not treat Expert mode or a separate SSID as isolation.

Maps: [Geofabrik/QGIS steps](docs/user-guides/GEOFABRIK_TO_XYZ.md) document 256 px XYZ export, no separate system Python requirement, practical zoom/storage choices and the private synthetic QGIS verification boundary. No tiles/native code were changed. Optional user-supplied attribution support is proposed in #76, not a legal-release blocker for the dataset-free viewer; historical #2 is closed and does not prove a shipped Map Prep GUI.
