# BOM navrh Rev. A

Hruby vyvojovy BOM. Konkretni soucastky vybrat az po overeni napeti CF slotu,
dostupnosti knihoven pro PCB a zvolene CF serial varianty.

## Povinne bloky

| Blok | Soucastka / typ | Poznamka |
|---|---|---|
| CF konektor | CF Type I/II socket nebo edge/extender konektor | pro Rev. A klidne nekompaktni |
| CF serial logic | CPLD/FPGA nebo CF UART controller | jadro projektu |
| UART | externi 16C550/16550-compatible UART nebo UART core | FIFO vyhodou |
| ESP BLE | ESP32-S3-WROOM nebo ESP32-C3-WROOM | C3 jednodussi, S3 vice rezerv |
| Regulator | buck/LDO 5 V -> 3.3 V podle proudu | ESP spicky nepodcenit |
| USB-C | USB-C receptacle, 5.1k CC rezistory | jen 5 V sink |
| Power mux | ideal diode / load switch / jumpery | CF vs USB napajeni |
| Ochrany | polyfuse, TVS, ESD arrays | CF i USB |
| Ladeni | pinheadery, testpointy, LED | logicky analyzator a UART dongl |

## Kandidati pro ESP

| Volba | Plusy | Minusy |
|---|---|---|
| ESP32-C3-WROOM | BLE 5, levny, nizsi spotreba, RISC-V | mensi rezerva RAM/flash |
| ESP32-S3-WROOM | vetsi vykon a RAM, dobre dev moduly | vyssi spotreba, vetsi pouzdro |

Pro Rev. A je prakticke pouzit hotovy ESP32 modul s certifikovanou RF casti a
nechat kolem anteny keepout.

## CF serial kandidati

| Volba | Poznamka |
|---|---|
| Komercni CF serial karta | nejlepsi reference pro WM enumeraci |
| CPLD + externi UART | dobry kompromis pro Rev. A |
| FPGA dev modul | rychle ladeni, horsi finalni integrace |
| Mikrocontroller jako CF device | rizikove kvuli timingum CF paralelni sbernice |

## Minimalni osazeni pro prvni PCB

- CF konektor/extender vstup
- napajeci mux CF/USB
- 3.3 V regulator s merenim proudu
- CPLD/FPGA footprint nebo modulovy konektor
- 16C550-kompatibilni UART nebo konektor na UART logiku
- ESP32-C3/S3 modul
- USB-UART konektor pro ESP debug
- jumpery `ESP_UART_DIS`, `UART_LOOPBACK`, `PWR_SRC`
- analyzator header pro CF signaly

## Poznamky k nakupu

- Pred objednavkou Rev. A koupit a otestovat aspon jednu starsi CF serial kartu.
- Vybrat CF konektor s dostupnym KiCad footprintem nebo ho peclive zmerit.
- U ESD poli hlidat kapacitu, aby zbytecne nezpomalila CF linky.
- U CPLD/FPGA hlidat 3.3 V I/O a 5 V toleranci. Nepredpokladat, ze hx4700 CF je
  vzdy jen 3.3 V bez overeni.
