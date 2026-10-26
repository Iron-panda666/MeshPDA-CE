> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B88 — development candidate

Date: 2026-10-05. Base: A87, commit `63a0a29`.

PDA and unified M5 identify as **B88**. Physical acceptance is pending.
The user subsequently authorized publication and SD/M5/Heltec deployment.
Deployment evidence is recorded separately from compilation. A87 and the protected A74/A76/A77 baselines remain
the rollback references. B-series builds must not be advertised as stable.

## Intended workflow

1. Exit the PDA app and prepare the other node.
2. Start the app and select MeshCore or Meshtastic.
3. Select the matching CONNECT route and node. For a Bluetooth PDA route,
   choose BT>Bridge>BLE or BT>Bridge>TCP on M5 with A first.
4. Connect. A profile change retires the preceding BLE session and pending
   frames; it does not reboot M5 or change firmware.

The app intentionally retains one protocol per launch. M5 still has one
Bluedroid host, four A-button modes and the existing B control lock. This is
not an implementation of two simultaneously active BLE host stacks.

## Meshtastic BLE changes

- `FromRadio` is read; only `FromNum` is subscribed. Notifications increment
  a sequence counter; no GATT read, UART logging or LCD work runs there.
- The unified build uses asynchronous IDF characteristic reads and confirmed
  writes. The main loop serializes them, checks ATT status and has a 10-second
  operation deadline. Failed or uncertain operations close the data session;
  radio writes are not retried automatically.
- Request MTU 517 and record the actual peer result. The pinned Bluedroid GATT
  client assembles long Read/Read Blob operations and uses Prepare/Execute
  Write for a confirmed write that exceeds MTU-3. Protobufs are not split into
  independent application writes. Actual peer support still needs a device
  check, especially at MTU 23/185/247.
- Maximum complete protobuf is 512 bytes in both directions. Stream framing
  remains `94 C3`, big-endian 16-bit length. The PDA codec and TCP limit remain
  512 bytes. Invalid outgoing lengths terminate the session.
- Eight separate 512-byte RX slots are allocated on first Meshtastic use
  (about 4 KiB, preferably PSRAM). Reserve a free slot before consuming a
  `FromRadio` read. A full queue stops further reads. Successful nonempty
  reads continue to drain until empty; a periodic empty-queue check also
  covers a missed notification. This bounds bridge memory; the node's own
  queue may still overflow under sustained traffic or a stalled client.
- One TX buffer is retained until ATT completion. Remaining SPP/TCP bytes
  stay in the transport buffer until that operation finishes.
- Per-node six-digit PIN editing and saved `MESHTASTIC|address` entries join
  the existing `MESHCORE|address` entries. The server decides whether security
  is required. The Meshtastic CCCD first tries the open case, then encrypted
  access if needed. A configured PIN is never written into diagnostic logs.
- `PMB STATUS` adds `mt_q`, `mt_notify`, `mt_read` and `mt_op`. PDA RX records
  include session ID and complete frame length, without logging keys/raw
  configuration contents.

## MeshCore boundary

MeshCore's security configuration, explicit MTU exchange, NUS subscription,
companion probe and command/write handling retain their A87 behavior. Its
176-byte command limit and existing 256-byte RX slots are not increased.
The larger outgoing stream staging buffer and lifecycle code are shared;
therefore compilation cannot establish absence of MeshCore regression.

## Meshtastic routes and lifecycle

PDA now uses the existing open paired SPP COM handle for Meshtastic binary
frames after `PMB DATA START`; reopening a different handle would lose the
control/data transition. M5 accepts DATA START for a ready TCP target as well
as a ready BLE target. BT>TCP does not consume binary bytes in its command
parser before the handshake. WiFi>TCP explicitly selects its mode/profile
and target. Target Wi-Fi credentials remain M5 configuration; this change
does not provision them or change the node firmware.

TCP bridge directions use nonblocking socket writes, retain partially written data and report a bounded
stall as a session failure. Peer loss retires the corresponding data stream;
pending bytes do not cross to another peer. Meshtastic workers own a transport
per session and UI events carry a session ID, renewed on TCP reconnect as well.
Delayed events cannot update a new session. An uncertain PDA stream write also
closes its transport without replaying the radio command.
SPP and WiFi>BLE need CONNECT again after failure to repeat their
bridge handshake. Direct TCP can still reconnect automatically.

