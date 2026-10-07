# Adapter architecture

## Data path

```text
MeshPDA-CE -> WinMobile SerialPort/COMx -> CF serial controller -> UART
          -> ESP32 bridge -> BLE / Wi-Fi / USB debug
```

The PDA does not need to know about the BLE, Wi-Fi or USB peripherals behind the adapter. From the Windows Mobile and MeshPDA-CE perspective, the adapter is a standard serial port.

## Layers

| Layer | Responsibility | Notes |
|---|---|---|
| MeshPDA-CE serial transport | Open `COMx` and read/write the stream | Future phase |
| Windows Mobile driver | Enumerate the CF I/O card as a COM port | Main risk |
| CF serial hardware | 16C550-compatible registers, IRQ and FIFO | Must be a real UART/controller |
| ESP firmware | UART stream, BLE/Wi-Fi bridge and reconnect | Isolated from the PDA |
| Raspberry Pi fallback | Serial daemon and Wi-Fi/BLE/USB libraries | Laboratory fallback only |
| Heltec V4 / USB / Wi-Fi target | End peripheral or network | Depends on selected mode |

## CF serial options

### Option A: Use an existing CF serial card as a reference

The fastest way to check whether the hx4700 exposes a `COMx` port. Find a card recognized by the hx4700/Windows Mobile and measure its behavior. If its controller is available, the same design or a modern replacement may be usable.

Advantages:
- Lowest driver risk.
- Fast validation of the MeshPDA-CE serial transport.
- Real timing and register behavior.

Disadvantages:
- Old cards may be hard to find.
- Controller documentation may be unavailable.
- A mechanical modification may be fragile.

### Option B: CF I/O plus a 16C550-compatible UART

A conventional serial model: CF I/O space maps to 16550/16C550-style UART registers. The Windows Mobile driver must identify the card as a serial device.

Advantages:
- Familiar programming model.
- Straightforward to measure and simulate.
- The ESP receives a standard UART.

Disadvantages:
- Correct CIS/card identification is required.
- Windows Mobile may not accept a generic UART without a driver.
- IRQ and power management must be implemented accurately.

### Option C: CPLD/FPGA plus a UART core

A CPLD decodes CF signals and provides I/O registers, FIFO and interrupts. The UART core can be implemented in the CPLD/FPGA or provided by an external UART chip.

Advantages:
- Maximum control over timing and registers.
- Can emulate a specific card.
- Suitable for Rev. A laboratory work.

Disadvantages:
- More development effort.
- The Windows Mobile driver's expectations must be investigated.
- Check 5 V tolerance and power sequencing carefully.

## Recommendation

First test a commercial CF serial card in the hx4700. If Windows Mobile exposes it as `COMx`, document its driver, registers and signal behavior. In parallel, design the PCB to support a CPLD plus an external 16C550 UART. Keep the ESP32 section separate with jumpers so the CF UART, ESP32 and PC USB-UART diagnostics can be tested independently.

## Why ESP32 first

| Option | Advantages | Disadvantages | Power |
|---|---|---|---|
| ESP32-C3/S3 | Low power; simple UART, BLE and Wi-Fi; suitable for the final module | USB host is more limited; BLE/Meshtastic libraries need validation | Possibly from CF after measurement; USB-C during development |
| Raspberry Pi Zero/CM | Linux, ready-made libraries, Wi-Fi/BLE/USB host and easy logging | Higher power, slower boot and larger footprint | External supply, not CF |

ESP32 is the primary direction. Keep Raspberry Pi as a temporary laboratory tool if Linux is needed to validate a protocol quickly. For Rev. A, terminate the CF serial section at a standard 3.3 V UART header. An ESP32 or PC USB-UART adapter can then be connected without changing the CF section.
