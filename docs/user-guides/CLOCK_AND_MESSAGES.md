# Clock and messaging in A82

Set the PDA clock first, then check what the node reports. Two confidently wrong clocks don't make a correct one. The rest of this page explains time synchronization and how the chat keeps your reading position.

## Clock

Set the PDA's date, time and timezone correctly before connecting. After a verified MeshCore connection the app reads node UTC, sends native PDA UTC, then reads it back. SET -> CLOCK / UTC shows success, mismatch, timeout or refusal. `Sync node` repeats this sequence.

`SNTP PDA` makes one explicit Internet time query and corrects PDA UTC. The default server is editable. The M5 access point normally has no Internet connection. No automatic Internet polling is performed.

Incoming bubbles retain the sender's timestamp; if absent, they use PDA receipt time. Our outgoing and local error bubbles use PDA local time, and outgoing protocol timestamps use PDA UTC without a stale node offset. Chats retain arrival order. Other people's correct timestamps are not rewritten, and old incorrect timestamps are not retroactively repaired.

M5 BM8563 stores a checked copy of PDA UTC as a backup; it never independently sets node time. A readable RTC doesn't prove its accuracy. A standard MeshCore node needs no custom firmware for the time commands and may refuse backwards time. Its firmware controls GPS priority; the optional private node modification prioritizes fresh GPS and otherwise accepts PDA UTC with the upstream backwards-time guard.

## Chat scrolling

In current B109 MSG, Up/Down move toward older/newer history, PageUp/PageDown move a page and Home/End reach oldest/latest. Drag the message area or the right-hand scrollbar thumb; tap the rail above/below the thumb to page. A short body tap retains up/down paging. A MeshCore sender long press still opens its contact actions.

Arrow keys retain caret editing when the message input has a draft or its keyboard is open. Tap the history to leave the editor without erasing the draft, then use HW keys. An empty input with a closed keyboard permits history keys.

Each conversation retains its draft and reading position when switched. Incoming matching messages preserve a scrolled reading position; the bottom view follows live traffic. If the RAM history limit removes the message being read, the position clamps to retained history. New outgoing messages return the current conversation to the latest bubble. Native MC/MT input acceptance remains [#46](https://github.com/Iron-panda666/MeshPDA-CE/issues/46); [implementation notes](../development/B109_MSG_NAVIGATION.md).

## Direct messages and stored contacts

Select a contact in MSG > Contacts. `Add to node` queries the full public key, adds only an absent contact and verifies it by reading back the same key. It transfers one selected contact, not the entire PDA list. It preserves existing node entries and starts a new transferred contact with a flood route instead of another node's cached route.

A direct-send bubble appears immediately with QUEUED status. Errors remain in that recipient's chat. A matching direct ACK is correlated by the returned message hash. No RF message is automatically resent after contact transfer.

Configured channels are read from the node; CAN Add still creates only a local shortcut. Configure actual channels in Android, disconnect Android, then reconnect PDA. Bridge command acceptance and a SENT label alone do not establish that another radio received the message. Overheard retransmission counts and controlled ping/pong validation remain separate work.

For installation use the [paired package](../../ReleasePackages/README.md) and [bridge guide](BRIDGE_SETUP.md). Implementation evidence belongs in [clock notes](../development/B82_CLOCK.md), [chat/contact notes](../development/B81_CHAT_CONTACT.md) and [MTU notes](../development/MESHCORE_BLE_MTU.md).
