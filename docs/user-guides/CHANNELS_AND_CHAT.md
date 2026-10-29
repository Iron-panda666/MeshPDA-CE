# Channels and chat

MeshCore Rooms and Meshtastic channels share some screen space, but they do different jobs. This page separates them and explains where to select a conversation. Check the version headings: A116 and A118/A119 don't choose outgoing Meshtastic channels in the same way.

## Meshtastic in A118

Meshtastic has **Channels**, **Contacts** (private recipient) and read-only **Events**. These are not MeshCore Room servers. Tap the MSG channel title to select an enabled channel freshly synchronized from the node. Broadcasts use that channel; selection doesn't rewrite node configuration. A118 retains channel identity in new history; older unclassified history stays in Events without guessing a channel.

Contacts requires an explicit recipient. Switching to Channels clears a stale private target. Events can't send. A116 and the QR-only candidate still send on primary channel 0. Actual selected-channel reception must be checked with a second node.


A116 is the current device-accepted reference. Its MeshCore channel/Room and Meshtastic channel-management features retain separate device/feature acceptance. In A116, Meshtastic chat sends on primary index 0; selecting another CAN row manages that channel but doesn't select it for outgoing chat (#70).

## Meshtastic channel slots

Meshtastic channels are radio slots, not MeshCore hashtag channels or Room servers. A single-radio node normally uses slot 0 as PRIMARY to set the radio frequency. SECONDARY slots use that same frequency and provide additional encryption channels. The radio preset is configured separately.

1. Select Meshtastic in the app, connect and wait for channel synchronization. CAN is the compact Channels page.
2. Press **Sync** to reread the node's current channel configuration, including changes made in Android.
3. Press **Add** to create a named SECONDARY channel in the first available slot from 1 through 7. Slot 0 isn't used for Add.
4. Choose no encryption, the default/simple key, AES-128 or AES-256. For AES, use **Generate** or enter the shared PSK as hexadecimal. Record/share the key with every participating node before saving; MeshPDA-CE doesn't retain it in its channel cache.
5. Select a configured slot and press **Edit** to change its name or PSK. Other channel settings are preserved. Editing PRIMARY asks for an extra confirmation because it changes the radio's primary channel configuration.
6. **Del** removes a SECONDARY slot after confirmation. PRIMARY can't be deleted. The app rereads the slot and reports success only when node readback matches.

Channel names can contain 1-11 UTF-8 bytes; the existing blank PRIMARY name can be preserved when editing that slot. No encryption, the public default key and simple-key variants are compatibility choices. The short built-in keys are minimally secure; use a generated AES key for a private channel. Every participating node must use the same PSK.

Meshtastic channel editing is included in A116; the full add/edit/delete/readback matrix still needs physical acceptance on the target PDA/radio. It doesn't change the M5 firmware. See [B93 implementation notes](../development/B93_MESHTASTIC_CHANNELS.md) and the [Meshtastic channel protobuf](https://github.com/meshtastic/protobufs/blob/master/meshtastic/channel.proto).

## MeshCore channels

MeshCore hashtag channels derive their 16-byte key from the exact hashtag name. A MeshCore private channel uses a shared 16-byte random secret. Its **Generate key** button uses the PDA's cryptographic random generator; users must copy/share the key with the other participants. The PDA doesn't save the secret to its channel cache. The protocols' channel formats and keys are not interchangeable.

## Add a real node channel

