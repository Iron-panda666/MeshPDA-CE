> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B111 compact emoji picker

PDA **03-B111 / 0.3.111.0**, paired with unchanged M5 **B100**.
Follows [#47](https://github.com/Iron-panda666/MeshPDA-CE/issues/47).

## Native B110 feedback, 2026-10-13

The user confirms emoji rendering is good, advert is confirmed/OK and scrolling
works on Honeywell Dolphin 6110. Record these positive results for B110 without
inferring every mode, history-restart or Android round-trip check. The user asks
to remove each emoji caption, use the space for additional icons, and reports
two squares in the native composer after inserting one emoji.

The catalog inserts the selected Unicode token once. A supplementary emoji has
two UTF-16 units; this native font may draw two missing-glyph squares. Independent
checks verify the surrogate pair is one Unicode scalar and four UTF-8 bytes.
No extra text/second emoji is inserted. Preserve actual Unicode in the native
editor, wire text and storage; the existing PNG preview supplies its appearance.
No ASCII aliases, surrogate removal or custom editor replacement is introduced.

## Change

- Remove cell captions; center each pictogram horizontally and vertically, up
  to 32px within its cell, with room around the icon.
- Use six columns on 240px QVGA and up to eight on landscape/larger widths.
  Painting, touch hit testing and HW movement use the same column calculation.
- Add Happy, Sweat smile, Heart eyes, ROFL, Tongue, Sleep, Angry, Eyes, Thanks,
  Rocket, Satellite and Wrench. Existing 24 choices retain their wire identities.
- Embed 36 original 128px PNGs, downloaded without editing from the same pinned
  [Noto revision/Apache attribution](../../ThirdParty/NotoEmoji/README.md).
  Lazy decode/cache/disposal and draft/caret/selection behavior remain.

## Validation

The existing reproducible `tools/check_b110.ps1` also checks the expanded catalog:
159 feature assertions, 31 production position-transaction assertions and prior
navigation/preferences/bridge-health checks pass. Generic and device-owned
Honeywell builds use genuine Compact Framework references. B111 icon sizing and
native QVGA/VGA/HW layout require a separate device check; B110 positive feedback
is not B111 layout acceptance. No remote test message or advert is automated.

Metadata inspection confirms assembly 0.3.111.0, CF mscorlib 3.5 and all 36 emoji
resources. README links/anchors/images and 1120/736/360/320px layouts pass.

## Storage Card2

Both EXEs are staged and read back against SHA256
`A88D3C2FCB0D7FD8EFF60742D4E059982DD7F42ADC52700B486FB49EBD4103EF`.
Previous B110 EXEs/metadata are retained in `_archive-before-B111-20261013`.
Settings, history, favorites, maps, node keys and SDK/ZXing files are retained.
Noto attribution beside the installation records 36 original assets. M5 firmware
is not flashed; no CAB/ZIP/tag/Release is produced.

## Native B111 checkpoint

Fresh bootstrap confirms 0.3.111.0 on CLR 3.5.9198.0, chooser ready and APP start.
After the user opened the picker, a private dock capture shows all 36 icons in
six rows/columns, centered without captions or clipping, with Cancel below.
This confirms the Honeywell QVGA layout. HW/caret interaction, VGA/landscape and
bidirectional MC/MT exchange remain separate; the capture sends nothing on air.
Implementation source is `4c985a4956e53a20ec4e18b5ad9fd819036d90fa`.