`SENT` in the existing Meshtastic UI is not a recipient delivery receipt.
ATT confirmation means acceptance by the BLE server, not RF delivery/ACK.
Changing that UI and broader Meshtastic feature parity are separate work.

## Stored data and log folders

Both protocols retain their existing roots:

| Data | MeshCore | Meshtastic |
| --- | --- | --- |
| App data | `data/meshcore` | `data/meshtastic` |
| Backups | protocol-specific existing backup folder | protocol-specific existing backup folder |
| DEV session log | `logs/meshcore/dev-*.log` | `logs/meshtastic/dev-*.log` |

Startup diagnostics use `logs/bootstrap`; the selected log records the
bootstrap filename. Existing root DEV files, CSV chat logs, backups and maps
are retained. No existing logs are automatically moved or deleted.

- `connection.tsv`: route, host/ports, bridge/target IP, expert flag, COM and
  baud, separately for each protocol. BLE profile follows the protocol.
- `chat-history.tsv`: bounded recent conversation records including original
  displayed time, optional sender time, direction, peer, channel, Room,
  contact identity and status. Restoring does not transmit, restart ACK waits,
  increment unread counters or replay a configuration write. The current RAM
  preference limits the restored view, with a hard snapshot limit of 500.
- MeshCore contacts, hashtags and Room stores use their existing files;
  contacts are loaded only after MeshCore selection.
- Meshtastic `nodes.tsv`: up to 1024 saved identities/positions, favorites and
  observation timestamps, restored in batches of 24. Fresh node data wins.
- Meshtastic `channels.tsv`: up to eight slots of metadata only. Cached
  entries say sync is required; no PSK/session key/raw channel protobuf is
  saved here. A new configuration request clears stale channel slots and
  replaces them from the connected node. A cache is never pushed to a node.

Snapshots are written to `.new` and renamed after closing, retaining
`.previous` as the preceding complete file. A missing, oversized, unreadable
or wrong-header primary file falls back to that copy. Original daily CSV files remain
archives; they lack complete peer/channel/status identity and are not
automatically replayed into the new structured history. B88 builds a reliable
restart history from new sessions. GPS/display preferences remain shared
app preferences; this is not a full per-node radio configuration manager.

## Local build evidence and next acceptance

PDA: native RC and VS2008-compatible .NET 3.5 MSBuild Release compilation.
M5: pinned PlatformIO `m5stickc_plus2_bt_bridge` unified Bluedroid build.
Local output is staged under `tmp/local-B88` with hashes and a build record.
The offline advert queue/protocol checks pass (burst coalescing, bounded capacity,
tick wrap, error backoff, session clearing, truncated replies and full-key
collisions). Build and deployment records state which device checks were done.

Before promoting to A, physically check both MeshCore BLE routes first and
again after a Meshtastic session. Then check Meshtastic WiFi/SPP BLE scan,
fixed/custom/no-PIN security, complete configuration and RX/TX, frames above
244/256 bytes up to 512, small peer MTU, queue backpressure, disconnect and
CONNECT recovery, and both TCP routes against a TCP-enabled node. Confirm
protocol selection restores only its own data and sends no cached messages
or settings. A successful short chat message alone is insufficient evidence.

## Primary references checked

- [Meshtastic client API](https://meshtastic.org/docs/development/device/client-api/)
- [IDF 4.4.8 GATT client operation implementation](https://github.com/espressif/esp-idf/blob/v4.4.8/components/bt/host/bluedroid/stack/gatt/gatt_cl.c)
- [IDF 4.4.8 GATT client public API implementation](https://github.com/espressif/esp-idf/blob/v4.4.8/components/bt/host/bluedroid/api/esp_gattc_api.c)
- [Arduino ESP32 2.0.17 characteristic wrapper](https://github.com/espressif/arduino-esp32/blob/2.0.17/libraries/BLE/src/BLERemoteCharacteristic.cpp)
