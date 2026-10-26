> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B105 SET header identity and navigation

PDA **03-B105 / 0.3.105.0** retains **M5 B100**. Follow-up to [#39](https://github.com/Iron-panda666/MeshPDA-CE/issues/39).

The user found an extra invisible stop between CONNECTION and INFO and another between INFO and CONTACTS in B104. `AddSection` registered CLOCK / UTC and MY ADVERT (MeshCore), but the older caption whitelist used by SET layout did not recognize those two headers. Layout hid them as ordinary section children while keyboard navigation still selected them.

SET now identifies headers through the same `AddSection` registry used by navigation, independent of caption translation. CLOCK / UTC and MY ADVERT are displayed as their intended standalone sections. Navigation and selection restoration require a header to have a logical position in the completed layout cache; they cannot target a hidden/unlaid-out section. This does not use `Control.Visible`, whose value inherits a hidden parent's state on CE. MY ADVERT is available only for MeshCore.

B104's selection/expansion separation remains: arrows select, Enter opens, stylus taps toggle; focused setting fields keep their native keys. The existing display order and radio commands are retained. The separate slow first CONT-to-SET repaint report is tracked in [#40](https://github.com/Iron-panda666/MeshPDA-CE/issues/40); its cause is not yet confirmed.

## Evidence, 2026-10-12

- Genuine CF Release with device-owned Honeywell scan SDK passes.
- Both Storage Card2 EXEs staged and read back with matching SHA256; native bootstrap reaches APP start B105. B104 rollback copies retained.
- User confirms the repaired SET navigation is good on the current Honeywell/MeshCore session. Wider MT, themes/LCD and focused-control edge checks remain in #39.
- M5 remains B100; COM4, maps, settings, history and dependencies preserved. Banner/theme proposals remain unimplemented. No package, CAB, tag or GitHub Release.
