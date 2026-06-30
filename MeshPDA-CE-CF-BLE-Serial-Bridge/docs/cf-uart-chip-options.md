# CF-to-UART chip options

Stav po prvnim hledani: hotovy, bezne dostupny moderni "CF-to-UART" cip nevypada
jako jednoducha katalogova soucastka. Komercni CF serial karty existovaly, ale
jejich radice jsou dnes casto spatne dohledatelne, zastarale nebo bez verejne
dokumentace.

## Co realne potrebujeme

Adapter musi mit dve casti:

```text
hx4700 CF slot -> CF/PCMCIA I/O logika -> 16550-compatible UART -> ESP32
```

ESP32 neni vhodne davat primo na CF paralelni sbernici. Potrebuje az hotovy
TTL UART.

## Kandidat A: CPLD/FPGA + 16550 UART

Nejrealistictejsi vyvojova cesta.

Bloky:

- CPLD/FPGA dekoduje CF/PCMCIA I/O cykly.
- CPLD/FPGA poskytne CIS/attribute space nebo pristup k male ROM/EEPROM.
- UART cip typu 16C550/TL16C550D poskytne seriove registry a FIFO.
- ESP32 je pripojeno na UART `TX/RX/RTS/CTS`.

Vyhody:

- nejvetsi kontrola nad timingem a identifikaci karty;
- 16550 register model je znamy a historicky kompatibilni;
- da se ladit logickym analyzatorem;
- ESP firmware zustava jednoduchy.

Nevyhody:

- CPLD/FPGA se musi programovat;
- CIS/tuple obsah se musi vytvorit a ulozit;
- Windows Mobile kompatibilita se musi overit na realnem hx4700.

## Kandidat B: stara komercni CF serial karta jako donor/reference

Prvni prakticky overovaci krok.

Vyhody:

- nejrychleji zjistime, jestli hx4700 ukaze `COMx`;
- muzeme opsat driver, registry, COM cislo a chovani suspend/resume;
- muze poslouzit jako donor nebo signalova reference.

Nevyhody:

- karta muze potrebovat vlastni Windows CE/Windows Mobile driver;
- cip muze byt nedostupny nebo bez datasheetu;
- mechanicky hack je krehky.

## Kandidat C: mikrokontroler emulujici CF zarizeni

Zatim nedoporucena cesta.

Problem:

- CF je paralelni host bus s rychlymi ridicimi signaly;
- mikrokontroler musi reagovat na cteni/zapis v presnem case;
- navic musi poskytnout CIS/identifikaci a UART register model;
- ESP32 by na to pravdepodobne nebylo vhodne bez externi logiky.

## Budeme muset neco flashovat?

Ano, ale zalezi na variante:

| Cast | Flash/programovani | Poznamka |
|---|---|---|
| ESP32 | ano | bridge firmware: UART, BLE, Wi-Fi, debug |
| 16550 UART cip | ne | bezny UART nema firmware |
| CPLD/FPGA | ano | logika CF dekodovani, glue logic, pripadne UART core |
| CIS/attribute ROM | ano nebo pevne v logice | identita karty pro Windows Mobile |
| komercni CF serial karta | obvykle ne | muze ale potrebovat driver v PDA |

## Doporuceny Rev. A smer

1. Koupit/testnout komercni CF serial kartu v hx4700.
2. Paralelne navrhnout CPLD/FPGA + 16550 UART prototyp.
3. ESP32 firmware delat nezavisle pres obycejny UART.
4. Nezacit primou emulaci CF na ESP32.

## Soucastky k dalsimu provereni

- UART: TI `TL16C550D` nebo podobny 16550-compatible UART.
- CPLD/FPGA: Lattice MachXO2/MachXO3 nebo podobny maly PLD s dostatkem I/O.
- Volitelne: mala paralelni ROM/EEPROM nebo interni flash v PLD pro CIS data.

Konkretni vyber soucastek udelat az po overeni dostupnosti pouzitelnych pouzder,
3.3 V/5 V tolerance a po kontrole, co presne ocekava Windows Mobile driver.
