> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B116: contact reception and message details

## Behavior

- **Add to node** disappears for a private-chat contact whose full key was verified in the current node synchronization or transfer readback. A local-only contact keeps the action. Session reset clears verification; Room Join/Leave still owns the same control in Room view.
- **Last heard** uses the latest advert time, incoming private/Room message reception, or recorded telemetry reception. **Last advert** stays independent. Later synchronization and cache restore preserve the newer message/telemetry activity.
- The contact unread badge occupies a measured area on the ID row, separated from the top-row age and the expand chevron. Long IDs and metadata fit the remaining width.
- Hold a visible message bubble or its sender heading, then choose **Message details**. MeshCore retains Contact details and Private message / Room actions. Moving the stylus cancels the hold and continues scrolling.
- Details show the local message time, sender timestamp if supplied, chat kind, and available per-message radio facts. MC inbox provides packed route classification/path length, text type and v3 SNR. MT currently provides packet ID and optional RSSI/SNR. These signal values describe reception at the node's last radio hop.
- The full ordered repeater route is not supplied by these inbox frames. Contact route settings are not substituted for the received message's path. Missing fields and older history are explicitly marked unavailable; telemetry remains a separate event.

## Storage and protocol compatibility

`chat-reception.tsv` is scoped to the selected protocol and keyed to the message identity already used by the route-history sidecar. It uses checked `.new`/`.previous` snapshots. Conflicting facts sharing one local history key are omitted rather than assigned arbitrarily. The existing 16-field chat TSV stays readable by rollback builds.

The node firmware packs the path hash width into the upper two bits of the inbox path byte (`Packet::getPathHashSize/Count`). Byte `255` means non-flood; `128..191` represent 3-byte Flood paths, not negative Direct paths. Details and log route summaries decode the low six bits as the hop count. No full repeater keys or end-to-end signal values are inferred.

B115's received-message guard is retained. An identical repeated inbox frame increments the original message's bounded Inbox observations count and can fill previously absent SNR; it creates no second bubble/unread event. The first recorded route/signal is retained, and this count is not an RF heard-repeat count or delivery receipt. Existing duplicate history is preserved. The Echo screenshots show two incoming text bubbles, but fresh wire/history capture is still required to distinguish a repeated inbox record from distinct messages with different sender timestamps/types. A second identical text bubble is not a telemetry container.

## Validation and deployment

36 new production cases cover supplied/absent MC/MT signal fields, packed 1/2/3-byte paths, non-flood sentinel, signed SNR, culture-independent storage/recovery and last-heard selection. Prior receipt, feature, privacy transaction, composer, route, navigation, map, preferences and bridge-health checks pass. Both generic and Honeywell targets build against actual Compact Framework 3.5 references with 36 embedded emoji resources.

Honeywell EXE SHA256: `636D0E6B3F961ADDD542D8157B40C489ECC0BBF46539547194640CD5575EFB99`.

Native QVGA/VGA popup/badge layout, long press versus scrolling, membership changes, Room behavior and actual Echo exchange remain open in [#59](https://github.com/Iron-panda666/MeshPDA-CE/issues/59), [#60](https://github.com/Iron-panda666/MeshPDA-CE/issues/60), [#61](https://github.com/Iron-panda666/MeshPDA-CE/issues/61), [#62](https://github.com/Iron-panda666/MeshPDA-CE/issues/62).

Read-only dock attempts on 2026-10-14 returned `PDA connection unavailable` despite running WMDC services; Windows PnP did not expose a connected PDA. B116 has not been deployed. Last verified PDA is B113; M5 remains B100. No node settings, RF messages, firmware, private history, map files or card archives were changed for this candidate.
