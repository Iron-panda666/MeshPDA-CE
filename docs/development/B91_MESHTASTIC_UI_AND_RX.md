> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B91: Meshtastic UI and RX diagnostics candidate

Date: 2026-10-07. Base: local B90 work on `c7a03df`.

This is a local B-series candidate. It is not on GitHub, the SD card, or the
M5. MeshCore bridge firmware was not changed.

## Findings from the SD logs on H:

- The newest log, `dev-20261007-124516.log`, was created by PDA B90. The
  Bluetooth bridge authenticated and started the data session. Meshtastic
  configuration loaded and the session stayed connected from 12:46 to 13:03.
- The log contains 39 recognized telemetry frames and 28 `Unknown` frames.
  The saved channel statistics show zero decoded messages. It has no outgoing
  ping and no decoded text message. B90 did not log the `FromRadio` variant or
  packet port, so those unknown frames cannot be identified after the fact.
- The preceding log, `dev-20261007-122656.log`, records `TX ME -> Main: ping`
  at 12:31:13 and `Channel message sent`. This means the PDA passed the command
  to the connected radio API; it does not prove over-air delivery. The next
  two frames were logged only as `Unknown` (11 and 101 bytes), with no raw
  payload or delivery acknowledgement.
- Cached `channels.tsv` shows slot 0 as PRIMARY with the default one-byte key;
  slots 1–7 are disabled. Slot 0 has no custom channel name. The PDA's
  `Public / Primary` wording is a local display alias. A Meshtastic channel is
  a numbered slot; this is not MeshCore hashtag configuration. The radio's
  modem preset is a separate setting.

## B91 changes

- Meshtastic node rows now open the same stable, scrollable detail page used
  for MeshCore contacts. Hardware navigation moves through details and the
  Msg/Ping/Trace/Map actions without inserting variable-height rows into the
  list.
- Chat scrolling already supports the touch scrollbar and PDA Up/Down,
  PageUp/PageDown, Home/End keys; no new scroll control was needed in B91.
- Meshtastic map long-press opens a node preview and detail page. The shared
  map-cluster count is drawn centered in its marker.
- Meshtastic bottom navigation is MAP, NODE, MSG, CAN, SET.
- An unnamed primary slot 0 is shown as `Public / Primary`, without guessing
  its radio preset. The CAN detail text explains this is only a local label.
- RX logs identify the `FromRadio` variant, decoded Meshtastic port name,
  packet ID and channel index for text frames. Position and user-info packets
  are decoded and merged into the saved node record without discarding
  previously known fields.
- Screen `Fullscreen: Off` now explicitly restores a normal bordered window
  regardless of the theme. The Light-theme behavior still needs a physical
  PDA check.
- Incoming chat bubbles display PDA receipt time; remote sender time remains
  stored as supplemental message metadata.

The Meshtastic protocol uses UTF-8 for text port 1 and reply port 32,
protobufs for position port 3, node identity port 4, and telemetry port 67.
The firmware may convert compressed text port 7 to ordinary text before it
reaches the client. B91 logs port identity before deciding whether a frame is
displayable. [Meshtastic `portnums.proto`](https://github.com/meshtastic/protobufs/blob/master/meshtastic/portnums.proto)
defines these payload types.

Meshtastic discovery is not a MeshCore-style `Advert` followed by contact
import. The radio maintains its NodeDB from node information and position
packets; the configured node-info broadcast interval defaults to 900 seconds
(15 minutes). This is a default broadcast interval, not a guarantee that a
specific distant node will be heard every 15 minutes. On this single-radio
node, one channel slot is PRIMARY and selects the radio frequency; SECONDARY
slots share that frequency and provide channel-specific encryption. The H:
snapshot confirms slot 0 is PRIMARY with the default key and slots 1–7 are
disabled. See [Meshtastic `config.proto`](https://github.com/meshtastic/protobufs/blob/master/meshtastic/config.proto)
and [Meshtastic `channel.proto`](https://github.com/meshtastic/protobufs/blob/master/meshtastic/channel.proto).

## Known follow-up

CAN currently reads the node's eight channel slots and shows their roles,
keys, privacy settings, and traffic counters. Editing/adding/deleting a
channel is not exposed yet. A secure update must first request the channel
from the radio to obtain its session passkey, preserve the existing PSK unless
the user explicitly changes it, then send the authenticated set-channel
transaction and verify the radio's response. Channel-aware chat selection and
sending to slots other than the primary also need their own UI and hardware
checks. The MeshCore `#tag` and Meshtastic slot models remain separate.

Meshtastic node discovery is based on the radio's NodeDB plus received
`NODEINFO_APP` and `POSITION_APP` packets; it does not use MeshCore adverts or
the MeshCore contact-import command. The PDA can retain/display known node
records, but this does not add them to the radio's NodeDB. B91 does not expose
a radio-side "import contact" operation. A private message needs more than a
display name or node number; sending to a PDA-only cached record has not been
validated and should not be promised until tested against the target radio's
NodeDB and key material.

## Validation boundary

The B90 logs establish a stable Bluetooth data session and telemetry RX, but
not message delivery or the identity of older unknown frames. B91's added
port/variant diagnostics need a new hardware run to identify those frames and
test public chat RX/TX. The native resource compiler and VS2008-compatible
.NET Compact Framework 3.5 Release build succeeded. Physical UI and radio
acceptance remain pending; no B91 package or hardware deployment is implied.
