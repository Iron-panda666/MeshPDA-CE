# MeshPDA-Bridge firmware

Current paired build: **A82**, M5StickC PLUS2; PDA `03-A82` / `0.3.82.0`.

## One firmware for all four modes

The default `m5stickc_plus2_bt_bridge` environment uses one Bluedroid host for BLE/GATT and Bluetooth Classic SPP. It supports WiFi>Bridge>TCP, BT>Bridge>TCP, WiFi>Bridge>BLE and BT>Bridge>BLE. Button A selects the mode, B scans. Match PDA SET to the selected route. No reflash or dual boot is required to switch modes.

```powershell
py -m platformio run -e m5stickc_plus2_bt_bridge
py -m platformio run -e m5stickc_plus2_bt_bridge -t upload --upload-port COM3
```

Discover the actual USB COM port first; COM3 is only the development-machine assignment. The pinned environment uses ESP32 platform 7.0.1 / Arduino core 2.0.17, M5Unified 0.2.18 and M5GFX 0.2.25. `scripts/instrument_bt_gap.py` idempotently instruments the local framework for diagnostics/guards/scan-response name merging. Output: `.pio/build/m5stickc_plus2_bt_bridge/`.

The historical `m5stickc_plus2` Wi-Fi-only environment uses NimBLE 1.4.3 and has no Classic SPP. It remains for reference and is excluded from A82 packaging. Never run independent NimBLE and Bluedroid hosts together on the shared controller. Protected A74/A76/A77 binaries/source references must remain intact.

## Repair and validation

A79 places the complete-frame RX queue in explicit PSRAM (512 frames on PLUS2; 32-frame internal fallback), counts losses and preserves partial-write offsets. MeshCore notification callbacks copy/count; bounded main-loop tracing avoids synchronous per-notification UART output. Selected-peer bond removal is explicit, guarded and USB-only; no automatic deletion or all-NVS erase.

The internal B79 candidate passed initial user checks on both BLE routes, including WiFi-to-BT switching without reboot. A82 retains those routes, adds standard-node MTU compatibility and mirrors PDA UTC into BM8563 as a checked backup. It never sets node time independently from RTC. User reports current hardware after B82 preparation; this A82 publication rebuild changes metadata and does not flash devices. Long-duration/reverse switching/TCP-target/message-delivery/CAB checks remain open. See [repair evidence](../docs/development/B79_MODE_REPAIR.md), [handoff](../CODEX_HANDOFF.md) and [downloads](../ReleasePackages/README.md).

Read-only UART: 115200 baud, DTR/RTS disabled; close an owned monitor before flashing. `tools/monitor_bridge_uart.py` records diagnostics without consuming the node inbox. `tools/forget_selected_bridge_bond.py` requires explicit selected-peer repair; do not invoke it for a TCP stall. Keep private addresses, keys, contact/configuration exports and raw logs out of Git.
