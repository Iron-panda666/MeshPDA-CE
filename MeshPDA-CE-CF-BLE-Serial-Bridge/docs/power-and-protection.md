# Napajeni a ochrany

## Napajeci cil Rev. A

Adapter musi jit napajet z CF slotu PDA i z externiho USB-C zdroje. Pri vyvoji
je bezpecnejsi zacit z USB-C a CF VCC nejdriv jen merit. Az potom povolit
napajeni z PDA.

ESP32 muze byt kandidat pro napajeni z CF slotu az po mereni proudu. Raspberry
Pi neni cilova napajeci varianta a patri jen do laboratorniho testu s vlastnim
zdrojem. USB hub brat jako externi napajeny blok; CF slot PDA nema byt zdroj
pro proudove narocne periferie.

## Blok napajeni

```text
CF VCC ---- polyfuse ---- ideal diode / load switch ----+
                                                       +---- 3.3 V regulator ---- CF logic / UART / ESP32
USB-C 5 V -- polyfuse ---- ideal diode / power mux ----+
EXT 5 V ---- polyfuse ---- ideal diode / power mux ----+
```

## Doporuceni

- USB-C pouze jako 5 V sink, bez USB-PD vyjednavani.
- USB-A pouzit jen tam, kde je jasna role: periferie/host za ESP32-S3 nebo
  laboratorni powered hub. Nepoustet proud z PDA do externiho USB hubu.
- USB hub pro periferie mit radeji s vlastnim napajenim.
- Prepinani CF/USB resit power muxem nebo ideal-diode ORingem, ne obycejnym
  spojenim zdroju.
- Mit jumper `PWR_SRC`: CF / USB-C / EXT / OFF.
- Mit oddeleny jumper `ESP_PWR`: ESP ON/OFF.
- Mit jumper nebo merici rezistor pro proud z CF.
- ESP32 napajet pres dostatecny 3.3 V regulator s rezervou pro BLE spicky.
- Raspberry Pi pri pripadnem laboratornim testu napajet mimo CF vetev a spojit
  jen GND/signaly podle potreby.
- Bulk kondenzatory: 47-220 uF na vstupu, 22-100 uF na 3.3 V vetvi, plus 100 nF
  u kazdeho IO/logic cipu.
- Oddelit analogicky "prvni power-up" od PDA: nejdrive bez PDA, potom pres CF
  extender s proudovym omezenim.

## Ochrany

| Misto | Prvek | Poznamka |
|---|---|---|
| USB-C VBUS | polyfuse, TVS | ochrana proti zkratu a ESD |
| CF VCC | polyfuse nebo merici rezistor + pojistka | chrani PDA pri chybe Rev. A |
| CF signaly | ESD pole s malou kapacitou | hlavne u konektoru/extenderu |
| UART linky | seriove odpory 22-100 ohm | omezeni proudu a hran |
| 3.3 V | TVS/rail clamp dle regulatoru | opatrne kvuli kapacite |
| Reset/boot | pull-up/pull-down dle datasheetu | deterministicky start |

## Testpointy

- `TP_CF_VCC`, `TP_USB_5V`, `TP_3V3`, `TP_GND`
- `TP_EXT_5V`, pokud bude externi zdroj nebo powered hub
- `TP_CF_CURRENT` pres merici rezistor nebo jumper
- `TP_RESET_CF`, `TP_RESET_ESP`
- `TP_UART_TX_ESP`, `TP_UART_RX_ESP`, `TP_RTS`, `TP_CTS`
- `TP_BOOT`, `TP_EN` pro ESP32

## Stavove LED

- `PWR_CF`
- `PWR_USB`
- `PWR_EXT`
- `3V3_OK`
- `ESP_BOOT`
- `BLE_CONN`
- `UART_RX/TX` pres tranzistor/buffer, aby LED nezatezovala linky

## Bezpecny bring-up

1. Osadit jen napajeci cast, bez CF/ESP logiky.
2. Otestovat USB-C 5 V, regulator 3.3 V, proud a zahrev.
3. Otestovat CF VCC pres proudove omezeni bez aktivni logiky.
4. Osadit CF logiku, ale ESP odpojit jumperem.
5. Overit, ze CF linky po resetu nejsou v konfliktu se slotem.
6. Teprve potom zapojit ESP a UART bridge.
