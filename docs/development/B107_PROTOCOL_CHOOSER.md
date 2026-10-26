> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B107 startup protocol choice

PDA **03-B107 / 0.3.107.0** retains **M5 B100** and the approved B106 Field Amber/README work. Tracks [#43](https://github.com/Iron-panda666/MeshPDA-CE/issues/43).

## Regression and cause

After normally closing B106 with SET → EXIT APPLICATION, saved Amber was restored on the next launch but the MeshCore/Meshtastic chooser disappeared. `InitializeAppPreferences` updates screen combo selections. Their `ScreenSettingChanged` handler did not guard the restore phase and invoked `ShowPanel`, which hides the chooser. This could affect other saved nondefault screen options as well. It is unrelated to a forced kill or damaged preferences.

B106 native verification recorded startup/theme restoration but missed the lost chooser; that scope did not establish correct startup navigation.

## Fix

Screen callbacks return during `appPreferencesLoading`; the completed snapshot still applies screen colors/mode once after restoration. Genuine screen-option changes retain the current chooser when it is visible. After all startup preferences/PINs load, the constructor explicitly presents the protocol chooser and logs that it is waiting for the user's choice. Protocol selection remains explicit, without changing saved route/theme values.

No preferences are erased or migrated. Field Amber and its accepted lighter RAW remain; CONTACT retains 24-row slices and existing SET/DEV input behavior. M5 B100, COM4, maps/data/history and dependency files are unchanged.

## Evidence, 2026-10-12

- Genuine CF Release with the device-owned Honeywell scan assembly passes.
- Both Storage Card2 EXEs read back with SHA256 **BE3ED7995CA5362C5E3D064B5CD4465077134D2FD8D0A99597AAFF4860F8974A**; B106 rollback retained.
- Native B107 bootstrap records **APP protocol chooser ready; waiting for user choice** after saved settings load, then APP start. Subsequent capture shows MeshCore CONTACT restoring progressively. The user confirms the chooser returned, selecting a protocol works, and the app works again. This establishes current Honeywell startup/selection acceptance; wider both-choice, screen-option and lifecycle edges remain #43.
- No ZIP, CAB, tag or GitHub Release. Full theme/LCD/protocol/lifecycle edge checks remain separate.
