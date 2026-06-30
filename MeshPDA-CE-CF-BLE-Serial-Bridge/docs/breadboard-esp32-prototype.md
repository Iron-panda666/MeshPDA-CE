# Prototyp na nepajivem poli s ESP32

Tento navrh popisuje Rev. A laboratorni zapojeni. Neni to finalni CF karta a
neni to zapojeni pro primou vyrobu PCB. Cilem je bezpecne overit napajeni,
UART cestu a ESP32 firmware bez rizika pro hx4700.

## Zasadni rozhodnuti

- ESP32 se nepripojuje primo na paralelni CF sbernici.
- CF slot musi jit pres CF serial cast: komercni CF serial karta, CF UART
  controller, nebo CPLD/FPGA + 16C550-kompatibilni UART.
- ESP32 vidi az 3.3 V UART: `TX`, `RX`, volitelne `RTS`, `CTS`, `DTR`, `DSR`.
- Prvni testy delat bez PDA: PC USB-UART -> ESP32.
- Druhy test delat bez ESP: hx4700 -> CF serial -> terminal/loopback.
- Az potom spojit hx4700 CF serial cast s ESP32.

## Doporuceny ESP32 modul

Pro Rev. A doporuceni: **ESP32-S3 DevKit / ESP32-S3-WROOM**.

Proc S3:

- ma vic GPIO rezervy nez ESP32-C3;
- ma BLE a Wi-Fi;
- ma nativni USB pro debug/programovani podle konkretni desky;
- snese UART + flow control + LED + tlacitka + budouci signaly bez stresu.

ESP32-C3 je porad pouzitelny pro minimalni bridge, ale ma mensi pinovou rezervu.
ESP32-S2 nema BLE, proto neni vhodny pro Meshtastic BLE bridge.

## Blokove zapojeni Rev. A

```text
hx4700 CF slot
  |
  | 50pin CF extender / konektor
  v
CF serial cast
  - CF I/O identifikace / CIS
  - 16C550-kompatibilni UART registry
  - IRQ / reset / power management
  |
  | 3.3 V UART header
  v
ESP32-S3
  - UART bridge
  - BLE/Wi-Fi
  - USB-C debug/programovani
```

## Co muze byt na nepajivem poli

- ESP32-S3 DevKit.
- USB-UART prevodnik pro nezavisle testy.
- LED pres odpory.
- Tlacitka `BOOT`, `RESET`, volitelne `PAIR`.
- Jumpery pro `ESP_PWR`, `ESP_UART_DIS`, `UART_LOOPBACK`.
- Napajeci mereni, pokud jsou proudy male a vodice kratke.

## Co nedavat na nepajive pole

- Paralelni CF sbernici `D0..D15`, `A0..A10`, ridici signaly.
- Rychle hrany CF linky z hx4700.
- Finalni ochrany a ESD prvky.

CF cast je lepsi resit jako malou adapter/desku nebo alespon perfboard s kratkymi
spoji, pevnou zemi a testpointy. Nepajive pole je vhodne hlavne pro ESP32 stranu.

## Navrh ESP32-S3 pinoutu

Pin cisla brat jako navrh pro bezny ESP32-S3 DevKit. Pred zapojenim overit proti
konkretni desce, protoze nektere GPIO mohou byt obsazene flash/PSRAM/USB.

| Funkce | ESP32-S3 signal | Smer z pohledu ESP | Poznamka |
|---|---:|---|---|
| UART RX z CF serial | `GPIO16` | vstup | pripojit na `UART_TX_CF` |
| UART TX do CF serial | `GPIO17` | vystup | pripojit na `UART_RX_CF` |
| RTS do CF serial | `GPIO18` | vystup | volitelne HW flow control |
| CTS z CF serial | `GPIO21` | vstup | volitelne HW flow control |
| DTR do CF serial | `GPIO10` | vystup | volitelne, muze zustat jumper |
| DSR z CF serial | `GPIO11` | vstup | volitelne, muze zustat jumper |
| BLE/Wi-Fi status LED | `GPIO12` | vystup | LED pres odpor |
| UART RX/TX activity LED | `GPIO13` | vystup | blikani firmwarem |
| Error/status LED | `GPIO14` | vystup | firmware stav |
| Pair/config tlacitko | `GPIO0` nebo jiny volny GPIO | vstup | pozor na boot strap piny |
| ESP enable/reset | `EN` | vstup | podle dev kitu |
| USB debug | nativni USB desky | USB | programovani/log |
| GND | `GND` | - | spolecna zem s CF serial casti |
| 3.3 V | `3V3` | napajeni | z regulatoru, ne primo z CF bez mereni |

Minimalni varianta potrebuje jen `RX`, `TX`, `GND` a stabilni 3.3 V napajeni.
Prakticka Rev. A ma vyvest i `RTS/CTS`, i kdyz je firmware na zacatku nepouzije.

## UART header mezi CF casti a ESP32

Navrzeny 10pin header:

