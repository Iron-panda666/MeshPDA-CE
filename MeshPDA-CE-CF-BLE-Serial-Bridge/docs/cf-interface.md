# CompactFlash interface

## Practical assumption

CompactFlash can operate in memory-card, True IDE and I/O-card modes. Power from the CF slot alone does not provide a `COMx` port. The adapter must be a genuine CF I/O serial card or emulate one closely enough for the host driver.

## Signals relevant to Rev. A

Verify exact pin names against the selected CF connector library and the CompactFlash specification before designing a PCB. This is a planning signal map, not a production pin list.

| Group | Signals | Why they matter |
|---|---|---|
| Power | `VCC`, `GND` | PDA card power, current measurement and power mux |
| Data | `D0..D15` | 8/16-bit CF data bus; UART registers usually need only 8 bits |
| Address | `A0..A10` | Select I/O registers and CIS area |
| Control | `-IORD`, `-IOWR`, `-OE`, `-WE` | Read/write I/O or memory |
| Chip select | `-CE1`, `-CE2`, `-CS0`, `-CS1` depending on mode | Select register/address range |
| Reset | `-RESET` | Initialization after insertion and resume |
| Interrupt | `IREQ` / `INTRQ` | Signal UART RX/TX events |
| Detect | `-CD1`, `-CD2`, `-VS1`, `-VS2` | Card insertion and voltage compatibility |
| Status | `READY`, `WAIT`, `-REG` | Timing, I/O mode and attribute/common space |

## Approximate 50-pin CF map

Verify this against the selected connector datasheet and the CF specification before PCB work. Names differ between Memory, I/O and True IDE modes; for Rev. A, focus on I/O, power, detection and interrupt signals.

| Pin | Signal | Pin | Signal |
|---:|---|---:|---|
| 1 | `GND` | 26 | `-CD1` |
| 2 | `D3` | 27 | `D11` |
| 3 | `D4` | 28 | `D12` |
| 4 | `D5` | 29 | `D13` |
| 5 | `D6` | 30 | `D14` |
| 6 | `D7` | 31 | `D15` |
| 7 | `-CE1` | 32 | `-CE2` |
| 8 | `A10` | 33 | `-VS1` |
| 9 | `-OE` | 34 | `-IORD` |
| 10 | `A9` | 35 | `-IOWR` |
| 11 | `A8` | 36 | `-WE` |
| 12 | `A7` | 37 | `IREQ` |
| 13 | `VCC` | 38 | `VCC` |
| 14 | `A6` | 39 | `CSEL` |
| 15 | `A5` | 40 | `-VS2` |
| 16 | `A4` | 41 | `-RESET` |
| 17 | `A3` | 42 | `WAIT` |
| 18 | `A2` | 43 | `-INPACK` |
| 19 | `A1` | 44 | `-REG` |
| 20 | `A0` | 45 | `BVD2/SPKR/-DASP` |
| 21 | `D0` | 46 | `BVD1/STSCHG/-PDIAG` |
| 22 | `D1` | 47 | `D8` |
| 23 | `D2` | 48 | `D9` |
| 24 | `WP/-IOIS16` | 49 | `D10` |
| 25 | `-CD2` | 50 | `GND` |

## CF serial-section requirements

- Provide card identification that lets Windows Mobile load a serial driver.
- Map UART registers to the expected I/O-space base.
- Support at least `RBR/THR`, `IER`, `IIR/FCR`, `LCR`, `MCR`, `LSR`, `MSR`, `SCR` and the baud-rate divisor latch.
- Generate interrupts on receive and, if needed, when the TX FIFO becomes empty.
- Respond correctly to reset, suspend/resume and card removal.

## 16C550 registers

| Offset | Register | Direction | Notes |
|---:|---|---|---|
| 0 | `RBR/THR` or DLL | R/W | Data or divisor low when `DLAB=1` |
| 1 | `IER` or DLM | R/W | Interrupt enable or divisor high |
| 2 | `IIR/FCR` | R/W | Interrupt identification / FIFO control |
| 3 | `LCR` | R/W | Line format, `DLAB` |
| 4 | `MCR` | R/W | Modem control |
| 5 | `LSR` | R | Line status |
| 6 | `MSR` | R | Modem status |
| 7 | `SCR` | R/W | Scratch |

## Windows Mobile enumeration risks

- Windows Mobile may require a specific CIS tuple for a serial card, not just a generic I/O range.
- Some CF serial cards shipped with their own driver CAB; without that driver, `COMx` may not appear.
- The COM number may already be used by an internal IrDA, Bluetooth or diagnostic port.
- Windows Mobile power management may disable the card during suspend, and the driver may fail to restore it.
- The hx4700 may distinguish PCMCIA/CF driver layers from True IDE mode. A storage CF card does not prove that serial I/O will work.

## Rev. A measurement points

- `D0..D7`, optionally `D8..D15`.
- At least `A0..A3`; preferably `A0..A10`.
- `-IORD`, `-IOWR`, `-CE1`, `-CE2`, `-REG`, `IREQ`, `-RESET` and `READY/WAIT`.
- `UART_TX`, `UART_RX`, `RTS`, `CTS`.
- `CF_VCC`, `USB_5V`, `3V3` and `GND`.

## CF extender note

A 20 cm extender is useful for debugging but worsens signal integrity. Keep data and control traces short on the PCB, provide footprints for 22–47 Ω series resistors near the driver, and maintain a solid ground plane. Start with the slowest cycles if timing is configurable.
