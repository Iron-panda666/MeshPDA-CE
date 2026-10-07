# CF-to-UART chip options

Initial research is complete: a modern, readily available “CF-to-UART” chip does not appear to be a simple off-the-shelf component. Commercial CF serial cards existed, but their controllers are now often difficult to identify, obsolete or undocumented publicly.

## What the design needs

The adapter needs two sections:

```text
hx4700 CF slot -> CF/PCMCIA I/O logic -> 16550-compatible UART -> ESP32
```

Do not connect the ESP32 directly to the CF parallel bus. It needs a standard TTL UART.

## Candidate A: CPLD/FPGA plus 16550 UART

The most realistic custom development path.

Blocks:

- CPLD/FPGA decodes CF/PCMCIA I/O cycles.
- CPLD/FPGA provides CIS/attribute space or access to a small ROM/EEPROM.
- A UART such as the 16C550/TL16C550D provides serial registers and FIFO.
- ESP32 connects to UART `TX/RX/RTS/CTS`.

Advantages:

- Maximum control over timing and card identification.
- The 16550 register model is familiar and historically compatible.
- Can be debugged with a logic analyzer.
- Keeps ESP firmware simple.

Disadvantages:

- CPLD/FPGA logic must be programmed.
- CIS/tuple data must be created and stored.
- Windows Mobile compatibility must be tested on a real hx4700.

## Candidate B: Old commercial CF serial card as donor/reference

The first practical validation step.

Advantages:

- Quickly shows whether the hx4700 exposes a `COMx` port.
- Can reveal the driver, registers, COM number and suspend/resume behavior.
- May serve as a donor or signal reference.

Disadvantages:

- The card may need its own Windows CE/Windows Mobile driver.
- The controller may be unavailable or undocumented.
- A mechanical modification may be fragile.

## Candidate C: Microcontroller emulating a CF device

Not recommended at this stage.

Problem:

- CF is a parallel host bus with fast control signals.
- The microcontroller must answer reads and writes within tight timing.
- It must also provide CIS/card identification and a UART register model.
- ESP32 is unlikely to be suitable without external logic.

## Does anything need to be flashed/programmed?

Yes, depending on the option:

| Section | Flash/programming | Notes |
|---|---|---|
| ESP32 | Yes | Bridge firmware: UART, BLE, Wi-Fi and debug |
| 16550 UART chip | No | A standard UART has no firmware |
| CPLD/FPGA | Yes | CF decoding, glue logic and possibly a UART core |
| CIS/attribute ROM | Programmed or implemented in logic | Card identity for Windows Mobile |
| Commercial CF serial card | Usually no | It may need a PDA driver |

## Recommended Rev. A direction

1. Buy/test a commercial CF serial card in the hx4700.
2. In parallel, prototype a CPLD/FPGA plus 16550 UART.
3. Develop ESP32 firmware independently over a standard UART.
4. Do not start by emulating CF directly on ESP32.

## Parts to investigate further

- UART: TI `TL16C550D` or a similar 16550-compatible part.
- CPLD/FPGA: Lattice MachXO2/MachXO3 or a similar small PLD with enough I/O.
- Optional: a small parallel ROM/EEPROM or internal PLD flash for CIS data.

Choose exact parts after checking package availability, 3.3 V/5 V tolerance and the Windows Mobile driver's requirements.
