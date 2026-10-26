> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B104 SET keyboard selection

PDA **03-B104 / 0.3.104.0** retains **M5 B100**. Tracks [#39](https://github.com/Iron-panda666/MeshPDA-CE/issues/39).

Previously each Up/Down movement expanded a section and laid out its settings. B104 stores selection independently from expansion. Up/Left selects the previous available header; Down/Right selects the next. Arrow navigation changes the highlight and scrolls the header into view only when necessary, without changing the open section or rebuilding SET.

Enter opens the selected section. Pressing Enter again on an already open section leaves it open. A stylus tap retains the existing open/close toggle and selects that header. Protocol-hidden sections are skipped. Text editing and focused setting controls retain their native keyboard behavior; arrows in a combo box continue to change its value.

Logical header positions are cached during the existing layout pass, independently of the current scroll offset. Selection survives ordinary page changes; switching protocol replaces an unavailable selection with the first available section. No settings persistence format, DEV navigation, contact-loading batch size or bridge/radio behavior changes.

## Evidence, 2026-10-12

- Genuine Compact Framework Release with the device-owned Honeywell decoding assembly passes.
- Both Honeywell Storage Card2 EXEs were staged and read back with matching SHA256; B103 rollback copies retained. Native bootstrap reaches **APP start B104**.
- Interactive hardware-arrow, Enter and stylus acceptance is pending. Full MC/MT, Light/Dark, QVGA/VGA and focused-field checks remain in #39; compilation and startup alone do not prove those interactions.
- M5 remains B100; COM4, maps, settings, history and dependencies are preserved. Banner/palette proposals remain unimplemented. No package, CAB, tag or GitHub Release.
