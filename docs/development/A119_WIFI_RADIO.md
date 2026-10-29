# A119: Wi-Fi off in BT>Bridge>BLE

A119 is an evaluation pair, based on A118 and retaining all consolidated A117 changes. PDA changes are version metadata only; transport wire formats and both mesh protocols are unchanged. A116 remains the last fully device-accepted pair.

| Route | Wi-Fi radio | Reason |
|---|---|---|
| BT>Bridge>BLE | Off (AP and STA stopped) | Both links use Bluetooth. |
| WiFi>Bridge>BLE | AP+STA, existing policy | PDA needs the access point. |
| WiFi>Bridge>TCP | AP+STA | PDA Wi-Fi and upstream TCP target. |
| BT>Bridge>TCP | AP+STA, existing policy | Upstream TCP target needs Wi-Fi. |

## Runtime behavior

Booting into BT_BLE skips Wi-Fi initialization. Entering it closes Wi-Fi command/data sessions and listening sockets, cancels scanning/pending Wi-Fi application, clears AP client indicators and calls Arduino-ESP32 2.0.17 `WiFi.mode(WIFI_OFF)`. It does not stop the shared Bluetooth controller, erase credentials, bonds or NVS. STA retries and scan/provisioning commands cannot turn Wi-Fi back on in this mode. Other routes reinitialize AP+STA and listeners without reboot; saved home-network credentials are retained. A route change still ends the existing node/PDA session, as before; reconnect on the newly selected route.

`PMB STATUS` adds `wifi_radio`, `boot_count`, `uptime_ms`, `heap_internal`, `heap_largest`, and `psram_free`. Off reports `wifi_state=disabled`, `ap=0.0.0.0`, `apsec=off`. USB/SPP maintenance remains available. Wi-Fi maintenance returns when a Wi-Fi-enabled route is selected physically or over USB/SPP.

Run `tools/check_a119_radio.py` with pyserial against the verified M5 PLUS2 USB port. It cycles all routes, verifies the same boot counter and advancing uptime, rejects scan and both provisioning paths while off, waits beyond the STA retry interval and leaves BT_BLE selected. It sends no mesh messages or BLE connection requests. Build/device evidence is recorded separately; a radio-state check is not PDA/SPP/BLE/RF acceptance or a measured battery-runtime claim.

## Security boundary

Wi-Fi services are absent while the radio is off in BT_BLE. This does not secure Bluetooth or harden the other modes. Existing AP security, unauthenticated TCP control and upstream-target risks remain on Wi-Fi-enabled routes; follow the isolated-network requirements in [TCP setup](../user-guides/BRIDGE_TCP_SETUP.md#security-scope-and-isolated-network-requirement). No authentication/TLS/target-whitelist feature is implied.

## Rebuild and rollback

Use the pinned PlatformIO environment `m5stickc_plus2_bt_bridge`. The paired BIN is application-only at 0x10000; preserve bootloader, partition table and NVS. The candidate ZIP contains real CF 3.5 PDA EXE, ARM CAB, exact application/modified-library source, ZXing provenance and notices. Keep A118 for immediate rollback and A116 as the accepted milestone; protected A74/A76/A77 remain immutable.

## Measured on the attached M5 PLUS2

App-only update and exact readback passed; logical NVS comparison preserved settings/bonds (only boot counter advanced during deployment). Three cycles across all four routes plus final BT_BLE selection passed: **13 runtime changes on the same boot**, and Wi-Fi stayed off beyond the 10-second STA retry interval. Scan and both Wi-Fi provisioning commands were rejected while off. USB remained responsive. [Sanitized verification](A119_DEVICE_VERIFICATION.json).

Idle internal free heap was about 38 KiB with Wi-Fi on and 76 KiB with it off, with a 36 KiB largest block and about 1.86 MiB free PSRAM. These are idle observations, not a BLE+HTTP stress test or a battery measurement. CF 3.5 Release/reference validation and 58 setup/channel checks passed. Actual PDA/SPP/BLE data, Wi-Fi client reconnection, camera/ScanWedge, CAB and RF acceptance remain pending.

A separate deliberate restart verified saved BT_BLE startup: Wi-Fi stayed off and Bluetooth started. This explicit boot test was performed after, and separately from, the 13 no-reboot transitions.

On request, the SD card was subsequently updated to PDA **0.3.119.0** in both active EXE locations. All 114 payload hashes matched; 34 existing user-state files remained byte-identical and map folders were untouched. A118 rollback was retained. This is a card-copy/readback check, not execution on the PDA.
