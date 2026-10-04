# MeshCore BLE MTU compatibility (B80 candidate)

## Diagnosis

The 2026-10-04 joint capture showed successful Heltec authentication and
negotiated ATT MTU 176. M5 rejected it with `meshcore_mtu_too_small`: its check
required the entire 176-byte Companion buffer plus the three-byte ATT header.
MTU 23 shown after disconnect was a reset value, not the negotiated result.

Upstream ESP32 MeshCore sets local MTU to `MAX_FRAME_SIZE` (176). A normal
contact response is 148 bytes and fits its 173-byte ATT payload. Increasing
the central request cannot raise a smaller server limit. The temporary
Heltec MTU247 experiment is not a requirement for MeshPDA users.

## B80 behavior

- Request local 517 before a MeshCore connection; Meshtastic keeps 247. A
  guarded framework patch disables Arduino's automatic CONNECT exchange in
  this unified build: CONNECT can precede OPEN's assignment of the connection
  ID and skip its request. Issue exactly one request after connect() returns,
  before security/services/probe, and wait for actual CFG_MTU. Other projects
  and old builds without the guard retain their original automatic behavior.
  Minimum MTU 151 fits the 148-byte contact. The first B80 candidate's USB
  probe confirmed successful security but no MTU exchange; it was superseded.
- Check each outgoing frame against `min(176, negotiated_mtu - 3)`. No
  private fragmentation, truncation or retry. Observe matching ATT write
  completion; retire an incomplete session to exclude late acknowledgements.
- Reject oversized commands with local Companion ERR `01 06`; other write
  failures use `01 01`. These are bridge errors, not node acknowledgements.
  Ordered output records their origin without inflating BLE RX counters.
  Status exposes `mc_payload`, `mc_mtu_reject`, `mc_local_err` and drops.
- Retain notification boundaries, complete-copy PSRAM queue and partial PDA
  output handling. One Bluedroid firmware and all four A-button modes remain.
- Matching PDA B80 only updates version metadata; existing PDA builds already
  handle standard Companion ERR. No functional PDA update is required.

## Remaining upstream limit

MTU 176 permits 173 payload bytes. Some upstream frames reach 176: V3 direct
messages with 160 text bytes plus 16 header bytes, maximum channel datagrams
and RF diagnostic frames. Contacts/channel info/channel text fit. A central
cannot recover bytes already rejected/truncated by a server; full maximum
frame reliability at MTU 176 is not claimed. Do not concatenate independent
notifications to guess missing bytes.

## Validation and preservation

Restore Heltec server MTU 176 while retaining the USB observer. Flash only
application 0x10000; preserve identity, seven Android-configured channels,
NVS and SPIFFS. Android setup is not repeated. Check software RTC separately
after reboot. Record actual MTU, security, probe, contact/channel transfer,
queue errors and both BLE routes/mode switching before declaring success.
Keep A79 packages, successful B79 image and protected A74/A76/A77 unchanged.

## Primary sources

Final source `0b41986` compiled and flashed on COM3. USB connection probe
observed request rc0, completed CFG_MTU status0, MTU176/payload173, successful
security and a complete69-byte SelfInfo. It then disconnected the idle test
link. At 16:23-16:25 Prague on 2026-10-04, fresh joint captures show actual
PDA BT>Bridge>BLE traffic with both peers MTU176, authentication/bond ready,
zero BLE queue drops/write failures/oversize rejects/local errors. The user
confirms contacts and channels loaded, ON and responsive menus. PDA build
metadata was not independently read back. WiFi/mode-switch regression,
size-error behavior under data load and prolonged/fresh-RF delivery remain
pending. The first B80 `a029c07` image was
superseded after its automatic-MTU timeout; keep it only as diagnostic history.

- [MeshCore ESP32 BLE](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/src/helpers/esp32/SerialBLEInterface.cpp)
- [Companion frames](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/examples/companion_radio/MyMesh.cpp)
- [Arduino 2.0.17 BLEClient](https://github.com/espressif/arduino-esp32/blob/2.0.17/libraries/BLE/src/BLEClient.cpp)
- [ESP-IDF GATT API](https://docs.espressif.com/projects/esp-idf/en/v4.4.8/esp32/api-reference/bluetooth/esp_gattc.html)
