# Current handoff

Start with [current status](docs/development/CURRENT_STATUS.md) and [downloads](ReleasePackages/README.md). A119 contains A118 and the full local A117 changes. Its new M5 behavior is Wi-Fi shutdown in BT>Bridge>BLE, with runtime restoration in the other modes. [The A119 test record](docs/development/A119_WIFI_RADIO.md) includes the M5 and SD checks; a complete current PDA-to-node run is still needed. A116 remains the last confirmed working pair.

Next, check both protocol connection paths and reconnect, then one private text with peer reception, ACK and duplicate observation. Local storage/restart and the shared UI checks can follow. Wi-Fi setup needs both command transports tested; camera/ScanWedge and CAB installation also remain open. See [TODO](TODO.md) for the issues.

Keep local work, card data and protected BT A74 / Wi-Fi A76/A77 milestones safe. Never package user settings, credentials, maps or logs. The native feature PRs remain open for review and device testing.

For TCP routes, use an isolated network with enforced firewall restrictions. The remaining unauthenticated control and configurable-target limits are described in [TCP setup](docs/user-guides/BRIDGE_TCP_SETUP.md#security-scope-and-isolated-network-requirement). Expert mode and a separate SSID don't provide access control. A119's BT_BLE radio shutdown doesn't harden the other modes.

The [Geofabrik/QGIS guide](docs/user-guides/GEOFABRIK_TO_XYZ.md) covers 256 px XYZ tiles, zoom/storage choices and the external rendering workflow. No tiles are bundled. Optional map-credit UI is #76; the dataset-free viewer doesn't acquire a mandatory OSM licence panel simply from the tutorial. Closed #2 is a historical record, not proof of a shipped Map Prep GUI.

[Vita/PSP](docs/development/VITA_PSP_WEB_PROPOSAL.md) is a design proposal. Its implementation and Palm integration are deferred. [Older handoff notes](docs/archive/HANDOFF_HISTORY.md) retain the evidence from earlier builds.
