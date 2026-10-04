# Clock and messaging in A82

## Clock

Set the PDA's date, time and timezone correctly before connecting. After a verified MeshCore connection the app reads node UTC, sends native PDA UTC, then reads it back. SET > CLOCK / UTC shows success, mismatch, timeout or refusal. `Sync node` repeats this sequence.

`SNTP PDA` makes one explicit Internet time query and corrects PDA UTC. The default server is editable. The M5 access point normally has no Internet connection. No automatic Internet polling is performed.

Incoming bubbles retain the sender's timestamp; if absent, they use PDA receipt time. Our outgoing and local error bubbles use PDA local time, and outgoing protocol timestamps use PDA UTC without a stale node offset. Chats retain arrival order. Other people's correct timestamps are not rewritten, and old incorrect timestamps are not retroactively repaired.

M5 BM8563 stores a checked copy of PDA UTC as a backup; it never independently sets node time. A readable RTC does not prove its accuracy. A standard MeshCore node needs no custom firmware for the time commands and may refuse backwards time. Its firmware controls GPS priority; the optional private node modification prioritizes fresh GPS and otherwise accepts PDA UTC with the upstream backwards-time guard.

## Chat scrolling

In MSG use Up/Down, PageUp/PageDown or Home/End, or the touch paging scrollbar. Arrow keys keep their editing behavior when a nonempty message input is focused.

## Direct messages and stored contacts

Select a contact in MSG > Contacts. `Add to node` queries the full public key, adds only an absent contact and verifies it by reading back the same key. It transfers one selected contact, not the entire PDA list. It preserves existing node entries and starts a new transferred contact with a flood route instead of another node's cached route.

A direct-send bubble appears immediately with QUEUED status. Errors remain in that recipient's chat. A matching direct ACK is correlated by the returned message hash. No RF message is automatically resent after contact transfer.

Configured channels are read from the node; CAN Add still creates only a local shortcut. Configure actual channels in Android, disconnect Android, then reconnect PDA. Bridge command acceptance and a SENT label alone do not establish that another radio received the message. Overheard retransmission counts and controlled ping/pong validation remain separate work.

For installation use the [paired package](../../ReleasePackages/README.md) and [bridge guide](BRIDGE_SETUP.md). Implementation evidence belongs in [clock notes](../development/B82_CLOCK.md), [chat/contact notes](../development/B81_CHAT_CONTACT.md) and [MTU notes](../development/MESHCORE_BLE_MTU.md).
