> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B93: Meshtastic channel management

Date: 2026-10-07. B93 is an internal source candidate based on the local B92 work.

## Scope

- Add, edit and remove Meshtastic channels from the PDA's CAN/Channels page.
- Generate or enter Meshtastic PSKs on the PDA.
- Reuse the existing cryptographically secure random generator used for MeshCore private-channel keys.
- Keep MeshCore hashtag/private channel behavior and MeshCore Room behavior separate from Meshtastic slot management.
- Do not change M5 firmware or MeshCore protocol behavior.

## Channel editor

The editor offers no encryption, the default/simple-key choices, AES-128 and AES-256. AES keys can be generated locally or entered as hexadecimal. The generated key is shown so the user can enter the same PSK on every participating radio. The PDA clears its editor copy after the operation and does not save PSKs in its channel metadata store or write them to DEV/raw logs.

Names are limited to 11 UTF-8 bytes, matching the Meshtastic `ChannelSettings.name` limit of fewer than 12 bytes. The special empty primary-channel name can be preserved when editing slot 0. New channels must have a non-empty name.

Meshtastic uses channel slots. Slot 0 is normally PRIMARY and controls the radio frequency; enabled secondary slots share that frequency and supply their own channel encryption. Add chooses the first empty slot from 1 through 7. Delete is limited to SECONDARY slots. Editing PRIMARY requires a confirmation that warns the user that the channel is used by the radio.

## Authenticated write and readback

1. Read the target slot using `get_channel_request`.
2. Use the `session_passkey` returned by the node for the admin `set_channel` command.
3. Send begin-edit, set-channel and commit-edit commands. Editing starts from the node's current settings protobuf so unrelated settings such as position privacy, uplink/downlink and mute state are retained. A changed channel identity gets a new random `ChannelSettings.id`.
4. Request the same slot again. Report success only when the returned role/name/PSK match the requested result. For deletion, confirm the returned role is DISABLED.

The new/updated PSK and session passkey are transient in-memory values. Channel settings in the PDA protocol store contain only name, role and key length. App logs include the channel slot/status but never PSK bytes or hex.

## MeshCore key compatibility

MeshCore private channels use a random 16-byte secret; the existing generator now calls the same shared random-byte helper. MeshCore hashtags still derive their 16-byte key from the exact hashtag using SHA-256. These are distinct protocol rules: a MeshCore hashtag is not a Meshtastic channel name or slot. See the [MeshCore companion protocol](https://github.com/meshcore-dev/MeshCore/blob/main/docs/companion_protocol.md) and [Meshtastic channel protobuf](https://github.com/meshtastic/protobufs/blob/master/meshtastic/channel.proto).

## Validation boundary

- The PDA Release build compiled with the legacy .NET Compact Framework 3.5 / VS2008-compatible toolchain.
- No automated test suite was run.
- Physical verification remains pending: add/read back a secondary slot, edit its name and PSK, reject a full channel table safely, delete a secondary slot, preserve slot 0, and verify both other-node reception and MeshCore regression on PDA hardware.
- B93 is source-only. No product package, release, tag, SD-card write or M5 flash is part of this candidate.
