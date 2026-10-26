> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B103 RAW navigation and buffered contact restore

PDA **03-B103 / 0.3.103.0** retains **M5 B100**. Implements accepted [#37](https://github.com/Iron-panda666/MeshPDA-CE/issues/37) and [#38](https://github.com/Iron-panda666/MeshPDA-CE/issues/38), with residual DEV-bar repaint tracked in #35. No bridge/radio change.

## Independent RAW viewport

RAW retains 25 unwrapped, redacted records and alternating theme-aware backgrounds from B102. It now has its own bounded viewport: up to six rows on small LCDs or ten on larger LCDs. The left rail scrolls RAW vertically; the bottom rail scrolls long lines horizontally. These offsets are independent of the complete DEV page on the right.

All rails use the CAN-style outline and blue thumb, painted into the same completed viewport bitmap as their content. Small LCD rails are 9 pixels wide/high; larger LCD rails are 18. Native scroll controls remain hidden bounded value models, so no separate native scrollbar window flashes. The RAW viewport uses its own reusable bitmap to clip both axes.

Tap a track above/below its thumb to move by a page; drag the thumb for continuous positioning. Pointer targets include a small extra margin on thin rails. Values clamp at both ends; a short document has no scroll travel. Hardware Up/Down move the complete DEV page by default. Tap RAW to direct Up/Down to its own records; Left/Right scroll its long lines horizontally. Tap outside RAW (including the main rail) to return vertical arrows to the page. Original Demo, ten-tap joke and reconnect-notice dismissal remain unchanged.

`DevScrollMath` shares range/thumb/drag bounds between rendering and interaction. Tests cover short documents, 25-record overflow, proportional thumb sizing, start/end reachability, negative/overshoot drags, large horizontal extents and zero travel.

## Startup CONTACT rendering

The user explicitly requested preserving small-batch startup loading. **The existing 24-row timer slices remain unchanged.** Record parsing, skipped-row/error handling and storage semantics are retained. Per-record view/count repaint is suppressed during local store restore; intermediate visible progress is coalesced at 150 ms. EOF or error still forces the final count/view update.

CONTACT now paints a complete image from a reusable bitmap and suppresses background erasure, for both protocols' shared canvas. This changes rendering, not live protocol/session logic or radio writes. Resize replaces buffers; close releases them. No larger synchronous store load was introduced.

## Evidence, 2026-10-12

- Genuine CF Release with device-owned Honeywell scan assembly passes; scroll arithmetic/drag tests pass.
- Both Storage Card2 executable paths transferred with matching read-back SHA256. B102 rollback copies retained; maps/settings/history/dependencies preserved. M5 B100 and COM4 untouched.
- Native Honeywell startup reaches APP start. Fresh MeshCore log records **519 contacts loaded, skipped 0**. Actual 240x320 capture shows separate RAW left/bottom rails, narrow main right rail, one-line stripes and correct card bounds.
- User confirms startup flicker and DEV are now acceptable. This is evidence for the current Honeywell/MC session, not complete VGA/Dark/MT/long-runtime acceptance. Keep those matrix checks and explicit HW/touch edge-case checks in #37/#38/#35.

No release package, CAB, tag or GitHub Release. Private contact stores, screenshots and session logs are not committed.
