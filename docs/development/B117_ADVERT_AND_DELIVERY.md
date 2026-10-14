# B117: optional advert and private-message delivery

2026-10-14 — **local development candidate**, PDA `03-B117` / `0.3.117.0`, M5 metadata `B117`. A116 remains the user-confirmed working pair on main and the devices. No B117 deployment, downloadable product package, tag or GitHub Release is authorized by this work. Version documentation may be shared separately; implementation and binaries remain local.

## Optional MeshCore advert after synchronization

SET → MY ADVERT adds **After sync: Off (default), Zero Hop, Flood**. The preference is protocol-specific and does not change the node's own advert/location policy. This option is MeshCore-only; Meshtastic's periodic node information is a different feature.

- Require the current node identity, successful contact snapshot, all requested channel slots and completed clock synchronization. Failed essential identity/contact/channel/time commands suppress the attempt; optional battery/statistics failures do not count as essential synchronization failures.
- Consume one opportunity per companion session before queueing. Duplicate callbacks or an uncertain outcome cannot replay it. Changing the preference after synchronization does not trigger a surprise send in that session.
- Apply a ten-minute cooldown per node using its saved manual/automatic request history and an in-process monotonic guard. A future saved timestamp also blocks automatic sending after a clock correction.
- Save cooldown history before an automatic request; a storage failure blocks that send. Keep the existing manual Zero Hop/Flood action and node-acceptance history.
- Queue the standard companion self-advert command after other initial work. A successful local response means accepted by the node; remote reception is not inferred.

## Meshtastic private-message states

| Status | Meaning |
|---|---|
| `SENDING` | Attempting one transport submission. |
| `SENT` | The local transport write returned; RF delivery is unconfirmed. |
| `QUEUED` | A matching node queue status reports success. |
| `LOCAL ACK` | A matching success originated at our local node; not recipient delivery. |
| `DELIVERED` | A matching routing success is reported from the addressed peer to our local node in the current session. |
| `NO ACK` | Five minutes elapsed without an accepted peer receipt. A late same-session receipt remains eligible. |
| `QUEUE ERROR …` / `ERROR …` | Correlated local queue or routing failure. |
| `UNKNOWN` | Submission or session ended with an uncertain outcome; no automatic replay. |
| `UNCONFIRMED` | Restored legacy private `OK`, which was not a correlated receipt. |

Private text requests routing ACK without requesting an application response. Public/channel text does not claim private-recipient delivery. Main MSG, contact send, explicit test and the existing optional Pong responder all use the same submission/correlation path. This work does not enable that responder by default.

MeshCore already has hash-correlated private receipts in A116. Its existing behaviour is retained; [official protocol evidence](ACK_PROTOCOL_EVIDENCE.md) explains the MC and MT distinctions.

## Compatibility and bounded state

Use C# and **.NET Compact Framework 3.5**, with the PocketPC project target and existing checked stores. Retain the rollback-compatible chat format: persist status text, never restore a live ACK token. Delivery tracking is attached to the existing bounded chat history; no unbounded global packet table is added.

M5 operational code is unchanged; only its requested paired development label advances. No node firmware change, bond reset, RF command, storage-card write or COM-port operation is part of this candidate preparation.

The README now names Windows Mobile / Pocket PC as the target. Generic standalone Windows CE remains unverified even if Compact Framework is available.

## Local evidence and remaining acceptance

The focused production-code suite reports **34 synthetic checks**: fixed32 request correlation versus varint queue ID, peer/local/foreign success, relaying errors, malformed routing variants, late ACK, monotonic timeout/rollover, session stop/history restore, text flags, protocol preferences and advert cooldown/session guards. Existing regression suites and isolated genuine generic/Honeywell CF builds were also run. These are desktop/build checks, not PDA or RF acceptance. Automatic advert's storage-failure path is source-reviewed and still needs device fault acceptance.

The unified M5 build succeeds: RAM 66,352 / 327,680 bytes, flash 1,846,921 / 3,145,728 bytes. Isolated outputs remain in ignored `tmp/` and `.pio/`; the stable A116 PDA output is retained.

Before promoting or deploying B117, explicitly validate:

1. MC default Off produces no advert; opt-in Zero Hop/Flood occurs once after successful initial sync. Failed sync, repeated callbacks, reconnect cooldown, changed identity and failed history storage do not cause duplicate sends.
2. MC existing Direct/Flood private ACK, late/missing ACK and overheard channel observations remain distinct.
3. MT real private peer exchange yields queue/local/peer states correctly. Exercise error, lost ACK, late ACK, disconnect, restored history and broadcast without claiming reading.
4. Repeat normal BT>Bridge>BLE and WiFi>Bridge>BLE checks on the PDA/M5; verify settings, incoming traffic and the other protocol remain intact.

Track this matrix in the [B117 validation milestone](https://github.com/Iron-panda666/MeshPDA-CE/milestone/1). An issue closed by the maintainer is not a substitute for recorded device evidence.
