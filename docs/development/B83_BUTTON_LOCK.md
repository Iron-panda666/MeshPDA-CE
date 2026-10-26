> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B83: M5 physical control lock

Date: 2026-10-04. [Issue #23](https://github.com/Iron-panda666/MeshPDA-CE/issues/23).

## Scope and controls

The user requests app-only scanning and protection against accidental M5 mode changes during an established connection. One unified PLUS2 Bluedroid firmware retains the four WiFi/BT and TCP/BLE combinations. Neither security/pairing, MTU, framing/queues, clocks nor node firmware changes.

| Input | Unlocked | Locked |
| --- | --- | --- |
| A press | Next mode | Ignored |
| Short B press | No action | No action |
| B alone held for 3 seconds | Lock | Unlock |
| Joystick left/right | Previous/next mode | Ignored |
| Joystick up/down/push | No action | No action |
| A+B held for 1.4 seconds | Existing deliberate restart | Ignored; does not unlock |
| Power-button hold | Existing deliberate restart | Existing deliberate restart |
| PDA BLE Scan/software commands | Available | Available |

The lock is volatile and starts off after a restart. It does not write NVS, automatically disconnect a node, change BLE credentials or erase a bond. Software mode changes remain available; this is a physical control lock rather than a configuration password.

On PLUS2 the header adds yellow `LOCK` beside its B marker only when locked. The footer reads `B LOCK  A MODE` using the existing counter font; the A marker/mode hint is dimmed while locked. Read-only bridge status includes `buttons_locked=0|1`.

## Input and loop invariants

- The existing M5 button debouncing is retained. Poll `BtnB.pressedFor(3000)` instead of a blocking sleep or the library's shorter default hold event.
- A latch allows only one toggle per continuous B hold and resets on release. Any A+B chord consumes that B gesture until B is released, preventing it from becoming an unlock after A is released.
- Poll buttons independently of joystick activity. A B hold latches joystick input even between its 45 ms polls; neutral is required before another joystick mode action.
- Remove the old hardware scan/reconnect helper. `PMB BLESCAN START` and the asynchronous completion path used by PDA remain unchanged.
- Physical-input handlers no longer cause loop to return before transport polling/forwarding. A redraw flag includes lock state in the display signature and requests a refresh on the next loop pass.

## Versions and distribution

Source metadata is paired as PDA `03-B83` / `0.3.83.0` and M5 `B83`, including both PlatformIO overrides and the fallback header. PDA runtime behavior is unchanged from A82. Existing A82 ZIP/source tag and protected A74/A76/A77 binaries/snapshots remain intact. B83 is an internal candidate and is not distributed as a GitHub Release.

## Build and device status

- Unified M5 `m5stickc_plus2_bt_bridge` compiles successfully with the pinned toolchain: static RAM 65,024 bytes; flash 1,838,185 bytes. This memory report is not a runtime heap measurement.
- PDA resource compiler and VS2008/.NET 3.5 MSBuild Release rebuild succeed; EXE file/product version is `0.3.83.0`.
- Exact build source is local commit `2c2470cc3cd7e78712781d4af892fc1b76c27b1a`. BIN, ELF, EXE, source ZIP and `BUILD_RECORD.json` are retained under ignored `tmp/B83-button-lock/candidate-2c2470c`. BIN SHA256: `da7ccadebdfefd4ccf83a49d5a8f60b6003311eaf6209912af2695fd82bf1cb9`; EXE: `fbe1570cc670b6ca941f1a605563460974154da3c4f49ac4f0ae771cb9e0f927`. No B83 CAB or public package is created.
- No automated tests are requested or run. No device flash or SD preparation is included in this request.

Device acceptance is pending: short/long B, a hold longer than six seconds without repeated toggles, locked A/chord/joystick, header/footer legibility, app scan while locked, sustained forwarding during B holds in both BLE routes, and ordinary unlocked mode selection. Compilation alone does not establish these physical results.
