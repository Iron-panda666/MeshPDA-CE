> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B115: received-message duplicate guard

The user reports two received copies in MC chat Peer A on deployed B113, and explicitly distinguishes them from a sent message plus its Echo reply. RAPI access is unavailable, so the exact packets/cause have not been captured. Source inspection found no message-level duplicate guard before chat insertion. The fix does not assert that a specific RF retry, bridge replay or inbox response caused this report.

## Identity and insertion

MC private and channel responses, including Room messages, pass the guard before chat insertion/unread handling. Fingerprints include receiving companion identity, sender prefix or channel slot, Room author, sender timestamp, text type and exact decoded Unicode content. Known channel name/key fingerprint further distinguishes reuse of a channel slot. Path/SNR and v2/v3 envelope bytes are omitted so alternate radio arrivals of one message do not add another bubble.

Identical text with a different sender timestamp, sender, author, type or channel remains a separate message. Timestamp-zero messages remain visible because the protocol supplies insufficient identity for safe text-only suppression. Outgoing messages, transport command completion, ACK handling, RF reception and Meshtastic messages are unchanged. An ignored MC inbox response still completes its request and progresses inbox draining.

## Bounds and persistence

The cache retains up to 512 receipts for 30 minutes using monotonic ticks, including rollover handling. `received-messages.tsv` in the existing MC data directory uses the protocol store's header/size checks, atomic new-file/previous-snapshot mechanism and only fingerprints/UTC receipt times. Restore accepts well-formed, recent records, rejects future/expired/malformed entries and does not send anything. No keys/text are added to public logs or Git. The receipt scope follows the actual companion identity across reconnects; another node does not inherit suppressed messages.

The existing chat history is preserved; old duplicate bubbles cannot be safely deleted without their evidence. After deployment, fresh receipts use the guard. Resuming a saved conversation is separate from deduplicating a received frame.

## Validation

`tools/check_received_messages.cs` exercises 21 production cases: alternate path/SNR, v2/v3 equivalence, legitimately repeated text, sender/author/type/channel/receiver changes, unknown timestamp, bounded cache/expiry/eviction, tick rollover and persisted receipt recovery. Genuine generic/Honeywell CF builds pass alongside the existing focused checks. Native Echo exchange and actual duplicate packet capture remain [#59](https://github.com/Iron-panda666/MeshPDA-CE/issues/59) acceptance work; B115 has not been deployed while the dock is unavailable. M5 remains B100.
