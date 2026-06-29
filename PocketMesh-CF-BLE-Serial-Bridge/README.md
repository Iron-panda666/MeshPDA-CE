# MeshPDA-CE CF-BLE Serial Bridge

Vyvojovy projekt pro adapter mezi HP iPAQ hx4700 / Windows Mobile a Heltec V4
Meshtastic. PDA nema BLE, proto adapter vystavi PDA bezny seriovy port `COMx`
pres CompactFlash a sam bude pres BLE mluvit s Heltec V4.

Rev. A neni finalni mini CF karta. Cilem je velka ladici PCB na stole, pripojena
pres cca 20 cm CF extender, s testpointy, USB-C napajenim a moznosti merit CF
sbernici logickym analyzatorem.

## Cile

- PDA vidi adapter jako CF seriove zarizeni a aplikace otevre `COMx`.
- BLE existuje jen mezi ESP32 a Heltec V4.
- MeshPDA-CE komunikuje pouze pres serial transport, ne pres BLE.
- Adapter bridgeuje Meshtastic serial/API ramecky mezi `COMx UART` a BLE GATT.
- Hardware ma byt laditelny: externi napajeni, testpointy, reset, UART debug.

## Ne-cile Rev. A

- Zadna zmena v aplikaci MeshPDA-CE ted.
- Zadna finalni mechanika ve velikosti CF karty.
- Zadny predpoklad, ze CF slot muze byt jen drzak a napajeni. To nestaci.
- Zadny vlastni Windows Mobile driver jako prvni volba, pokud pujde pouzit
  kompatibilni CF serial/UART profil.

## Blokove schema

```mermaid
flowchart LR
    PDA["HP iPAQ hx4700\nWindows Mobile"] --> CF["CompactFlash slot\nTrue IDE / I/O bus"]
    CF --> UART["CF serial cast\n16C550-kompatibilni UART\nnebo CPLD/FPGA + UART core"]
    UART --> LEVEL["3.3 V UART\nTX/RX/RTS/CTS"]
    LEVEL --> ESP["ESP32-S3 nebo ESP32-C3\nBLE central/client bridge"]
    ESP -. BLE GATT .-> HELTEC["Heltec V4 Meshtastic\nBLE peripheral"]

    USB["USB-C 5 V dev power"] --> PWR["Power mux + ochrany\n3.3 V regulator"]
    CFV["CF VCC z PDA"] --> PWR
    PWR --> UART
    PWR --> ESP
```

## Navrzena architektura

1. **CF rozhrani**
   - fyzicky CF konektor nebo CF extender;
   - CF karta se musi enumerovat jako I/O zarizeni, idealne seriova karta;
   - vystupem pro OS je `COMx`.

2. **CF serial cast**
   - nejmensi riziko: existujici/overeny CF serial controller nebo CF-to-UART
     karta jako reference;
   - realisticka vyvojova varianta: CPLD/FPGA dekoduje CF I/O cykly a mapuje
     16C550-kompatibilni registry;
   - jednodussi logika muze stacit az po overeni, jak WM driver pristupuje k
     registrum a interruptum.

3. **UART mezi CF casti a ESP**
   - 3.3 V TTL UART;
   - doporucene zapojit `TXD`, `RXD`, `RTS`, `CTS`, `DTR`, `DSR` minimalne na
     testpointy;
   - Rev. A muze zacit bez HW flow control, ale PCB ho ma mit vyvedeny.

4. **ESP BLE bridge**
   - ESP32-S3 nebo ESP32-C3 jako BLE central/client;
   - vyhleda/paruje Heltec V4, pripoji Meshtastic BLE service a mapuje data na
     UART stream;
   - zachova jednoduchy diagnosticky rezim pres USB-UART.

5. **MeshPDA-CE pozdeji**
   - pridat transport `CONNECT -> SERIAL/COM`;
   - UI vybere `COM1..COM9`, baudrate a reconnect;
   - zbytek Meshtastic codec vrstvy ma zustat stejny jako pro TCP, pokud ramec
     odpovida Meshtastic stream API.

## Doporucena Rev. A

- Velka 2-4vrstva PCB na stole.
- CF konektor z extenderu nebo CF edge konektor.
- Napajeni volitelne z CF nebo USB-C.
- Proudove omezeni a ochrany pred tim, nez se pripoji drahe PDA.
- Samostatne testpointy pro CF adresy/data/ridici signaly, UART, reset, 3.3 V,
  5 V a GND.
- Jumpery pro odpojeni ESP od UARTu a pripojeni USB-UART donglu.

## Dokumenty

- [docs/architecture.md](docs/architecture.md) - vrstvy, varianty CF serial casti.
- [docs/cf-interface.md](docs/cf-interface.md) - CF signaly, mapovani, rizika.
- [docs/power-and-protection.md](docs/power-and-protection.md) - napajeni,
  ochrany, testpointy.
- [docs/bom-draft.md](docs/bom-draft.md) - hruby BOM pro Rev. A.
- [docs/firmware-roadmap.md](docs/firmware-roadmap.md) - firmware roadmap ESP
  bridge a budouci MeshPDA-CE vazba.

## Hlavni rizika

- Windows Mobile nemusi obecny vlastni CF UART rozpoznat bez spravne CIS/tuple
  identifikace a vhodneho driveru.
- hx4700 CF slot muze mit limity napajeni, timing, interruptu nebo 3.3/5 V
  tolerance, ktere je nutne overit merakem a dokumentaci.
- Meshtastic BLE API se chova jinak nez TCP stream API: muze byt potreba
  adaptacni vrstva na ESP.
- 20 cm CF extender muze zhorsit hrany, odrazy a timing. Rev. A ma mit nizke
  rychlosti, kratke zeme, seriove odpory a merici body.

## Prvni overovaci kroky

1. Zjistit, zda hx4700 vidi komercni CF serial kartu jako `COMx`.
2. Zapsat presny nazev driveru, registry a COM cislo ve Windows Mobile.
3. Zmerit CF VCC, proud pri vlozeni karty a chovani suspend/resume.
4. Na breadboard/PCB overit 16C550-kompatibilni UART za CF I/O cykly.
5. Samostatne overit ESP32 BLE spojeni s Heltec V4 a prenos testovacich dat.
6. Teprve potom spojit CF UART a ESP bridge.

