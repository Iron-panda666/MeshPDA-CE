> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B98 local preferences, language preview and distance units

PDA: **03-B98 / 0.3.98.0**. M5 remains **B96**. Both MeshCore and Meshtastic share these local settings. B98 is a development candidate, not a product release; authorized device staging is recorded below. Physical CE acceptance is pending in [#31](https://github.com/Iron-panda666/MeshPDA-CE/issues/31) and [#32](https://github.com/Iron-panda666/MeshPDA-CE/issues/32).

## Authorized device staging — 2026-10-12

At the user's request, B98 was rebuilt with the device-owned Honeywell decoding assembly and staged through RAPI to the Honeywell Dolphin 6110 at `\Storage Card2\MeshPDACE.exe` and `\Storage Card2\MeshPDA-CE\MeshPDACE.exe`. Both uploads were read back and SHA-256 compared before activation. B95 executables and obsolete installation notes/packages are retained under `\Storage Card2\_archive-before-B98-20261012`; a separate pre-update backup is in the user's PC Documents/MeshPDA-Backups directory. Maps, configuration, PINs, contacts, history, logs and vendor dependencies are preserved. Honeywell software downloader is retained. M5 was not flashed; node-recovery acceptance requires the B96 bridge firmware separately. This staging is not a release or proof of native-device acceptance.

The project accepts `/p:HoneywellSdkPath=<local assembly path>` to build against a local/device-owned assembly without committing vendor binaries. The installed vendor SDK location remains the default. Without an existing assembly, manual QR import remains available and hardware scan support is excluded.

## Persistence and background behavior

Previously position preferences and per-device BLE PINs had dedicated files, but general screen and connection preferences were not restored by a single general store. B98 adds `app-settings.ini` beside the executable, retaining those existing files.

The new store includes theme, brightness, fullscreen, display/orientation/UI scale, language and distance units; host/port and bridge IP/port/target, route, COM/baud, BLE profile, expert mode and keep-awake; map/data/backup paths, map source, memory mode, backup interval and SD/track logging; default chat/private view/unread indication and DEV telemetry; SNTP server and low-battery threshold; local position display/sharing, GPS/map/broadcast intervals, precision and fixed coordinates/altitude. It does not contain passwords, BLE PINs, channel keys, remote radio configuration or every setting elsewhere in the app. Loading preferences does not issue node writes or connect automatically.

Dropdowns and checkboxes save immediately. Text changes debounce for 500 ms. Deactivation and normal closing flush pending edits. Backgrounding preserves the existing transport behavior: the process and live session continue while Windows permits it. Sleep or a dropped link uses the existing recovery logic; minimizing is not a guarantee that the OS keeps Wi-Fi powered.

A forced termination cannot execute closing callbacks. A text edit killed within the debounce may be lost; completed saves can be restored. Saves write/close/validate a `.new` candidate, retain `.bak`, then rename. Startup validates checksums and chooses the newest valid generation among all three files. Partial or corrupt files do not replace a valid snapshot. This is interruption recovery, not a guarantee against filesystem failure or total power loss. Read failures fall back to defaults; write failure is shown in the language/units status and logged without preference contents.

## Language and region

SET adds **LANGUAGE / UNITS**. Auto reads Windows CE `GetUserDefaultUILanguage`, with managed `CurrentUICulture` fallback. English, German, Polish, Slovak and Czech can be chosen manually; unsupported system languages fall back to English. Units remain metric by default regardless of system language. OS UI language and regional formatting are different concepts; neither changes the radio region or legal frequency configuration.

**DE/PL/SK/CZ are preview translations**, currently covering common settings sections and selected actions. Dynamic diagnostic text, many dialogs, option names and protocol labels remain English. English remains the complete original UI. Full translation coverage needs a dedicated catalog migration and native-device review. Switching back to English and expanding translated settings sections retain their internal English keys.

[Microsoft's Windows CE API documentation](https://learn.microsoft.com/en-us/previous-versions/windows/embedded/ms905328(v=msdn.10)) describes the system UI language identifier.

There is no verified global country ranking for active MeshCore/Meshtastic users in this work. The official [MeshCore map announcement](https://blog.meshcore.io/2026/04/04/meshcore-map) describes its origins in UK, Australian and Slovak maps. The [Meshtastic local-groups directory](https://meshtastic.org/docs/community/local-groups/) shows communities in the US, UK, Germany, Poland, Canada and Australia, among others. These are community/map observations, not a census. EN plus DE/PL/SK/CZ is a practical first language set; the evidence does not justify claiming those are the largest markets.

## Distance units and humor

- Metric (default): m/km.
- Imperial: ft/mi; exact conversions use 0.3048 m/ft and 1609.344 m/mi.
- Nautical: nmi; 1852 m/nmi.

Contact/map distances and map scale use the selected display units. Protocol values and geometry remain metric. CSV best-distance export remains metric to avoid changing the schema. Fixed altitude input and precision thresholds explicitly remain metres; voltage, RSSI, SNR and frequency are unchanged. This is a distance preference, not complete temperature/altitude/speed localization.

A manual transition into Imperial shows one of the six [English joke translations](IMPERIAL_JOKES_EN.md) in an OK dialog, then rotates to the next joke on the next transition. The setting is saved before the dialog. Restoring Imperial at startup shows no joke. The original ten-tap version Easter egg remains separate and unchanged. Native long-dialog readability still needs QVGA/VGA acceptance.

## DEV proposal and API caption

The interactive [DEV/SET preview source](B97_DEV_SET_PREVIEW.html) now uses English labels and places Demo to the right of DEV / Synchronization, with the existing centered clickable version/credits block below. The shared preview is checked at 736 px and 320 px. DEV redesign, event/RAW wrapping, synchronization progress and advert history remain proposals, not B98 live features.

The actual DEV API caption now switches between **MeshCore Companion API** and **Meshtastic API** with the selected protocol.

## Validation

`tools/check_app_preferences.cs` exercises Unicode/newline round trips, partial candidates, interruption after closing a candidate, recovery after corruption, subsequent saving, distance conversions, stable export units, four preview catalogs, automatic Czech detection and fallback to English. Rebuild the CF 3.5 Release target and resource after version changes. Physical lifecycle, storage failures, accented glyphs and popup readability remain open. No executable/package/firmware is published by the source push.
