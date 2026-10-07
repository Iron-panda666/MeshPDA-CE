# ESP32 breadboard prototype

This proposal describes a Rev. A laboratory setup. It is not a final CF card or a production PCB design. The goal is to safely validate power, the UART path and ESP32 firmware without risking the hx4700.

## Key decisions

- Do not connect ESP32 directly to the CF parallel bus.
- The CF slot must connect through a CF serial section: a commercial CF serial card, CF UART controller, or CPLD/FPGA plus a 16C550-compatible UART.
- ESP32 sees only 3.3 V UART signals: `TX`, `RX`, and optionally `RTS`, `CTS`, `DTR` and `DSR`.
- First tests are without the PDA: PC USB-UART -> ESP32.
- Second test is without the ESP: hx4700 -> CF serial -> terminal/loopback.
- Connect the hx4700 CF serial section to ESP32 only after those tests.

## Recommended ESP32 module

For Rev. A, use an **ESP32-S3 DevKit / ESP32-S3-WROOM**.

Why S3:

- More spare GPIO than ESP32-C3.
- BLE and Wi-Fi.
- Native USB for debug/programming on suitable boards.
- Enough pins for UART, flow control, LEDs, buttons and future signals.

ESP32-C3 is still suitable for a minimal bridge, but has fewer spare pins. ESP32-S2 has no BLE, so it is not suitable for a Meshtastic BLE bridge.

## Rev. A block diagram

```text
hx4700 CF slot
  |
  | 50-pin CF extender / connector
  v
CF serial section
  - CF I/O identification / CIS
  - 16C550-compatible UART registers
  - IRQ / reset / power management
  |
  | 3.3 V UART header
  v
ESP32-S3
  - UART bridge
  - BLE/Wi-Fi
  - USB-C debug/programming
```

## Breadboard components

- ESP32-S3 DevKit.
- USB-UART adapter for independent tests.
- LEDs with resistors.
- `BOOT`, `RESET` and optional `PAIR` buttons.
- `ESP_PWR`, `ESP_UART_DIS` and `UART_LOOPBACK` jumpers.
- Power measurement, if current is low and wires are short.

## Do not put these on a breadboard

- Parallel CF bus: `D0..D15`, `A0..A10` and control signals.
- Fast CF signals from the hx4700.
- Final protection and ESD components.

Build the CF section on a small adapter PCB or at least perfboard with short traces, a solid ground and test points. The breadboard is mainly suitable for the ESP32 section.

## ESP32-S3 pinout proposal

Treat the pin numbers as a proposal for a common ESP32-S3 DevKit. Verify them against the exact board before wiring because some GPIOs may be used by flash, PSRAM or USB.

| Function | ESP32-S3 signal | Direction from ESP perspective | Notes |
|---|---:|---|---|
| UART RX from CF serial | `GPIO16` | Input | Connect to `UART_TX_CF` |
| UART TX to CF serial | `GPIO17` | Output | Connect to `UART_RX_CF` |
| RTS to CF serial | `GPIO18` | Output | Optional hardware flow control |
| CTS from CF serial | `GPIO21` | Input | Optional hardware flow control |
| DTR to CF serial | `GPIO10` | Output | Optional; can remain on a jumper |
| DSR from CF serial | `GPIO11` | Input | Optional; can remain on a jumper |
| BLE/Wi-Fi status LED | `GPIO12` | Output | LED through a resistor |
| UART RX/TX activity LED | `GPIO13` | Output | Controlled by firmware |
| Error/status LED | `GPIO14` | Output | Firmware state |
| Pair/config button | `GPIO0` or another free GPIO | Input | Be careful with boot-strapping pins |
| ESP enable/reset | `EN` | Input | Depends on the development board |
| USB debug | Board native USB | USB | Programming/logging |
| Ground | `GND` | — | Common ground with CF serial section |
| 3.3 V | `3V3` | Power | From the regulator, not directly from CF before measuring |

The minimum version needs only `RX`, `TX`, `GND` and stable 3.3 V power. A practical Rev. A should also expose `RTS/CTS`, even if the initial firmware does not use them.

## UART header between CF section and ESP32

Proposed 10-pin header:

| Pin | Signal | Notes |
|---:|---|---|
| 1 | `3V3_ESP` | ESP rail power through a jumper |
| 2 | `GND` | Common ground |
| 3 | `UART_TX_CF` | Data from CF serial section to ESP RX |
| 4 | `UART_RX_CF` | Data from ESP TX to CF serial section |
| 5 | `RTS_CF` | Optional flow control |
| 6 | `CTS_CF` | Optional flow control |
| 7 | `DTR_CF` | Optional modem control |
| 8 | `DSR_CF` | Optional modem status |
| 9 | `RESET_ESP` | Optional control/reset |
| 10 | `NC/TEST` | Spare |

