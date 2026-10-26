> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B110 telemetry, profiles, emoji and RF feedback

PDA **03-B110 / 0.3.110.0** retains **M5 B100**. Implements source scopes
[#45](https://github.com/Iron-panda666/MeshPDA-CE/issues/45),
[#8](https://github.com/Iron-panda666/MeshPDA-CE/issues/8),
[#9](https://github.com/Iron-panda666/MeshPDA-CE/issues/9),
[#12](https://github.com/Iron-panda666/MeshPDA-CE/issues/12),
[#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21),
[#46](https://github.com/Iron-panda666/MeshPDA-CE/issues/46),
[#47](https://github.com/Iron-panda666/MeshPDA-CE/issues/47),
[#48](https://github.com/Iron-panda666/MeshPDA-CE/issues/48) and
[#49](https://github.com/Iron-panda666/MeshPDA-CE/issues/49).

## Verified protocol inputs

- MeshCore upstream examined at `a366955cb2f67b8e6842d4f00d2b6a554dddd88a`:
  [companion implementation](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/examples/companion_radio/MyMesh.cpp),
  `src/Utils.cpp`, `src/Packet.cpp`, BaseChatMesh and LPP sensor helpers.
- Meshtastic firmware examined at `6d41e279f1f51bd59f687b9d441c1bf47b1594fc`:
  [reply correlation](https://github.com/meshtastic/firmware/blob/6d41e279f1f51bd59f687b9d441c1bf47b1594fc/src/mesh/MeshModule.cpp),
  device/environment/air/power telemetry and PositionModule. Protobuf definitions
  at `28f4f5f5c31c0323bfb86d890a1acaff15d1c4c6`.
- [Noto source/Apache 2.0 attribution](../../ThirdParty/NotoEmoji/README.md).

These source contracts do not establish compatibility with every deployed custom
firmware. Pin-specific field tests remain required; COM4 firmware was not changed.

## Telemetry and command lifecycle

MC self request is four bytes `27 00 00 00`, with local `8B`/public-key-prefix
response. Remote telemetry uses `32 + pubkey32 + 03 FA 00 00 00`, requesting
BASE|ENV through the inverse permission mask and excluding LOCATION. ResponseSent
accepts a request tag/estimated duration; `8C + reserved + tag32 + CayenneLPP`
completes only that session's request. An old/unmatched push cannot manufacture
success. LPP reads signed big-endian/scaled values, rejects truncated/unknown/
duplicate layouts atomically and retains units/channel distinctions.

The upstream companion owns one pending asynchronous request slot. While waiting
for tagged telemetry, defer other binary/status/path/login requests that would
replace it. One attempt per explicit request; queued time does not start its
deadline. Dispatch/acceptance deadlines use monotonic TickCount. Failure, timeout
and session loss are distinct; no reconnect replay. A current-node self request
does not send RF telemetry. Incoming MC peer requests are node-owned and are not
notified to Companion, so no fabricated PDA incoming event or auto-response.
Queued commands are removed on cancellation and retain their own request-object
identity; a late acknowledgement cannot attach to a subsequent request model.
After an unacknowledged command or untagged self-reply timeout, require a fresh
session before retrying. Supported bridge token/node-epoch loss invalidates the
wait even if its TCP socket remains open.

MT uses TELEMETRY_APP 67 with a typed empty telemetry message and want_response
to one node. Device/environment/air/power/local-stats are supported request types.
Firmware `MeshModule::setReplyTo` uses **Data.request_id (field 6)**; match it to
our packet ID, source node and session. Keep Data.reply_id (field 7) separately
as a compatibility fallback when request_id is absent. Do not confuse either
with routing ACK. Received telemetry fills all existing parser values; explicit
requests still work when passive telemetry display is disabled. Empty inbound
requests addressed to our node appear locally, with the node retaining response
policy. Results are local private-chat entries, not a new mesh text transmission.
Power-channel current is labeled mA, matching upstream PowerTelemetry/INA sensors;
the older A label was incorrect. Raw measurements are not multiplied or divided.

The Tele modal has measured wrapping, full list scrolling, Last RX and deliberate
Request/Close. Explicit bounds avoid CF Fill/Top overlap. Local chat entries retain
the normal bounded history format; sensor readings themselves remain live state.

## Profiles, own advert and emoji

Common app preferences load before the launch chooser; only the human's selected
protocol then restores its checked profile. Three files independently recover
closed `.new`/`.bak` snapshots. Legacy keys remain migration/rollback input and
cannot be seeded from the other protocol's newly edited controls. Save active
profile first, shared second; inactive profile bytes are untouched even on failure.
COM saves its name, supporting old index snapshots. Remote settings are never
applied by preference restoration; PIN/key stores stay separate.

CONT has My detail; MC Advert retains the existing deliberate preview/session
guard. Full-identity history records requested mode/time, latest result and last
node acceptance, never inferred remote reception or adverts from another app.
Persistence failure is reported. DEV shows the same history.

24 embedded original Noto PNGs render actual Unicode, with a touch/HW picker beside
Send and composer preview. Compare emoji UTF-16 units rather than Windows collation,
which can ignore supplementary glyphs. Preserve variation/skin text while drawing
the base icon. Surrogate-safe insertion and pixel/cluster wrapping retain the
wire text. The bounded icon/glyph/message layout caches avoid repeated full-history
character measurement. Complex ZWJ/full Unicode coverage is not claimed.

## Heard repeats and MSG extent

For accepted MC public sends, reconstruct only our own upstream v1 group payload:
timestamp/type + UTF8 sender prefix/text (160-byte shared text cap), zero padding,
AES128-ECB and HMAC-SHA256 first two bytes, with channel SHA first byte. This local
fingerprint does not replace node encryption or decrypt anybody else's traffic.
Match exact ciphertext in `0x88` logs and count distinct nonempty flood paths,
including transported flood and 1/2/3-byte hashes. Direct/zero-hop/wrong/ambiguous
packets do not count. Resolve names only for unique repeater public-key prefixes.
Bound 32 packets, 64 paths each and 15-minute observation window; keys are wiped on
session stop. Display DEV path observations plus compact MSG `R<number>`, independently
from acceptance/ACK/read status. Android-equivalent behavior remains unverified.

B109's improved scroll still missed the oldest row on the user's PDA. B110 uses
actual font line height, glyph/emoji width and both top-header and bottom-composer
overlap in the common paint/extent calculation. Twenty pixels of total padding
place the oldest sender below the real header at maximum offset. Pointer capture
keeps thumb dragging at the edge. Existing conversation anchors and RAM limits
remain; messages already evicted by the 50/150/500 history limit are not recreated.

## Position privacy and new reconnect observation

NodeDB refresh remains link-local, independent from mesh sharing; skip refresh while
an explicit telemetry request or admin operation is pending. Share Off/interval Off
sets precision zero on every active channel, disables smart broadcast and uses
int.MaxValue interval (zero would select the firmware default). GPS sampling is
independent. Read each channel, reuse its received session key, preserve raw fields,
write/commit and verify each slot before writing the merged position config. Verify
a fresh WantConfig snapshot afterward. Block interleaved config/channel writes,
wipe pending credentials on stop and report timeout/mismatch as unverified. Empty
complete protobuf module/config messages have defined zero defaults; absent complete
channel settings remain unknown. Partial updates are not automatically rolled back.

The compound `offset += ReadRawVarint(ref offset)` expression in the pre-existing
raw-field editor lost length-prefix bytes. A staged-length read fixes preservation
of nested/unknown protobuf fields, exercised by admin/key/position/channel fixtures.

2026-10-13 user reported Wi-Fi turning off while docked despite the WMDC allow-data
checkbox. Reapplying that checkbox restored Wi-Fi per the user. The existing PC
inbound TCP 5721 passthrough block remains enabled; no internet sharing was enabled.
A PDA Network Adapters capture shows the TI WLAN driver and Work configuration;
this page alone is not evidence of radio failure.
The user subsequently confirmed that the radio was on but not associated with
the M5 AP. After connecting to MeshPDA-Bridge and starting MeshCore, the user
reported that the connection worked again. This scoped result does not complete
the Wi-Fi/SPP or MC/MT regression matrix.

Separate B109 reconnect capture: Profile/Mode/Select/PIN all received no_response,
then UI incorrectly called the final timeout a PIN rejection. M5 UART confirms
fw=B100, BLE authenticated/ready and no current AP client. B110 stops preparation
at the first unverified reply, labels timeout separately from PIN-format/busy
refusal and polls DataAvailable with monotonic deadlines on CF builds that ignore
ReceiveTimeout. Existing healthy MT heartbeat uses connection state independently
from temporary admin status text. No M5/Heltec/bond/credential change was made.

## Validation and physical acceptance

- Genuine CF Release with the device-owned Honeywell decoding DLL; optional-SDK
  generic build is checked separately.
- Reproduce the focused checks/builds with `tools/check_b110.ps1`; pass
  `-HoneywellSdkPath` pointing to your own compatible decoding DLL for the Honeywell
  build. The script does not deploy or flash any device. The feature suite passes
  133 assertions and the production admin-transaction suite passes 31; navigation,
  prior preferences/locale/units and bridge-health checks also pass. The EXE metadata
  uses CF mscorlib 3.5 and contains all 24 embedded emoji resources.
- `tools/check_b110_features.cs`: production profile migration/isolation/recovery/
  locked-save failures; MC LPP/request/tag/timeouts; MT typed request/readings/
  request_id; privacy merge/auth/defaults; emoji insertion/assets/wire/wrapping;
  independent SHA/AES/HMAC fixtures and RF path dedup/bounds; bridge ack/deadlines.
- `tools/check_position_transaction.cs`: production RadioClient with a recording
  transport; sequential read/write/readback, PSK/future-field preservation,
  interleaving rejection, missing key/mismatch/timeout/disconnect/no replay.
- Extended `tools/check_chat_navigation.cs` covers oldest padding at header/font
  combinations alongside retained B109 focus/anchor/drag checks.
- Actual bidirectional telemetry, native dialogs/emoji exchange, advert/history,
  MC/MT restart isolation, oldest row, Wi-Fi/SPP reconnect and T1000-E no-RF position
  acceptance remain device checks. Build/synthetic success does not close those
  Issues. No automatic remote telemetry/text/advert or real cleanup is performed.
- M5 B100, COM4, maps, favorites and private stores are preserved. No ZIP, CAB, tag
  or GitHub Release is produced. Candidate device hashes/startup are recorded
  separately after deployment; [user controls/limits](../user-guides/TELEMETRY_PROFILES_AND_EMOJI.md).

## Storage Card2 deployment, 2026-10-13

Both executable copies are staged/read-back verified as SHA256
`7077086A6194BB337CC9CE7BEAC6C74C5110DFDA27E1487B98E75B0A40293511`.
B109 and the initial B110 candidate remain in `_archive-before-B110-20261013`.
The preceding B110 revision remains in `_archive-before-B110-20261013-r2`.
New pictograms are embedded; their Apache license/attribution are copied beside
the installation. Existing SDK/ZXing dependencies, maps, PINs and private stores
are retained. The old B109 modal remained open during the first launch attempt;
that capture is not a B110 startup result. The fresh bootstrap log confirms
0.3.110.0 on CLR 3.5.9198.0, chooser ready and APP start. The user confirmed the
chooser after normal exit/relaunch and working MeshCore Wi-Fi reconnection; a
native capture also shows ON and a contact detail. New feature-specific device
acceptance remains pending. No remote telemetry, advert or text test was automated.

Subsequent user feedback on 2026-10-13 confirms emoji rendering, advert confirmed/OK
and scrolling works on Honeywell. Wider mode/restart/RF checks remain separate.
The requested caption-free expanded picker is implemented in
[B111](B111_EMOJI_PICKER.md), preserving Unicode despite native editor squares.