1. Connect and wait for node information/channel sync. CAN is the compact Channels page.
2. CAN > Add > Hashtag (#): enter the exact name including `#`, e.g. `#test`. Its standard key derives automatically; spelling/case matters.
3. Alternatively choose Private key: enter a name without `#` and paste **32 hexadecimal characters** (16 shared bytes). This isn't a BLE PIN or Room password. Generate key creates a random key for a new private channel; copy/share it securely with other participants **before pressing Add**. Matching names alone are insufficient.
4. Press Add and wait for **Channel added and verified on node** or the already-existing result. The app checks free storage, protects Public/existing slots, writes one slot and reads it back. A conflict/full store causes an error without overwrite.
5. After a timeout/disconnect, Reload and check the node before trying again. Addition sends no RF text/advert. The PDA doesn't save/export the shared key.

CAN > Reload rereads current node channels, including ones configured in Android. Disconnect Android before using PDA. Forget removes a local shortcut only; it doesn't erase a configured node slot. Such a slot returns on Reload.

## Room servers

A Room is a server contact with a public key, login password and access policy. It doesn't use a hashtag/private channel slot.

1. MSG > Rooms > title picker or SET -> Rooms/BBS selects a stored/synced Room server. CONT can also open it.
2. Join opens a masked password editor. Blank uses the server's existing ACL/guest policy; access isn't guaranteed. Join adds this one server contact to the node only if missing and verifies it before login. Existing contacts are preserved.
3. **Sent - waiting for server login** isn't successful login. Wait for **Joined - read/write** or **Joined - read only**. Wrong password/no response can take up to 60 seconds to time out. Read-only keeps Send disabled.
4. Incoming posts show the author, or its prefix if unknown. Posts/failures stay in this Room. Title picker or on-screen/hardware Left/Right switches Rooms with separate unread counts/drafts/scroll state.
5. Leave blocks new posts and stops the node's local Room connection. It doesn't revoke the server ACL; access expires independently. Already queued posts are not recalled. After disconnect/reconnect, Join manually again.

The password is never saved. Joined records the last confirmed login, not continuous server availability. Periodic keepalive uses only a known direct route; rejoin if a path change/server expiry stops reception.

## Keyboard and delivery states

Editors open the Windows Mobile keyboard. Hotovo hides it; Enter/Esc within a field also hides it and focuses Hotovo. Fields scroll and action buttons stay above SIP in portrait/landscape; physical QVGA/VGA acceptance is pending.

- QUEUED: waiting for the app command queue.
- SENT: the node accepted a send command.
- Direct/Room ACK: matching remote packet acceptance, not every subscriber's read receipt.
- Joined: a server login-success response with permissions.
- Overheard repeater feedback is separate and isn't implemented yet.

## Open and switch a channel

1. Connect to your MeshCore node and wait for its configured channels to load.
2. In CAN, tap a channel row to open its conversation in MSG.
3. MSG > Channels (CAN on a narrow tab) shows the current channel and position, e.g. `#praha 3/7 v`.
4. Use the on-screen `<` / `>` buttons, or hardware Left / Right, to cycle channels in node-slot order. The ends wrap around.
5. Tap the channel title for a scrollable picker. Entries include the node slot and unread message count, e.g. `#test [2] (3)`. Select an entry and press Open or hardware Enter. Cancel/Esc keeps the current chat.

The picker and arrows include only configured slots actually read from the connected node. Empty slots and saved `not on node` shortcuts are excluded. CAN still shows saved shortcuts; opening one doesn't create a node channel. Use Add to configure it, then wait for verified readback.

## Drafts, scrolling and contacts

Each visited conversation retains its own draft and scroll offset while this application session runs. Return to #test, #praha or a contact to continue where you left off. Drafts are held in RAM; they are not saved across Exit/restart. Existing chat history is shared and filtered rather than duplicated.

In Contacts, the same arrows switch open private conversations. Returning to Contacts restores the last selected recipient. Background incoming DMs do not silently switch the current recipient; the existing explicit automatic-open setting still applies. The `x` button appears for a selected private conversation and closes that chat without deleting the contact or node channel. Rooms remain separate.

Up/Down and PageUp/PageDown scroll history; Home/End jump within it. Keys retain text-editing behavior while an editor is focused. Enter opens the channel picker only when the message editor isn't focused. The B84 native keyboard/Hotovo behavior remains available.

Only the viewed channel is marked read; other channel counts remain. Switching a view doesn't disconnect, reconnect, rescan or send a command to the node, and reception continues for its configured channels.

Use the current A116 PDA/M5 reference pair; consult the package catalog for candidate differences. Standard supported MeshCore nodes do not require custom Dual firmware. Physical QVGA/VGA and landscape UI acceptance is recorded separately.
