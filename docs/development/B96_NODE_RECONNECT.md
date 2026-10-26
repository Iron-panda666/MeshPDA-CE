> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B96: MeshCore node recovery through M5

Date: 2026-10-11. Internal development candidate; A87 remains the working milestone. Tracks [issue #26](https://github.com/Iron-panda666/MeshPDA-CE/issues/26).

## Reproduced failure

With PDA B95 and Heltec Dual `1.17.1-dual+254df8`, powering off only Heltec left PDA showing ON. After power-on M5 showed BLE FOUND, but USB observer reported neither a physical nor authenticated BLE connection at 85 seconds uptime. Finding an advertisement is not a successful connection.

## Ownership and states

M5 owns MeshCore BLE recovery on both WiFi>Bridge>BLE and BT>Bridge>BLE. It retains the selected address, address type and protocol. Retry delays are 3, 5, 10 and then 30 seconds after each failed attempt, with no overall deadline. Each attempt first performs a three-second asynchronous scan; an absent node does not cause a blocking direct-connect call. Only the pinned peer may reconnect. A found peer must pass GATT preparation, authentication and the existing AppStart probe.

PDA owns recovery of its connection to M5. It displays WAIT while the node is absent, regardless of how long charging takes. ON requires its own fresh AppStart reply after M5 recovery. Explicit BLE disconnect reports OFF; transport loss or an expired M5 heartbeat reports OFF and starts the existing PDA transport recovery. Chat and stored contacts remain. Interrupted outgoing writes are not replayed; delivery of an in-flight chat command is marked UNKNOWN and queued unsent chat is NOT SENT.

Manual BLE disconnect, changing the selected target, switching protocol or switching M5 route cancels the previous BLE retry intent. Recovery is armed by an explicit BLECONNECT, including an initial failed attempt for a known target. Meshtastic retains its existing transport/recovery behavior.

## Local status protocol

Only MeshCore data tunnels emit a local ten-byte payload, using the existing `>` + uint16 little-endian length framing:

`F0 50 4D 42 01 state epoch[4]`

The ASCII signature is PMB; schema is 1. State is 0=OFF, 1=WAIT, 2=bridge verified node. Epoch is uint32 little-endian and increments after loss of an established node link or a changed identity. M5 sends immediately on state changes/new PDA output and every three seconds. The PDA processes this namespace before Companion response matching; heartbeats cannot ACK writes or extend command deadlines. A changed epoch triggers a fresh handshake even if WAIT was missed. An already partially transmitted frame finishes before WAIT to preserve framing.

After 45 seconds without a bridge heartbeat, the PDA closes and reopens its own transport. This watchdog is enabled only after a valid PMB heartbeat, preserving compatibility with older bridges and independent USB/BLE proxies. Both new PDA and M5 builds are required for the new WAIT/recovery behavior; updating only PDA cannot fix older M5 reconnect behavior.

`PMB STATUS` adds `node_state` and `node_epoch`. No keys, radio presets, names or node firmware are changed.

## Validation

- Release PDA build (MSBuild 3.5) and unified M5 `m5stickc_plus2_bt_bridge` compilation passed on 2026-10-11.
- `tools/check_bridge_node_state.cs` passed against the actual heartbeat state class and stream parser: lost/recovered node, missed WAIT, explicit OFF, full-width epoch, malformed schema/state, heartbeat deadline, tick rollover and fragmented packets.
- The PDA source also fixes an existing camera-only build error: the shared decoded-QR handler was incorrectly inside the Honeywell SDK conditional. This build does not include the optional Honeywell SDK when unavailable on the build PC.
- Physical acceptance is pending. This change does not stage to SD or flash M5.

Repeat the power-loss test on both normal routes: connect, power off Heltec for at least 60 seconds, verify WAIT without losing chat/contacts, power on, and verify automatic ON plus fresh node data without tapping Connect. Also test absence longer than two minutes, loss of M5 itself, manual disconnect, target/protocol changes, and return while a chat send is pending. Confirm Meshtastic remains unchanged. Close issue #26 only after physical acceptance.