## Rev. A CF card pinout

This is an approximate 50-pin CompactFlash map. Verify it against the selected connector datasheet and CF specification before PCB design.

| Pin | Signal | Rev. A use |
|---:|---|---|
| 1 | `GND` | Ground |
| 2 | `D3` | CF data |
| 3 | `D4` | CF data |
| 4 | `D5` | CF data |
| 5 | `D6` | CF data |
| 6 | `D7` | CF data |
| 7 | `-CE1` | Chip enable |
| 8 | `A10` | Address/CIS |
| 9 | `-OE` | Read/common memory |
| 10 | `A9` | Address/CIS |
| 11 | `A8` | Address/CIS |
| 12 | `A7` | Address/CIS |
| 13 | `VCC` | CF power; measure first |
| 14 | `A6` | Address/CIS |
| 15 | `A5` | Address/CIS |
| 16 | `A4` | Address/CIS |
| 17 | `A3` | Address/UART select |
| 18 | `A2` | Address/UART select |
| 19 | `A1` | Address/UART select |
| 20 | `A0` | Address/UART select |
| 21 | `D0` | CF data |
| 22 | `D1` | CF data |
| 23 | `D2` | CF data |
| 24 | `WP/-IOIS16` | 8/16-bit signal, mode-dependent |
| 25 | `-CD2` | Card detect |
| 26 | `-CD1` | Card detect |
| 27 | `D11` | Optional 16-bit data |
| 28 | `D12` | Optional 16-bit data |
| 29 | `D13` | Optional 16-bit data |
| 30 | `D14` | Optional 16-bit data |
| 31 | `D15` | Optional 16-bit data |
| 32 | `-CE2` | Chip enable |
| 33 | `-VS1` | Voltage sense |
| 34 | `-IORD` | I/O read |
| 35 | `-IOWR` | I/O write |
| 36 | `-WE` | Write/common memory |
| 37 | `IREQ` | Interrupt to host |
| 38 | `VCC` | CF power; measure first |
| 39 | `CSEL` | Mode/configuration |
| 40 | `-VS2` | Voltage sense |
| 41 | `-RESET` | Reset from host |
| 42 | `WAIT` | Wait/ready timing |
| 43 | `-INPACK` | I/O acknowledge |
| 44 | `-REG` | Attribute/I/O select |
| 45 | `BVD2/SPKR/-DASP` | Mode-dependent status |
| 46 | `BVD1/STSCHG/-PDIAG` | Mode-dependent status |
| 47 | `D8` | Optional 16-bit data |
| 48 | `D9` | Optional 16-bit data |
| 49 | `D10` | Optional 16-bit data |
| 50 | `GND` | Ground |

## Minimum analyzer signals

Expose at least these signals on the first CF board:

- `D0..D7`.
- `A0..A3`.
- `-IORD`, `-IOWR`, `-CE1`, `-CE2` and `-REG`.
- `IREQ`, `-RESET` and `WAIT`.
- `CF_VCC`, `3V3` and `GND`.

It is better to expose `A4..A10`, `D8..D15`, `-CD1`, `-CD2`, `-VS1` and `-VS2` as well.

## Rev. A power-up

1. Power ESP32 from the USB-C development board first.
2. Measure CF `VCC` only through a sense resistor or multimeter.
3. Enable `PWR_SRC=CF` only after measuring available current.
4. Add a fuse/polyfuse or current limit between CF VCC and the 3.3 V rail.
5. All sections need a common ground, but power sources must not be hard-wired together.

## Firmware can start now

Yes. Firmware development can begin in parallel and independently from the CF section:

1. `FW-0`: ESP32 UART echo between USB debug and the bridge UART.
2. `FW-1`: status LEDs, `status` command and baud-rate setting.
3. `FW-2`: BLE scan/connect to Heltec/Meshtastic.
4. `FW-3`: `UART <-> BLE` bridge with queues and timeouts.
5. `FW-4`: Wi-Fi `UART <-> TCP/UDP` test mode if simpler network debugging is useful.

The first firmware does not require a finished CF section. An ESP32 development board and USB-UART adapter are enough.

## First safe test

```text
PC terminal A -> USB-UART -> ESP32 bridge UART
PC terminal B -> ESP32 USB debug
```

Goals:

- Verify `RX/TX`.
- Verify 115200 8N1 baud rate.
- Confirm debug logs do not enter the data UART.
- Test `RTS/CTS` later with jumpers.

Connect the actual CF serial section only after this setup works.
