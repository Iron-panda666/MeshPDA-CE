> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B99 Compact Framework startup compatibility

PDA **03-B99 / 0.3.99.0**, Honeywell Dolphin 6110. [Issue #33](https://github.com/Iron-panda666/MeshPDA-CE/issues/33) records the B98 startup regression. Both MC/MT share the affected bootstrap.

## Cause and fix

B98 reported missing Int64.Parse; its stack passed through AppPreferenceStore.Load and InitializeAppPreferences. The device bootstrap log stopped at load settings. The build referenced CF UI libraries but implicitly used desktop mscorlib, allowing unsupported core API overloads through compilation.

B99 sets NoStdLib and explicitly references CF 3.5 mscorlib. CompactFrameworkReferenceDirectory permits a local SDK reference override. This compile gate exposed additional existing desktop-only APIs in proxy helpers, route splitting, protocol-store UInt32 parsing and QR/camera helpers; these now use CF-compatible equivalents. Desktop environment access is optional reflection, not directly linked on CE.

Preference generations/checksums use bounded ASCII decimal/hex parsing. Snapshot format is retained. Tests reject overflow and malformed generations, parse generations above 32-bit range and save/recover after them. Existing corruption/recovery, Unicode, units and locale tests pass.

Storage Card2 is now recognized for diagnostics rather than choosing a phantom Storage Card folder in internal storage. Runtime data is not moved by this source change.

## Device evidence and staging

On 2026-10-12 both existing Storage Card2 EXE paths received read-back-verified B99, retaining B98 under `_archive-before-B99-20261012`. Build includes the device-owned Honeywell assembly; vendor binaries are not committed. RAPI launched the card-root EXE. Native log dev-20261012-032035.log reached APP start 03-B99 after loading preferences and reported actual Storage Card2 free space. This verifies the startup regression path, not all screen/scan/protocol behavior. Settings save/restart acceptance remains pending.

The user confirmed M5 B88 fully functional. Before the authorized B96 flash, its complete 8 MB flash including NVS was backed up in PC Documents/MeshPDA-Backups/2026-10-12-before-M5-B96. B88/B96 partition tables match. Upload hashes passed, and serial status reports fw=B96 with retained WIFI_BLE mode and selected MeshCore node. COM3 is M5; COM4 Heltec Dual is untouched. Full reconnect/MC/MT acceptance remains pending.

No package, release or tag is created. Source and records are pushed to the existing development PR.
