> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B112 inline emoji message composer

PDA **03-B112 / 0.3.112.0**, unchanged M5 **B100**. Implements
[#50](https://github.com/Iron-panda666/MeshPDA-CE/issues/50), related to #47/#46.

The user asks to render the selected emoji inside the text-entry field instead
of B111's native missing-glyph squares. Replace the visible composer presentation
with a buffered surface, not the Unicode draft or transport format.

## One editing model

The existing native TextBox remains clipped offscreen and focusable for SIP/HW
input and clipboard shortcuts. Its Text/SelectionStart/SelectionLength remain
the authoritative draft/caret/selection used by Send and conversation state.
The buffered visible field draws text, known emoji PNGs, selection, border and
caret. No ASCII aliases, duplicate draft or wire conversion is introduced.

Core ChatComposer uses complete emoji/variation/skin/UTF-16/CRLF boundaries for
insertion, selected-range replacement, arrows and deletion. ComposerLayout maps
the original UTF-16 offsets to measured token positions shared by painting and
stylus/HW hit testing; the active selection end stays visible through wrapping.
SIP/HW KeyPress and fallback keyboard edit the same model; native control input
paths still trigger TextChanged. Existing outside-editor history keys remain.

Remove the separate PNG preview row; retain the 36-icon picker and lazy images.
A single resize-reused bitmap prevents erase/repaint flicker. Poll caret/selection
only during focused chat editing, blink at about 480ms, and dispose the timer,
bitmap and drawing regions. Font changes invalidate measured positions.

## Validation and limits

Production `tools/check_chat_composer.cs` checks all catalog emoji deletion and
wire preservation, selection replacement, invalid native surrogate boundaries,
modifier/CRLF editing, variable-width wrapping, caret/hit agreement, empty/end
boundaries and explicit/trailing lines. The existing `tools/check_b110.ps1` runner
also runs this suite plus prior feature/admin/navigation/preferences/health
checks and genuine generic/device-owned-Honeywell Compact Framework builds.

Native inline text+emoji, SIP/HW/fallback typing, selection, middle-of-text
insertion, deletion, long draft scrolling and MC/MT/VGA need separate physical
acceptance. B111's accepted picker layout is retained evidence, not proof of the
new editor. Unknown or complex ZWJ emoji remain outside the catalog. No remote
test text/advert is sent automatically; maps, keys, favorites and history remain.

The composer suite passes 96 assertions, alongside 159 feature and 31 production
admin assertions and prior navigation/preferences/bridge-health checks. Both
generic and device-owned Honeywell builds pass. Assembly is 0.3.112.0 with CF
mscorlib 3.5 and 36 embedded pictograms. README links/anchors/layouts are checked
separately from native editing.

## Storage Card2

Candidate SHA256 is
`058B170551482F55D5B5812A05D7D4615801788491FADC83A4DB9F41A9984FA3`.
Retain both B111 executables and their metadata in
`_archive-before-B112-20261013`; preserve SDK/ZXing, maps and private stores.
M5 is not flashed and COM4 is unchanged. No CAB/ZIP/tag/Release is produced.

Both installed copies are read back during staging against this hash. Fresh
native bootstrap confirms 0.3.112.0/CLR 3.5.9198.0, chooser ready and APP start;
the QVGA launch capture shows the protocol selector. Native editing acceptance
is still separate. Prior B111 EXEs are archived, with the rest of the SD retained.
