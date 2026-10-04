# MeshCore channels and delivery: current state and next work

Reviewed 2026-10-04. This is a research/work plan, not an implementation claim.

B86 update: real free-slot channel Add/readback, advertised capacity and explicit Reload are now implemented; see [B86 notes](B86_CHANNELS_ROOMS.md) and the [user guide](../user-guides/CHANNELS_AND_CHAT.md). #19/#20 stay open for hardware acceptance. The historical observations and delivery investigation below remain separate from that implementation.

## Channels configured through Android

The PDA already requests node channel slots using GetChannel `0x1F` and parses ChannelInfo `0x12`: slot index, name and key. A77 preserves actual slot indices for TX/RX; a hashtag prefix alone does not select a channel. CAN Add currently saves a local shortcut and never sends SetChannel. [#19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19) tracks real configuration; [#20](https://github.com/Iron-panda666/MeshPDA-CE/issues/20) tracks reliable Android-to-PDA reload, capacity discovery and CAN/MSG refresh.

Workaround: configure the node in Android, disconnect Android, reconnect PDA and reload initial channel slots. Verify renamed/removed/added slots without replacing keys or importing private identity backups. Full handoff validation remains pending. Channel TX uses the configured numeric slot and key on the node; M5 forwards the companion payload unchanged. Path-hash mode is a node setting, not an extra key in each PDA text command.

## What each indication proves

| Indication | Evidence |
|---|---|
| ResponseOk / accepted send | Node accepted a companion command; not proof of RF receipt |
| M5 TX/RX or accepted frame | Bridge transport activity; not proof of PDA display or peer delivery |
| Android "Heard N repeats" | Sender heard repeated copies of its channel packet; not a read receipt or recipient ACK |
| Fresh pong from another radio | Another sender's response was received/decoded; stronger end-to-end evidence |

Upstream describes the overheard-repeat feature in [MeshCore #623](https://github.com/meshcore-dev/MeshCore/issues/623). [#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21) requires checking actual firmware/client correlation and deduplication before adding bounded PDA UI state. Handle 1/2/3-byte path hashes and ambiguous repeater identity; do not count every RF log as a confirmation.

## Missing Public/#test replies

Android on the same node received agoranode's pong to a #test ping; its screenshot showed two overheard repeats and a 3-hop/3-byte reply. Oct4 afternoon joint COM3/COM5 capture records five fresh decoded/enqueued/dequeued channel messages. The SD PDA DEV log records corresponding Public/#test receives and ends with131 parsed frames/12 channel messages/0 invalid. This confirms fresh reception through the BT/B80 route at the parser; visible UI and a controlled ping/pong reply still need confirmation. [#22](https://github.com/Iron-panda666/MeshPDA-CE/issues/22) owns the remaining investigation. Encoded multi-byte path lengths also need normalization in the displayed hop metadata (some logs currently show counts above64).

Compare a controlled, approved message with one companion owner: channel configuration -> node inbox waiting `0x83` -> fetch -> decoded channel `0x08`/`0x11` -> M5 forwarding/drop counters -> PDA parsing -> correct chat. Empty inbox `0x0A` and raw RF log `0x88` are not decoded incoming chat. Do not consume inbox messages with a competing Android/USB client. Keep raw payloads, configuration exports and identity/channel keys local.

References: [companion protocol](https://github.com/meshcore-dev/MeshCore/blob/main/docs/companion_protocol.md), [radio command handling](https://github.com/meshcore-dev/MeshCore/blob/main/examples/companion_radio/MyMesh.cpp). Upstream documentation is a comparison reference, not proof of the exact installed node firmware.
