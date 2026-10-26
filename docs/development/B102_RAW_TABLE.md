> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B102 single-line RAW table and stable scrollbars

PDA **03-B102 / 0.3.102.0** retains **M5 B100**. Implements accepted [#36](https://github.com/Iron-panda666/MeshPDA-CE/issues/36) and the scrollbar-flicker follow-up in [#35](https://github.com/Iron-panda666/MeshPDA-CE/issues/35). PDA-only development candidate; no bridge/radio change.

## RAW view

Each retained RAW record occupies one unwrapped line. A dedicated horizontal scrollbar beneath the RAW block reveals the complete line; it does not move headings, Events or other diagnostics horizontally. The width comes from native font measurement, not character-count guesses. The last 25 redacted records remain available. Embedded diagnostic newlines flatten to ` / ` in the table only; existing SD logs retain their original content and redaction.

A small reusable bitmap clips each line to the RAW card, so long records cannot draw over neighbouring content or the main scrollbar. Light alternates white and light gray (`240,242,245`); Dark alternates the existing panel color and a dark stripe (`32,40,50`). Text keeps the theme's foreground color. Events and other diagnostic paragraphs retain wrapping. Closing releases the line buffer.

## Scrollbar behavior

B101 repeatedly assigned native scrollbar bounds, ranges, page/step values and z-order during dirty layout. CE can repaint these even when unchanged. B102 assigns each property only when its value changes, and sets z-order during construction. The main scrollbar therefore receives no needless range updates from ordinary status refreshes. Actual growth, resize and changing maximum RAW width still update the affected range.

The RAW bar moves with its own block as the user scrolls DEV. Its horizontal offset is retained and clamped if the widest retained record drops out. Main scrolling keeps the existing visible-block anchor. Clicking a synchronization progress track is no longer treated as a notice-dismiss action; only painted buttons participate in action hit testing.

## Verification

Genuine CF Release builds with the device-owned Honeywell scan assembly. Both Storage Card2 EXEs have verified SHA256 read-back; B101 binaries are retained in `_archive-before-B102-20261012`. Native Honeywell startup reaches APP start and periodic telemetry. Maps, settings, contacts, history and dependencies remain intact; M5 B100 and COM4 are untouched.

Actual 240x320 Honeywell capture confirms unwrapped clipped records, alternating Light stripes and the local horizontal bar beneath RAW, without horizontal overflow into the rest of DEV. Full-line horizontal access, idle scrollbar stability, both themes, VGA and live MC/MT updates retain acceptance in #36/#35. Source/build checks alone do not establish complete absence of flicker. No release package, tag, CAB or GitHub Release is created.
