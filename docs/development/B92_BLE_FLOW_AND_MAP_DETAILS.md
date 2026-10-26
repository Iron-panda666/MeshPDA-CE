> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B92 — unified bridge BLE actions

Date: 2026-10-07. Local development candidate based on the B91 working tree.

## Changes

- `BLE Conn` now runs the same complete connection path as the main `Connect`
  button for MeshCore and Meshtastic: configure/select the target, connect the
  M5 to the BLE node, then open the PDA data session. The intermediate
  “target ready; press Connect” dialog is removed.
- `Disconnect` stops the PDA data transport first. In `WiFi>Bridge>BLE` and
  `BT>Bridge>BLE` modes it then sends `PMB BLEDISCONNECT` over the M5 command
  transport. The UI logs the acknowledgement and warns if the M5 does not
  confirm that it dropped its BLE link to the node.
- M5 bridge firmware is unchanged. The checked source contains the
  `PMB BLEDISCONNECT` command and returns `PMB OK ble_disconnected`.
- Map long-press handling is deliberately shared across protocols. Holding on
  a node marker opens its preview; tapping **Node details** opens the same
  scrollable node detail page for Meshtastic, with node ID, role, last heard,
  hops, position, signal, battery and available telemetry. MeshCore uses this
  shared page with contact-specific fields and actions.

## Validation

- Release build: legacy .NET Compact Framework 3.5 / VS2008-compatible
  MSBuild. Physical PDA/M5 verification is still required for both BLE
  transports, including re-scan after Disconnect.
- The latest H: log inspected during this work recorded a successful
  Meshtastic BT BLE session, but no `PMB BLEDISCONNECT` command. Its header
  identifies the running app as B90, so it does not validate the B91/B92 map
  detail path or this disconnect fix.
- This candidate remains local: no Git push and no SD-card overwrite.
