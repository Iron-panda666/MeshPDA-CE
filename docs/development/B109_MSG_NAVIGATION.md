> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B109 MSG history navigation

PDA **03-B109 / 0.3.109.0** retains **M5 B100**, B108 SET/local cleanup and B107 startup choice. Implements [MSG scrolling #46](https://github.com/Iron-panda666/MeshPDA-CE/issues/46).

## Source findings and behavior

The focused editable-text guard ran before chat navigation and captured even an empty chat input with a closed keyboard. HW Up/Down now reach history outside the editor or when that input is empty and its keyboard is closed. A focused nonempty draft or an open keyboard keeps normal caret keys. Tapping/dragging history leaves the editor without clearing its draft. PageUp/PageDown and Home/End retain their history meaning; Left/Right retain conversation selection.

Previously pointer dragging was restricted to a MeshCore sender hit. The common MC/MT history area now supports dragging anywhere in its body and dragging the right-hand thumb. Rail taps page, body taps retain the existing up/down behavior. Motion beyond six pixels cancels sender hold; an unmoved MeshCore sender long press retains its contact actions and cannot become a page tap on release. Channel/page changes cancel the gesture.

MSG remains bottom-relative: Up moves toward older messages and dragging the rail thumb upward increases that offset. Shared production math clamps short/empty histories and pointer overshoot, with long intermediates for large extents.

Each scrolled conversation stores one message identity and relative pixel offset alongside its draft. Matching incoming messages preserve that identity's reading position; an unscrolled view still follows the newest traffic. Hidden views resolve their anchor when reopened; unrelated filtered traffic is excluded. Save uses the old anchor rather than measuring it through a newly selected filter. RAM trimming removes references to evicted anchors and clamps to retained history. No history copies or SD format changes; delivery/ACK meaning and existing protocol filtering remain unchanged.

Explicit CRLF/LF/CR and blank lines contribute to both painted rows and scroll height through the same wrapper. Long tokens remain wrapped and UTF-16 pictograms are kept together at ordinary wrap boundaries.

## Verification, 2026-10-12

- Genuine CF Release with the device-owned Honeywell scan assembly passes.
- `tools/check_chat_navigation.cs` tests production focus policy, thumb direction/endpoints/overshoot/overflow/empty history, explicit and blank lines, long tokens, pictogram boundaries, matching RX, live-follow, older trim, evicted anchor and independent filtered view restoration.
- Both Storage Card2 EXEs read back as SHA256 `8888849B073CA928A2FB9EE315CD94CE4B7EAAAED86DD3FA8017BDBFD12D5F4C`. B108 rollback is retained in `_archive-before-B109-20261012`. Native bootstrap records chooser ready and APP start.
- Interactive MC/MT keyboard/touch/long-press/editor/RX acceptance remains #46. No messages were sent and no real history/contact cleanup was automated.
- M5 B100, COM4, maps, settings, favorites and chat storage remain unchanged. No package, CAB, tag or Release.
