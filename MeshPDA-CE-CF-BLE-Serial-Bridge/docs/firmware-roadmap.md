# Firmware roadmap

## ESP bridge odpovednosti

- UART stream k CF serial casti.
- BLE central/client k Heltec V4.
- Reconnect po ztrate BLE.
- Jednoducha diagnostika pres USB-UART.
- Stavove LED a logicke chybove stavy.

## Faze

### FW-0: laboratorni UART

- ESP echo/loopback pres UART.
- Nastavitelny baudrate, default napr. 115200 8N1.
- Log na USB-UART.
- Test s PC terminalem misto PDA.

### FW-1: BLE scan a connect

- Scan Meshtastic/Heltec BLE zarizeni.
- Manualni vyber podle MAC/name pres debug konzoli.
- Connect, disconnect, reconnect.
- Stav `BLE_CONN` na LED.

### FW-2: Meshtastic BLE GATT

- Najit spravne service/characteristics pro Meshtastic BLE.
- Cteni notifikaci z Heltec V4.
- Zapis dat do Heltec V4.
- Logovat MTU, chyby, timeouty.

### FW-3: UART <-> BLE bridge

- Byte stream nebo rameckovani podle realneho Meshtastic BLE API.
- RX/TX fronty, timeouty a backpressure.
- Volitelne RTS/CTS.
- Watchdog a reconnect bez restartu celeho ESP.

### FW-4: PDA integrace

- Test `COMx` z Windows Mobile terminalu.
- Test MeshPDA-CE serial transportu.
- Suspend/resume test: PDA uspi, probudi, COM port se obnovi.
- Dlouhodoby test spojeni a ztrat BLE signalu.

## Konfigurace

Rev. A muze mit konfiguraci pres debug konzoli:

- Heltec BLE MAC nebo name prefix.
- Baudrate.
- Flow control zap/vyp.
- Log level.
- BLE reconnect interval.

Pozdeji lze pridat jednoduchy AT-like prikazovy rezim na stejnem COM portu, ale
az po stabilnim datovem rezimu.

## Budouci MeshPDA-CE vazba

MeshPDA-CE ma pozdeji dostat novy transport:

```text
CONNECT -> SERIAL/COM
```

Minimalni nastaveni:

- port: `COM1` az `COM9`
- baudrate: 9600 / 57600 / 115200
- flow control: none / RTS-CTS
- auto reconnect

Transport ma byt izolovany od UI stejne jako TCP transport. Meshtastic codec by
mel zustat sdileny, pokud ESP poskytne stejny stream ramec jako TCP API. Pokud
BLE API vyzaduje jine rameckovani, preklad patri primarne do ESP, aby PDA zustalo
jednoduche.

## Diagnosticke prikazy Rev. A

Navrh pro debug konzoli ESP:

| Prikaz | Vyznam |
|---|---|
| `status` | BLE stav, UART stav, fronty, uptime |
| `scan` | vypise dostupna BLE zarizeni |
| `connect <addr>` | pripoji Heltec |
| `disconnect` | odpoji BLE |
| `set baud <n>` | nastavi UART rychlost |
| `log <level>` | nastavi logovani |
| `reboot` | restart ESP |

## Rizika firmware

- Meshtastic BLE neni stejny transport jako TCP socket; muze vyzadovat vlastni
  GATT preklad.
- BLE MTU a notifikace mohou limitovat velikost a rychlost prenosu.
- Pri ztrate BLE se nesmi zaseknout COM port na PDA.
- ESP nesmi posilat debug text do produkcniho UART streamu, pokud ho pouziva
  MeshPDA-CE.