| Pin | Signal | Poznamka |
|---:|---|---|
| 1 | `3V3_ESP` | napajeni ESP vetve pres jumper |
| 2 | `GND` | spolecna zem |
| 3 | `UART_TX_CF` | data z CF serial casti do ESP RX |
| 4 | `UART_RX_CF` | data z ESP TX do CF serial casti |
| 5 | `RTS_CF` | volitelne flow control |
| 6 | `CTS_CF` | volitelne flow control |
| 7 | `DTR_CF` | volitelne modem control |
| 8 | `DSR_CF` | volitelne modem status |
| 9 | `RESET_ESP` | volitelne rizeni/reset |
| 10 | `NC/TEST` | rezerva |

## CF karta pinout pro Rev. A

Toto je orientacni 50pin mapa pro CompactFlash. Pred PCB se musi zkontrolovat
proti datasheetu konkretniho konektoru a CF specifikaci.

| Pin | Signal | Rev. A pouziti |
|---:|---|---|
| 1 | `GND` | zem |
| 2 | `D3` | CF data |
| 3 | `D4` | CF data |
| 4 | `D5` | CF data |
| 5 | `D6` | CF data |
| 6 | `D7` | CF data |
| 7 | `-CE1` | chip enable |
| 8 | `A10` | adresa/CIS |
| 9 | `-OE` | read/common memory |
| 10 | `A9` | adresa/CIS |
| 11 | `A8` | adresa/CIS |
| 12 | `A7` | adresa/CIS |
| 13 | `VCC` | CF napajeni, nejdrive jen merit |
| 14 | `A6` | adresa/CIS |
| 15 | `A5` | adresa/CIS |
| 16 | `A4` | adresa/CIS |
| 17 | `A3` | adresa/UART select |
| 18 | `A2` | adresa/UART select |
| 19 | `A1` | adresa/UART select |
| 20 | `A0` | adresa/UART select |
| 21 | `D0` | CF data |
| 22 | `D1` | CF data |
| 23 | `D2` | CF data |
| 24 | `WP/-IOIS16` | 8/16bit signal dle rezimu |
| 25 | `-CD2` | card detect |
| 26 | `-CD1` | card detect |
| 27 | `D11` | volitelne 16bit data |
| 28 | `D12` | volitelne 16bit data |
| 29 | `D13` | volitelne 16bit data |
| 30 | `D14` | volitelne 16bit data |
| 31 | `D15` | volitelne 16bit data |
| 32 | `-CE2` | chip enable |
| 33 | `-VS1` | voltage sense |
| 34 | `-IORD` | I/O read |
| 35 | `-IOWR` | I/O write |
| 36 | `-WE` | write/common memory |
| 37 | `IREQ` | interrupt do hosta |
| 38 | `VCC` | CF napajeni, nejdrive jen merit |
| 39 | `CSEL` | rezim/konfigurace |
| 40 | `-VS2` | voltage sense |
| 41 | `-RESET` | reset z hosta |
| 42 | `WAIT` | wait/ready timing |
| 43 | `-INPACK` | I/O acknowledge |
| 44 | `-REG` | attribute/I/O select |
| 45 | `BVD2/SPKR/-DASP` | stav dle rezimu |
| 46 | `BVD1/STSCHG/-PDIAG` | stav dle rezimu |
| 47 | `D8` | volitelne 16bit data |
| 48 | `D9` | volitelne 16bit data |
| 49 | `D10` | volitelne 16bit data |
| 50 | `GND` | zem |

## Minimalni CF signaly pro analyzator

Na prvni CF desce vyvest alespon:

- `D0..D7`
- `A0..A3`
- `-IORD`, `-IOWR`, `-CE1`, `-CE2`, `-REG`
- `IREQ`, `-RESET`, `WAIT`
- `CF_VCC`, `3V3`, `GND`

Lepsi je vyvest i `A4..A10`, `D8..D15`, `-CD1`, `-CD2`, `-VS1`, `-VS2`.

## Napajeni Rev. A

1. ESP32 napajet nejdrive z USB-C dev kitu.
2. CF `VCC` jen merit pres proudovy rezistor nebo multimetr.
3. Az po zmereni dostupneho proudu povolit `PWR_SRC=CF`.
4. Mezi CF VCC a 3.3 V vetvi dat pojistku/polyfuse nebo proudove omezeni.
5. Vsechny bloky musi mit spolecnou zem, ale zdroje nesmi byt natvrdo spojene.

## Firmware ma smysl resit uz ted

Ano, firmware je dobre zacit paralelne, ale nezavisle na CF:

1. `FW-0`: ESP32 UART echo mezi USB debug konzoli a bridge UARTem.
2. `FW-1`: stavove LED, prikaz `status`, nastaveni baudrate.
3. `FW-2`: BLE scan/connect k Heltec/Meshtastic.
4. `FW-3`: `UART <-> BLE` bridge s frontami a timeouty.
5. `FW-4`: Wi-Fi test rezim `UART <-> TCP/UDP`, pokud chceme jednodussi sitove
   ladeni pred BLE.

Prvni firmware nevyzaduje hotovou CF cast. Staci ESP32 dev kit a USB-UART
prevodnik.

## Prvni bezpecny test

```text
PC terminal A -> USB-UART -> ESP32 bridge UART
PC terminal B -> ESP32 USB debug
```

Cil:

- overit `RX/TX`;
- overit baudrate 115200 8N1;
- overit, ze debug log neleze do datoveho UARTu;
- overit `RTS/CTS` pozdeji pres jumpery.

Az toto funguje, dava smysl pripojit skutecnou CF serial cast.
