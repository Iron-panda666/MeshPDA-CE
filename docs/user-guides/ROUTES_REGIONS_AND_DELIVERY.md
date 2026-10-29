# Routes, regions and delivery (B114)

Use this page when choosing a path for a message or reading its delivery status. SENT, DELIVERED and NO ACK each mean something specific. Two green ticks still aren't proof that someone has put down their coffee and read the message.

## Private-message confirmation

In MeshCore MSG, the message shows its actual **Direct** or **Flood** radio mode after the node's `RESP_SENT` reply. **SENT** means local node acceptance. **DELIVERED**, green with two ticks, requires a recipient ACK matched to this message's hash. It doesn't mean the person has read it. A private message sent as Flood can also receive an ACK. **NO ACK** means the reported waiting interval elapsed without confirmation; it doesn't prove non-delivery. A late matched ACK can still upgrade the message to DELIVERED. Channel heard-repeat observations are not recipient delivery receipts.

Old messages retain their recorded status; unknown historical radio modes are not guessed. Receipt hashes are cleared when restoring history or changing sessions, so a new session's ACK can't confirm an unrelated restored message. These changes do not add Meshtastic read receipts: MT routing/ACK support remains separate from MC's companion protocol.

## Route / Region in a chat

Open a contact in MSG and press **Route / Region**:

- **Auto:** use the companion's current contact path; an unknown path sends Flood.
- **Flood:** set the selected contact to the unknown-path sentinel before each explicit send, even if the node learned a path after the previous send.
- **Direct (learned route):** require a known node path; refuse to send if it is unknown.
- **Manual repeaters:** choose identified repeater contacts in order. Add from the list or the geographical overview of their stored positions. A map tap appends a repeater; tapping it again removes it. Remove selected hop in the list to revise the order. Zero hops means Direct without repeaters.

Select 1B/2B/3B hop hashes as supported by the companion. The app rejects duplicated/ambiguous hashes among known repeaters and oversized routes. Full public keys identify selections; labels and geographical proximity alone do not select a route. Map positions are a selection aid, not proof that a radio link exists; repeaters without coordinates remain available in the list. The overview uses stored positions and isn't the tiled offline map.

**Save** stores the preference on the PDA, scoped by the local companion identity and peer key. It doesn't transmit a message. When you press **Send**, the app reads the node's full contact. Flood/manual changes preserve its key, flags/favourite, name, advert and GPS, and verify a complete readback before sending. Failure stops the message as NOT SENT. Auto uses the current node path, which can include a previously applied manual route. No automatic route fallback or radio retransmission is performed by these new preparation steps.

Route/config operations are serialized; another Send during preparation asks you to wait. A disconnected session discards pending preparation rather than replaying it after reconnect. Review UNKNOWN outcomes before retrying.

## MeshCore Flood regions

Private chats and channel chats can each select:

- Empty / **Default:** inherit the node's default Flood scope.
- **Unscoped** (`*`): explicitly omit a scope, requiring companion API v12+.
- An exact public **#region** name: derive its transport key and scope Flood packets to repeaters configured for that region.

Previously saved names appear in the region dropdown. Names are defined by the local mesh, not by PDA language, GPS or a government-country list. A misspelling selects a different scope. This app currently manages public hashtag regions; private transport keys and repeater region access-control trees are outside this companion screen.

The scope command needs companion API v8+. A per-chat scope override is applied immediately before Send and reset to the node default after local acceptance/error. The next send always reasserts its chosen scope. The companion has one global override, so do not concurrently use another companion client. Scope is applied to Flood traffic; it doesn't constrain a Direct path.

In **SET -> NETWORK / REGIONS -> Radio / Flood regions**, read or explicitly change the persistent node default Flood region. Writes require an accepted command and matching readback. Changing the node default affects every chat that uses Default.

Official background: [MeshCore region filtering](https://blog.meshcore.io/2026/01/20/region-filtering), [companion protocol](https://github.com/meshcore-dev/MeshCore/blob/main/docs/companion_protocol.md).

## Radio region / parameters

For MeshCore, open the same SET network screen, **Read current radio**, then select a preset or enter frequency MHz, bandwidth kHz, spreading factor and coding rate. Press **Apply radio settings** to confirm the change; the app checks the radio readback. Client-repeat, path-hash mode, TX power, BLE PIN, keys and other settings are retained. Preset network hash-size recommendations do not automatically change the current hash mode.

The offline suggested presets were fetched on 2026-10-13 from the [official MeshCore config API](https://api.meshcore.nz/api/v1/config), including Czech Republic (Narrow). Presets are community suggestions; use the configuration agreed by the mesh you want to join and the appropriate radio hardware. The PDA never contacts this API at runtime and never changes radio settings from the system region or coordinates. See [official preset documentation](https://docs.meshcore.io/radio_presets/).

For Meshtastic, the existing **SET -> NODE** region and modem preset controls remain the applicable configuration. MeshCore Flood scopes and manually specified repeater paths do not transfer to MT's routing model.

## Storage and validation

MC route/scope preferences use the checked protocol store `routes.tsv` with its previous snapshot. Actual message modes use a separate `chat-radio-routes.tsv` sidecar; the existing 16-field history stays compatible with older candidates. These files remain in the configured protocol data directory; deployment must preserve them, maps, favourites, history and credentials.

Production route/scope/radio checks and genuine Compact Framework builds are separate from physical PDA/RF acceptance. Track [delivery #55](https://github.com/Iron-panda666/MeshPDA-CE/issues/55), [routes #56](https://github.com/Iron-panda666/MeshPDA-CE/issues/56) and [regions #57](https://github.com/Iron-panda666/MeshPDA-CE/issues/57). No test message, advert or radio change is sent automatically by the build checks.
