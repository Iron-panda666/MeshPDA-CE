# Channels and conversations in B85

B85 is a local development candidate. Published A82 downloads remain unchanged.

## Open and switch a channel

1. Connect to your MeshCore node and wait for its configured channels to load.
2. In CAN, tap a channel row to open its conversation in MSG.
3. MSG > Channels (CAN on a narrow tab) shows the current channel and position, e.g. `#praha 3/7 v`.
4. Use the on-screen `<` / `>` buttons, or hardware Left / Right, to cycle channels in node-slot order. The ends wrap around.
5. Tap the channel title for a scrollable picker. Entries include the node slot and unread message count, e.g. `#test [2] (3)`. Select an entry and press Open or hardware Enter. Cancel/Esc keeps the current chat.

The picker and arrows include only configured slots actually read from the connected node. Empty slots and saved `not on node` shortcuts are excluded. CAN still shows saved shortcuts; opening one does not create a node channel. Configure real channels through Android for now, disconnect Android and reconnect PDA.

## Drafts, scrolling and contacts

Each visited conversation retains its own draft and scroll offset while this application session runs. Return to #test, #praha or a contact to continue where you left off. Drafts are held in RAM; they are not saved across Exit/restart. Existing chat history is shared and filtered rather than duplicated.

In Contacts, the same arrows switch open private conversations. Returning to Contacts restores the last selected recipient. Background incoming DMs do not silently switch the current recipient; the existing explicit automatic-open setting still applies. The `x` button appears for a selected private conversation and closes that chat without deleting the contact or node channel. Room remains separate; room sending is not implemented.

Up/Down and PageUp/PageDown scroll history; Home/End jump within it. Keys retain text-editing behavior while an editor is focused. Enter opens the channel picker only when the message editor is not focused. The B84 native keyboard/Hotovo behavior remains available.

Only the viewed channel is marked read; other channel counts remain. Switching a view does not disconnect, reconnect, rescan or send a command to the node, and reception continues for its configured channels.

The candidate uses matching PDA/M5 B85 identifiers. Existing B84 M5 firmware supports these app changes; the B85 M5 image changes only version metadata. Physical QVGA/VGA and landscape UI acceptance is pending.
