# Telemetry, protocol profiles and emoji (B110-B112)

Open Tele in a contact or node detail to inspect readings and make a request. A sensor has to exist and the other node has to allow the reply. The app won't invent a temperature just to fill an empty row. Profiles and emoji controls are covered further down.

B110 is a development candidate paired with the existing M5 B100, not a new
packaged release. These controls require their own physical acceptance on each
supported PDA/node combination.

## Telemetry requests and received readings

Open a contact/node detail in **CONT/NODE**, then **Tele**. The scrollable list
contains all received readings, units and Last RX. It doesn't invent missing
sensor values. **Request** makes one deliberate request to that contact; a
timeout, refusal or disconnect is shown separately from success.
Meshtastic's existing traceroute remains accessible through **Trace** in this dialog.

- **MeshCore:** remote requests ask for base/environment telemetry, subject to
  the peer's permissions. They do not request its location by default. My detail
  requests the connected node's own local sensor readings.
- **Meshtastic:** select Device, Environment, Air quality, Power or Local stats
  before Request. The target must implement/enable the corresponding module and
  allow the reply. Received device, environmental, power, air-quality, health,
  local/host/traffic readings remain available in the same list.
- Requests and matched replies appear as **local telemetry entries in the
  contact's private MSG conversation**. This presentation doesn't forward the
  sensor data as a new text message to the mesh.
- Only one request is outstanding. A reply must match its request identity and
  current connection. A disconnect makes the result unknown; reconnect does
  not replay a request. Passive broadcasts update readings but can't falsely
  complete a different request.

After a MeshCore command-acknowledgement or untagged self-reading timeout, reconnect
before retrying so a late old reply can't be misattributed to the next request.

When somebody requests telemetry from your node, the **node firmware** controls
its reply and permissions. MeshCore Companion doesn't notify the PDA about that
incoming request, so the app can't display it as if observed. Meshtastic requests
addressed to the connected node are shown in MSG/DEV when exposed in FromRadio.
Neither protocol enables a new PDA auto-responder. Sensor readings are live
session data; the local request/result message is retained with normal chat history.

## Shared settings and independent profiles

Each executable keeps these checked snapshots beside itself:

| File | Contents |
|---|---|
| `app-settings.ini` | Shared theme/screen, language, units, memory/logging and paths |
| `app-settings-meshcore.ini` | MC connection route/endpoints/COM/baud, conversation and position choices |
| `app-settings-meshtastic.ini` | MT connection route/endpoints/COM/baud, conversation and position choices |

At every launch the protocol chooser remains visible. The selected profile loads
after your choice. Exit normally before choosing the other protocol. Theme and
language remain shared; editing an MC endpoint can't overwrite the MT endpoint.
COM ports use their names, with compatibility for older saved numeric indices.

The first profile load migrates legacy preferences, keeping their source for
rollback. Valid `.bak` and completed `.new` snapshots recover interrupted saves;
invalid partial files are ignored. A save failure is reported. Preferences are
stored beside the portable EXE: normally the storage card, or the installed app
folder if run internally. The app doesn't reset files or silently move settings
between two executable copies. Run the same copy consistently.

Choice/check changes save immediately; typing is coalesced for 500 ms. Backgrounding
and normal close flush pending edits. Forced termination during that last debounce
can still lose the newest edit. Node/channel settings still require their explicit
apply action; restoring a profile never sends them remotely. BLE PIN storage stays
separate; channel keys and admin session keys are not written into these profiles.

## Emoji with a Windows Mobile keyboard

Press **`:)` beside Send**. Choose a pictogram with the stylus, or HW arrows and
Enter; Cancel/Escape leaves the draft intact. The chosen Unicode is inserted at
the caret or replaces the selected text. B112 draws its PNG **inside the entry
field beside your text**, rather than in a separate preview row. Tap to place
the caret before/after an emoji, or drag to select a range. HW arrows move over
an entire emoji; Backspace/Delete remove it as one visual token. SIP and the
fallback keyboard still edit the same Unicode draft, and long drafts wrap/scroll
to the caret. Closing the keyboard returns HW arrows to MSG history as before.

The B111 36-entry picker has centered pictograms without individual captions;
six columns fit QVGA and up to eight fit larger/landscape layouts. It includes
faces, heart, hands, check/cross/warning, battery, radio/map/antenna, celebration,
additional reactions, rocket, satellite and wrench. Supported incoming Unicode is also
drawn as PNG in MC and MT bubbles. Messages keep actual UTF-8, so compatible
Android clients can display the same emoji. PNG names are never sent on air.

In B110/B111 the native input font could show **two squares for one emoji**:
supplementary Unicode uses two UTF-16 units, which the old font drew separately.
B112 replaces that visible presentation with an inline pictogram, preserving
the underlying Unicode. An emoji can occupy several transport bytes, so native
character count isn't RF length. Unknown emoji/complex joined sequences remain
outside the supported catalog.

Supported variation selectors/skin modifiers stay intact in transmitted text;
skin variants use the base image on PDA. Unknown emoji and complex joined/family
sequences are outside this initial catalog. [Pictogram source/license](../../ThirdParty/NotoEmoji/README.md).

## My advert in CONT

Press **My detail / advert** at the top of CONT. Own detail shows the last requested
mode/time, last node acceptance and latest result. **Advert** opens the existing
Zero Hop/Flood explanation and deliberate choice. DEV has the same history.

History is keyed by the connected node's full identity in `my-adverts.ini`.
It survives normal restart, never triggers a send by itself and doesn't claim
to know adverts sent by another app. Node acceptance isn't proof that a peer
received an advert. Name/key/location policy still come from the connected node.

## Heard repeats

For a live MeshCore channel send, DEV Events includes **Heard repeats** and the
message footer shows `R<number>`. This is the number of distinct nonempty flood
paths overheard for that exact outgoing encrypted packet. The same path is counted
once; identifiable repeater names are shown only when their hash has one match.

It is independent from node acceptance, delivery ACK and read receipt. Zero
observations do not prove failure. Tracking is limited to 32 recent packets and
64 paths each, for 15 minutes in the current session. Unavailable keys, oversized
RF logs and identical ambiguous sends are marked unavailable. Previous-session
counts are not resumed. Android-equivalent counter acceptance remains pending.

## Local map position versus mesh sharing

On Meshtastic, these are separate choices in SET Position:

1. **GPS sampling/source** determines local node acquisition or fixed position.
2. **Show on map / Local map GPS** reads the local node database over the existing
   link. It doesn't request an RF position packet or change mesh sharing.
3. **Share position / Broadcast interval / Precision** control radio sharing only
   after the explicit Apply action and confirmation.

Sharing Off or broadcast interval Off writes **precision 0 on every active channel**,
disables smart broadcast and uses a long broadcast interval. Meshtastic's numeric
interval 0 means its firmware default, so it is never used as the sole OFF control.
GPS sampling can remain enabled. Channel and position configuration are read back;
mismatch/timeout remains unverified, with no automatic retry. Unrelated config and
channel PSK fields are preserved. A partial failure may leave some changes applied;
reload before retrying.

Changing a map center, zoom or visibility doesn't send an advert/position on either
protocol. MeshCore advert location follows the node's existing sharing policy.
Real T1000-E GPS movement with no RF position transmission still requires a device
test; configuration verification alone isn't an RF capture.
