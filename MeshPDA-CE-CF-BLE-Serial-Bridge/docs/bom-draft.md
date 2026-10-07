# Rev. A draft bill of materials

This is a preliminary development BOM. Select exact parts after measuring the CF slot voltage, checking PCB library availability and choosing a CF serial implementation.

## Required blocks

| Block | Part/type | Notes |
|---|---|---|
| CF connector | CF Type I/II socket or edge/extender connector | Compactness is not required for Rev. A |
| CF serial logic | CPLD/FPGA or CF UART controller | Core of the project |
| UART | External 16C550/16550-compatible UART or UART core | FIFO is preferred |
| ESP BLE | ESP32-S3-WROOM / ESP32-S3 DevKit | Recommended direction for available GPIO |
| Regulator | Buck/LDO 5 V to 3.3 V, sized for current | Account for ESP peaks |
| USB-C | USB-C receptacle and 5.1 kΩ CC resistors | 5 V sink only |
| USB-A | USB-A host/peripheral connector, depending on design | Optional, mainly if the ESP variant supports USB host |
| External supply | 5 V supply / powered USB hub | Lab tests and USB peripherals |
| Power mux | Ideal diode / load switch / jumpers | Select CF or USB power |
| Protection | Polyfuse, TVS and ESD arrays | CF and USB |
| Debug | Headers, test points and LEDs | Logic analyzer and UART dongle |

## ESP candidates

| Option | Advantages | Disadvantages |
|---|---|---|
| ESP32-C3-WROOM | BLE 5, inexpensive, lower power, RISC-V | Less RAM/flash headroom |
| ESP32-S3-WROOM | More performance and RAM; good development boards | Higher power and larger package |

For Rev. A, use an ESP32-S3 DevKit or a module with a certified RF section, and keep the antenna area clear. Keep ESP32-C3 as a later compact/low-power option if the design does not need the extra GPIO.

## Optional Raspberry Pi fallback

| Option | Advantages | Disadvantages |
|---|---|---|
| Raspberry Pi Zero 2 W | Wi-Fi/BLE, Linux, relatively small | External supply and higher power |
| Raspberry Pi Zero W | More available, lower requirements | Lower performance |
| Compute Module | Flexible I/O, suitable for a custom carrier board | More complex and costly for Rev. A |

Do not include an RPi in the primary Rev. A architecture or plan to power it from the CF slot. It is suitable only as a laboratory gateway when faster Linux development is more valuable than power use and size.

## CF serial candidates

| Option | Notes |
|---|---|
| Commercial CF serial card | Best reference for Windows Mobile enumeration |
| CPLD/FPGA plus external 16550 UART | Most realistic custom Rev. A design |
| FPGA development board | Fast iteration, harder final integration |
| Microcontroller as a CF device | Risky because of CF parallel bus timing |

See `docs/cf-uart-chip-options.md` for details.

## Minimum assembly for the first PCB

- CF connector/extender input.
- CF/USB power mux.
- 3.3 V regulator with current measurement.
- CPLD/FPGA footprint or module connector.
- 16C550-compatible UART or connector for UART logic.
- ESP32-C3/S3 module.
- UART header for PC debug or an optional external Linux fallback.
- USB-UART connector for ESP debug.
- USB-C 5 V input and optional USB-A/powered-hub connector as required.
- Jumpers `ESP_UART_DIS`, `UART_LOOPBACK`, `PWR_SRC` and `ESP_PWR`.
- Analyzer header for CF signals.

## Purchasing notes

- Before ordering the Rev. A board, buy and test at least one older CF serial card.
- Select a CF connector with an available KiCad footprint or measure it carefully.
- Check ESD array capacitance so it does not unnecessarily slow the CF signals.
- Check CPLD/FPGA I/O voltage and 5 V tolerance. Do not assume the hx4700 CF interface is always 3.3 V.
