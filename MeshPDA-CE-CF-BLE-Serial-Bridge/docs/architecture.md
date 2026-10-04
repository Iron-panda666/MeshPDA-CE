# Architektura adapteru

## Datova cesta

```text
MeshPDA-CE -> WinMobile SerialPort/COMx -> CF serial controller -> UART
          -> ESP32 bridge -> BLE / Wi-Fi / USB debug
```

PDA nesmi znat BLE, Wi-Fi ani USB periferie za adapterem. Z pohledu Windows
Mobile i MeshPDA-CE je adapter obycejny seriovy port.

## Vrstvy

| Vrstva | Odpovednost | Poznamka |
|---|---|---|
| MeshPDA-CE serial transport | otevreni `COMx`, cteni/zapis streamu | az budouci faze |
| Windows Mobile driver | enumerace CF I/O karty jako COM | nejvetsi riziko |
| CF serial hardware | 16C550-kompatibilni registry, IRQ, FIFO | musi byt realny UART/controller |
| ESP firmware | UART stream, BLE/Wi-Fi bridge, reconnect | oddelene od PDA |
| Raspberry Pi fallback | serial daemon, Wi-Fi/BLE/USB knihovny | jen laboratorni zaloha |
| Heltec V4 / USB / Wi-Fi cil | koncova periferie nebo sit | podle zvoleneho rezimu |

## Varianty CF serial casti

### Varianta A: existujici CF serial karta jako zaklad

Nejrychlejsi cesta k overeni `COMx`. Najit kartu, kterou hx4700/WM rozpozna, a
merit jeji chovani. Pokud jde o dostupny cip/controller, muze se pouzit stejne
reseni nebo jeho moderni nahrada.

Plusy:
- nejmensi riziko driveru;
- rychle overeni MeshPDA-CE serial transportu;
- realne timingy a registry.

Minusy:
- dostupnost starsich karet;
- nejasna dokumentace cipu;
- mechanicky hack muze byt krehky.

### Varianta B: CF I/O + 16C550 kompatibilni UART

Klasicky seriovy model: CF I/O prostor mapuje registry UARTu typu 16550/16C550.
Windows Mobile driver musi kartu identifikovat jako seriovou.

Plusy:
- znamy programovy model;
- dobre se meri a simuluje;
- ESP dostane obycejny UART.

Minusy:
- je nutna spravna CIS/identifikace;
- WM nemusi vzit genericky UART bez driveru;
- IRQ a power management se musi trefit presne.

### Varianta C: CPLD/FPGA + UART core

CPLD dekoduje CF signaly, poskytne I/O registry, FIFO a interrupt. UART core muze
byt v CPLD/FPGA nebo jako externi UART cip.

Plusy:
- maximalni kontrola nad timingem a registry;
- lze emulovat konkretni kartu;
- vhodne pro Rev. A ladeni.

Minusy:
- vetsi vyvojova narocnost;
- potreba analyzovat, co WM driver ocekava;
- pozor na 5 V toleranci a napajeci sekvence.

## Doporuceni

Pro Rev. A nejprve overit realnou komercni CF serial kartu v hx4700. Pokud ji
WM vidi jako `COMx`, opsat driver/registry a signalove chovani. Paralelne
navrhnout PCB tak, aby unesla variantu CPLD + externi 16C550 UART. ESP32 cast
drzet oddelene pres jumpery, aby slo samostatne testovat CF UART, ESP32 i PC
USB-UART diagnostiku.

## Proc ESP32-first

| Volba | Plusy | Minusy | Napajeni |
|---|---|---|---|
| ESP32-C3/S3 | nizka spotreba, jednoduche UART/BLE/Wi-Fi, vhodne pro finalni modul | USB host je omezenejsi, knihovny pro BLE/Meshtastic je nutne doladit | mozna z CF po mereni, vyvojove z USB-C |
| Raspberry Pi Zero/CM | Linux, hotove knihovny, Wi-Fi/BLE/USB host, snadne logovani | vyssi spotreba, pomalejsi boot, vetsi mechanika | externi napajeni, ne z CF |

Hlavni smer je ESP32. Raspberry Pi ponechat jen jako docasny laboratorni nastroj,
pokud bude potreba rychle overit protokol v Linuxu. Prakticky postup: Rev. A
navrhnout tak, aby CF serial cast koncila normalnim 3.3 V UARTem na headeru.
Na tento header pak lze pripojit ESP32 nebo PC USB-UART bez zmeny CF casti.

