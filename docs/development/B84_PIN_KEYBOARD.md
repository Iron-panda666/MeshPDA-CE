> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B84: per-node BLE PIN and adaptive keyboard

Date: 2026-10-04. Internal paired candidate, PDA `03-B84` / `0.3.84.0`, unified PLUS2 M5 `B84`. A82 remains the published release. B83's three-second physical B lock is included.

## User flow

1. Select the same BLE bridge mode on M5 and PDA. Disconnect Android from the node.
2. BLE Scan -> choose the exact node. `BLE PIN` is below the target list, in the normal UI font, with a masked six-digit field and `Hotovo`.
3. Default node PIN is `123456`. Enter the node's actual PIN; leading zeroes are retained. This is separate from the PDA/M5 Classic SPP PIN `1234` and Wi-Fi password.
4. Focus opens the Windows Mobile system input panel. Hotovo, Enter on a single-line editor, or Esc dismisses it. Leaving the editor or changing panels also dismisses it. This behavior also covers message/other editable fields.
5. BLE Conn validates the six ASCII digits, selects the target and sends `PMB BLEPIN <6digits>` before BLECONNECT through Wi-Fi or SPP. It waits for `PMB OK ble_pin_set`. Old firmware or a rejected change is reported rather than silently continuing with the default PIN.

PDA stores PIN preferences by MeshCore BLE MAC address in local `ble-pins.ini` beside the running EXE, with at most 128 entries. It loads that PIN when the node is selected after a scan. Names and scan indices are not identities. Invalid/incomplete input is not saved; PIN values are never included in DEV/RAW/bridge status. The local preference file is a credential file and is excluded from Git and packages. It is not encrypted; preserve it on SD updates, and avoid sharing it with logs.

## Transport and security invariants

- The PIN is a volatile runtime value on M5, defaulting to123456 at boot. It is not written to M5 NVS; the PDA supplies the selected node's value for each connection.
- Changing it while BLE is connected or scanning is rejected. An identical PIN is accepted without touching stack configuration. No bond is automatically deleted; changing a node's stored credentials may still require deliberate targeted bond maintenance.
- Bluedroid updates only `ESP_BLE_SM_SET_STATIC_PASSKEY`. It must **not** call Arduino `setStaticPIN` during a runtime change, because that resets capability/authentication to display-only/SC-only. Initial stack setup still restores input capability, SC/MITM/bond and encryption/identity keys after setStaticPIN.
- Existing passkey callbacks return the runtime value. The legacy NimBLE compile path also uses it; deployed unified Wi-Fi and BT routes remain Bluedroid. No node firmware change, MTU/queue/probe policy change or weaker authentication is introduced.
- Transport logging uses a redacted command even in retries, exceptions, last-command status and SPP stage diagnostics. M5 never echoes the supplied PIN.
- Connection setup freezes profile, target, mode and PIN controls while pumping UI, preventing a selected node or PIN from changing halfway through the transaction.

## Keyboard/layout

Native `SipShowIM` and `SipGetInfo` use the documented SIPINFO visible desktop in screen coordinates. The form converts it to its client coordinates and reserves only the actual overlap, so an OEM that already resizes the form is not resized twice. A separate Hotovo toolbar remains above the keyboard; the navigation menu is temporarily hidden to save space. The focused AutoScroll editor is brought into the visible panel, including the PIN's inline Hotovo row. Portrait, landscape, QVGA and VGA share the same geometry path; no model-name checks or fixed native keyboard height are used. The physical display profile is retained during SIP use.

An OEM without usable SIP APIs, and the desktop preview, use the existing lightweight button keyboard extended with digits and adaptive key widths/heights. No new managed WindowsCE.Forms dependency or bitmap keyboard is needed. SIP geometry is polled by a200ms UI timer only while editing; it stops on dismissal, panel change and application exit. A short grace period allows asynchronous OEM SIP activation.

Native API references: [SipShowIM](https://learn.microsoft.com/en-us/previous-versions/windows/embedded/ms940342(v=msdn.10)), [SIPINFO](https://learn.microsoft.com/en-us/previous-versions/ms959241(v=msdn.10)).

## Validation boundary

PDA Release and unified PLUS2 builds compile with the pinned legacy toolchains; no automated tests were requested/run. Device deployment is recorded separately after copying the matched EXE/CAB/BIN and flashing the app partition. Native keyboard behavior, real VGA portrait/landscape, changed-PIN authentication, remembered PIN reload, both BLE routes and physical B lock still require user acceptance on the actual devices. Compilation/flash verification does not prove these UI/radio results.

## Build and deployment record

- Exact source: local commit `a1d56acd7e7b101a9ae2eddc1651f60e8f23e6bf`. PDA Release builds without platform warnings; file/product version `0.3.84.0`. Unified M5 builds successfully: static RAM65,024 bytes, flash1,839,157 bytes (not runtime heap).
- EXE SHA256 `777efe0651796d2f28d189c62e616557dcf27cbb70aaef0b9956784226bc99e5`; matching CAB `ece2e64149cdf91f8361315f4e09f198609676b1f9c656a98962fcaa491152ab`; unified BIN `a6296003dfab3fee0356ae862ccdea6039b1a0a5a92a9736a8b3d43164d62390`. CAB extraction contains the identical portable EXE.
- Local immutable candidate in `tmp/B84-pin-keyboard/candidate-a1d56ac` contains EXE/CAB/BIN/ELF/source ZIP/build record and `MeshPDA-CE-Ver-03-B84-PinKeyboard-Candidate-a1d56ac.zip`. Application ZIP SHA256 `0700faf7f39c5e00e13d0982f4ff3155287ba10516ebb16e300aab1fb52d099f`,1,970,814 bytes. No B84 GitHub publication performed.
- H: prepared2026-10-04 at21:56 Prague. Root and `MeshPDA-CE` EXE copies both match B84; CAB/BIN also match.73 existing log/data/backup/UART files retain hashes; map folders untouched. Previous preparation and EXE retained in `H:\MeshPDA-CE\backup\Preparation-before-B84-20261004-215641` and local ignored backup.
- M5 COM3 identified as ESP32-PICO-V3-02. Saved a private4MiB full flash backup locally, then wrote only the B84 application at`0x10000`; esptool verified the written hash. No NVS, bootloader or partition-table write/erase. Post-reset read-only status reports `fw=B84 mode=BT_BLE buttons_locked=0 bt=1`, PSRAM queue512 and zero RX drops/write failures at idle. COM was closed after this bounded read; it does not prove a live PDA/node connection.
