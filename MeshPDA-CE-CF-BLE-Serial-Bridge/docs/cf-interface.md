# CompactFlash rozhrani

## Prakticky predpoklad

CompactFlash umi pracovat v rezimech pametove karty, True IDE a I/O karty.
Pro `COMx` nestaci pouze napajeni z CF slotu. Adapter musi byt skutecna CF I/O
seriova karta nebo se tak musi dost verne tvarit.

## Signaly relevantni pro Rev. A

Presne piny se musi zkontrolovat proti konkretni CF konektor knihovne a
specifikaci pred kreslenim PCB. Tohle je navrhova mapa signalu, ne finalni
pinlist pro vyrobu.

| Skupina | Signaly | Proc jsou dulezite |
|---|---|---|
| Napajeni | `VCC`, `GND` | PDA napajeni karty, mereni proudu, power mux |
| Data | `D0..D15` | 8/16bit CF data bus, UART registry typicky staci 8bit |
| Adresy | `A0..A10` | vyber I/O registru a CIS oblasti |
| Ridici | `-IORD`, `-IOWR`, `-OE`, `-WE` | cteni/zapis I/O nebo pameti |
| Chip select | `-CE1`, `-CE2`, `-CS0`, `-CS1` podle rezimu | vyber oblasti/registru |
| Reset | `-RESET` | inicializace po vlozeni a resume |
| Interrupt | `IREQ` / `INTRQ` | signalizace RX/TX UART udalosti |
| Detekce | `-CD1`, `-CD2`, `-VS1`, `-VS2` | vlozeni karty a napetova kompatibilita |
| Stav | `READY`, `WAIT`, `-REG` | timing, I/O rezim, attribute/common space |

## Orientacni CF 50pin mapa

Overit proti datasheetu konkretniho konektoru a CF specifikaci pred PCB. Nazvy
se mezi Memory/I/O/True IDE rezimy lisi; pro Rev. A jsou nejdulezitejsi I/O
signaly, napajeni, detekce a interrupt.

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

## Co musi CF serial cast umet

- Poskytnout identifikaci karty tak, aby ji Windows Mobile dokazal navazat na
  seriovy driver.
- Mapovat UART registry na ocekavanou bazi v I/O prostoru.
- Podporovat minimalne `RBR/THR`, `IER`, `IIR/FCR`, `LCR`, `MCR`, `LSR`, `MSR`,
  `SCR` a divisor latch pro baudrate.
- Generovat interrupt pri prijmu a dle potreby pri prazdnem TX FIFO.
- Spravne reagovat na reset, suspend/resume a vyjmuti karty.

## 16C550 registry

| Offset | Registr | Smer | Poznamka |
|---:|---|---|---|
| 0 | `RBR/THR` nebo DLL | R/W | data nebo divisor low pri `DLAB=1` |
| 1 | `IER` nebo DLM | R/W | interrupt enable nebo divisor high |
| 2 | `IIR/FCR` | R/W | interrupt ident / FIFO control |
| 3 | `LCR` | R/W | format linky, `DLAB` |
| 4 | `MCR` | R/W | modem control |
| 5 | `LSR` | R | line status |
| 6 | `MSR` | R | modem status |
| 7 | `SCR` | R/W | scratch |

## Rizika Windows Mobile enumerace

- WM muze potrebovat konkretni CIS tuple pro seriovou kartu, ne jen obecny I/O
  rozsah.
- Nektere CF serial karty dodavaly vlastni driver CAB; bez nej se `COMx`
  nemusi objevit.
- COM cislo muze byt obsazene internim IrDA/Bluetooth/diagnostickym portem.
- Power management WM muze kartu vypinat pri suspendu a driver nemusi spravne
  obnovit stav.
- hx4700 muze rozlisovat mezi PCMCIA/CF ovladaci vrstvou a True IDE rezimem;
  storage CF karta neni dukaz, ze I/O serial bude fungovat.

## Merici body pro Rev. A

- `D0..D7`, volitelne `D8..D15`
- `A0..A3` minimalne, lepe `A0..A10`
- `-IORD`, `-IOWR`, `-CE1`, `-CE2`, `-REG`, `IREQ`, `-RESET`, `READY/WAIT`
- `UART_TX`, `UART_RX`, `RTS`, `CTS`
- `CF_VCC`, `USB_5V`, `3V3`, `GND`

## Poznamka k CF extenderu

20 cm extender je pro ladeni uzitecny, ale zhorsuje signalovou integritu. Datove
a ridici linky mit kratke na PCB, pridat footprinty pro seriove odpory
cca 22-47 ohm blizko budice a mit pevnou zem. Pri prvnim testu zacit s co
nejpomalejsimi cykly, pokud je timing ovlivnitelny.
