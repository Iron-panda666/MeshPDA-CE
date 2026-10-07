# Power and protection

## Rev. A power goal

The adapter should be able to use power from the PDA CF slot or an external USB-C supply. During development, start from USB-C and measure CF VCC before allowing it to power the adapter.

The ESP32 may be a candidate for CF power after measuring the available current. Raspberry Pi is not a target for CF power; use it only for laboratory tests with its own supply. Treat a USB hub as an externally powered block. The PDA CF slot must not power high-current peripherals.

## Power block

```text
CF VCC ---- polyfuse ---- ideal diode / load switch ----+
                                                       +---- 3.3 V regulator ---- CF logic / UART / ESP32
USB-C 5 V -- polyfuse ---- ideal diode / power mux ----+
EXT 5 V ---- polyfuse ---- ideal diode / power mux ----+
```

## Recommendations

- Use USB-C as a 5 V sink only; do not negotiate USB-PD.
- Use USB-A only when its role is clear: an ESP32-S3 host/peripheral port or a powered laboratory hub. Do not feed power from the PDA into an external USB hub.
- Prefer an externally powered USB hub for peripherals.
- Select CF/USB power with a power mux or ideal-diode ORing, not by directly connecting the supplies.
- Provide a `PWR_SRC` jumper: CF / USB-C / EXT / OFF.
- Provide a separate `ESP_PWR` jumper: ESP ON/OFF.
- Provide a jumper or sense resistor for CF current measurement.
- Power the ESP32 from a suitably rated 3.3 V regulator with headroom for BLE peaks.
- If a Raspberry Pi is used in the lab, power it outside the CF supply path and connect only required ground/signals.
- Bulk capacitors: 47–220 µF at the input, 22–100 µF on 3.3 V, plus 100 nF near each I/O/logic chip.
- Separate the first power-up from the PDA: test without the PDA first, then use a CF extender with current limiting.

## Protection

| Location | Part | Notes |
|---|---|---|
| USB-C VBUS | Polyfuse, TVS | Short-circuit and ESD protection |
| CF VCC | Polyfuse or sense resistor plus fuse | Protects the PDA if Rev. A fails |
| CF signals | Low-capacitance ESD array | Place near the connector/extender |
| UART lines | 22–100 Ω series resistors | Limit current and edge rate |
| 3.3 V | TVS/rail clamp appropriate for the regulator | Check capacitance |
| Reset/boot | Pull-up/pull-down per datasheet | Deterministic startup |

## Test points

- `TP_CF_VCC`, `TP_USB_5V`, `TP_3V3`, `TP_GND`.
- `TP_EXT_5V` if an external supply or powered hub is used.
- `TP_CF_CURRENT` across a sense resistor or jumper.
- `TP_RESET_CF`, `TP_RESET_ESP`.
- `TP_UART_TX_ESP`, `TP_UART_RX_ESP`, `TP_RTS`, `TP_CTS`.
- `TP_BOOT`, `TP_EN` for ESP32.

## Status LEDs

- `PWR_CF`.
- `PWR_USB`.
- `PWR_EXT`.
- `3V3_OK`.
- `ESP_BOOT`.
- `BLE_CONN`.
- `UART_RX/TX` activity through a transistor/buffer so the LED does not load the signal.

## Safe bring-up

1. Assemble only the power section, without CF/ESP logic.
2. Test USB-C 5 V, the 3.3 V regulator, current and temperature.
3. Test CF VCC with current limiting and no active logic.
4. Install CF logic but disconnect the ESP with its jumper.
5. Confirm CF signals do not conflict with the host after reset.
6. Connect the ESP and UART bridge only after these checks.
