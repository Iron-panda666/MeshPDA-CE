# Bodovy start vyvoje CF karty

Tento dokument je startovni seznam pro novy samostatny vyvoj CF karty pro
HP iPAQ hx4700. Cilem zatim neni finalni miniaturizace, ale overit komunikaci,
napajeni a praktickou architekturu.

## Zakladni smer

- PDA komunikuje pres CompactFlash.
- CF cast musi byt skutecne I/O/serial zarizeni, ktere Windows Mobile uvidi
  jako `COMx`.
- Za CF serial casti bude vyvojove pripojen primarne ESP32:
  - ESP32 pro nizkou spotrebu, BLE, Wi-Fi a jednodussi firmware.
  - Raspberry Pi jen jako laboratorni fallback pro rychle Linux testy knihoven.
- USB-A a USB-C budou vyvojove konektory pro napajeni, debug a volitelne USB
  periferie.
- Prvni prototyp muze byt na nepajivem poli, perfboardu nebo velike ladici PCB.
- Prakticky Rev. A smer: ESP32-S3 DevKit, ale pouze za CF serial/UART casti.
  ESP32 se nepripojuje primo na paralelni CF sbernici.

## Mechanika Rev. A

- Velikost zatim neni limit.
- CF cast muze byt jen mala zasuvna cast do PDA.
- Vetsi elektronika muze byt vyvedena kabelem mimo CF prostor.
- Prakticke formy:
  - mala externi krabicka na kabelu;
  - zadni pouzdro pro PDA;
  - magneticky pripojeny modul podobny principem MagSafe;
  - laboratorni deska na stole s CF extenderem.
- Finalni CF-only mechanika je az pozdejsi Rev. C/D cil.

## Datove varianty

| Varianta | Tok dat | Proc ji zvazit |
|---|---|---|
| ESP32 BLE bridge | `PDA -> CF COMx -> ESP32 -> BLE -> Heltec` | nejblizsi puvodnimu Meshtastic napadu |
| ESP32 Wi-Fi bridge | `PDA -> CF COMx -> ESP32 -> Wi-Fi` | jednodussi testy se siti, TCP/UDP gateway |
| ESP32 USB debug | `PDA -> CF COMx -> ESP32 -> USB-C debug` | dobra diagnostika bez radia |
| Raspberry Pi fallback | `PDA -> CF COMx -> RPi -> Wi-Fi/BLE/USB` | jen laboratorni overeni Linux knihoven |
| USB hub s externim napajenim | `USB host -> powered hub -> periferie` | jen pokud bude opravdu potreba USB host rezim |

## Napajeci otazky

- ESP32 mozna pujde napajet z CF slotu PDA, ale musi se to zmerit.
- Raspberry Pi z CF slotu nepredpokladat; brat jen jako externi laboratorni test.
- USB hub vzdy radeji s externim napajenim.
- CF VCC z PDA na zacatku pouze merit pres proudovy rezistor.
- Rev. A musi mit prepinani zdroje:
  - `CF`;
  - `USB-C`;
  - `OFF`;
  - volitelne oddelene napajeni pro ESP.
- Nutne jsou polyfuse/pojistka, TVS/ESD ochrany, power mux nebo ideal diode a
  mereni proudu.

## Software a firmware

- PDA strana:
  - nejdrive terminalovy test `COMx`;
  - potom jednoduchy testovaci program pro otevreni portu a loopback;
  - pozdeji MeshPDA-CE transport `CONNECT -> SERIAL/COM`.
- ESP32 strana:
  - UART echo a log pres USB;
  - BLE scan/connect;
  - Wi-Fi test;
  - bridge `UART <-> BLE` nebo `UART <-> TCP/UDP`;
  - konfigurace pres debug konzoli.
- Volitelna Raspberry Pi laboratorni strana:
  - serial daemon nad `/dev/tty*`;
  - Wi-Fi/BLE/USB knihovny z Linuxu;
  - systemd service pro gateway;
  - logovani a konfigurace pres SSH nebo lokalni konzoli.

## Prvni overovaci kroky

1. Overit, jestli hx4700 vidi existujici CF serial kartu jako `COMx`.
2. Zmerit napeti a dostupny proud z CF slotu pri vlozeni karty.
3. Samostatne rozchodit ESP32 UART echo z PC.
4. Samostatne rozchodit ESP32 BLE/Wi-Fi test.
5. Drzet Rev. A jako ESP32-first a RPi pouzit jen pokud ESP knihovny zablokuji test.
6. Navrhnout breadboard/lab zapojeni s oddelenym napajenim a testpointy.
7. Teprve potom spojit CF serial cast s bridge modulem.
8. Drzet zapojovaci navrh v `docs/breadboard-esp32-prototype.md`.

## Otevrene rozhodnuti

- Ktery ESP32 modul bude hlavni: C3, S3, pripadne S2/S3 kvuli USB?
- Chceme nejdrive BLE Meshtastic, nebo obecny Wi-Fi/USB gateway rezim?
- Jak velky proud realne umi dodat hx4700 CF slot bez nestability?
- Existuje dostupna CF serial karta, kterou hx4700 rozpozna bez vlastniho driveru?
- Ma externi modul byt kabelovy, zadni pouzdro, nebo magneticky pripojeny?
