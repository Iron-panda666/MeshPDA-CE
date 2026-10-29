# Bridge development status

A119 is the current test pair and A116 remains the last confirmed working pair. Start with [current status](../docs/development/CURRENT_STATUS.md), the [A119 tests](../docs/development/A119_WIFI_RADIO.md) or [TCP/Wi-Fi setup](../docs/user-guides/BRIDGE_TCP_SETUP.md).

The M5 radio-switching checks passed. Still needed: real SPP session/reconnect behavior, Wi-Fi setup over both command transports, cancellation/association, BLE authentication and failure messages, peer message reception and ACK. Preserve NVS/bonds and the protected A74/A76/A77 milestones; send RF test traffic only as a deliberate user action.

[Earlier bridge notes](../docs/archive/BRIDGE_BACKLOG_HISTORY.md) keep their original version scope.
