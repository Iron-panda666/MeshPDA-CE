# PocketMesh pro HP iPAQ hx4700

## Cíl

Lehký nativní klient pro Windows Mobile 5/6 a HP iPAQ hx4700. První řada
podporuje Meshtastic přes Wi-Fi a TCP API zařízení (výchozí port 4403).
Komunikační a doménová vrstva musí být oddělena od formulářů, aby bylo možné
později přidat druhý adaptér pro MeshCore.

Výstup pro Windows Mobile není Android APK. Bude to ARMv4I EXE distribuované
instalačním CAB balíčkem.

## Cílová platforma

- HP iPAQ hx4700, 480 x 640 px, dotykové ovládání
- Windows Mobile 5/6
- Visual Studio 2008, C# a .NET Compact Framework 3.5
- maximálně 60 MB dostupné RAM; cílová pracovní sada aplikace do 12-18 MB
- žádný WebView, Material UI, SQLite ani plná protobuf runtime knihovna

## Architektura

1. `Transport` - TCP socket, reconnect, timeout a rámcování streamu.
2. `MeshtasticCodec` - úsporný protobuf reader/writer pouze pro používaná pole.
3. `MeshtasticAdapter` - inicializace, chat, nodes, pozice a admin příkazy.
4. `Domain` - společné modely `Room`, `Message`, `Node`, `Position`, `DeviceState`.
5. `Storage` - malé append-only binární soubory a preference; omezená historie.
6. `UI` - jeden hlavní formulář a panely MAP / CHAT / NODE / DEV / SET.

Budoucí `MeshCoreAdapter` implementuje stejné rozhraní jako
`MeshtasticAdapter`; formuláře proto nebudou znát konkrétní protokol.

## Meshtastic TCP

- TCP port: 4403
- rámec: `0x94 0xC3`, délka payloadu jako big-endian `uint16`, potom protobuf
- směr do rádia: `ToRadio`; směr z rádia: `FromRadio`
- maximální payload streamu: 512 B
- po připojení klient odešle `ToRadio.want_config_id` s náhodným nenulovým nonce
- zařízení postupně vrátí vlastní info, kanály, konfiguraci, node databázi a
  `config_complete_id` se stejným nonce
- TCP firmware dovoluje jen jednoho současného API klienta; nové připojení
  ukončí předchozí
- neaktivní TCP spojení firmware ukončuje po 15 minutách; klient bude mít
  reconnect a může posílat lehký heartbeat

Codec nebude generovaný z celé současné sady `.proto`. Implementuje wire typy
protobufu a zachová/ignoruje neznámá pole. Tím zůstane malý a bude odolnější
vůči novějším firmware verzím.

## Obrazovky

### CHAT

- horní volba kanálu/room a případně přímého příjemce
- virtuální seznam posledních zpráv; starší historie se načte po stránkách
- stav odeslání, ACK/chyba a čas
- vstupní pole a velké tlačítko Odeslat
- žádné samostatné ovládací prvky pro každou zprávu

### MAP

- offline rastrové OSM dlaždice/obrázky na SD kartě
- jednoduchý viewport s pan/zoom; vždy se drží jen viditelné dlaždice a malý LRU
  cache v RAM
- značky node podle poslední známé GPS pozice, vlastní pozice a stáří dat
- povinná atribuce OpenStreetMap; automatické hromadné stahování z veřejného
  tile serveru nebude součástí PDA klienta

### NODE

- jméno, short name/ID, poslední kontakt, hops, baterie a poloha
- poslední dostupné SNR a RSSI, případně sloupcový indikátor
- volba dBm / sloupce / odhad procent v nastavení
- „procenta“ budou jen uživatelsky vysvětlený převod z RSSI, ne skutečná
  kvalita linky; node databáze obvykle drží SNR a RSSI je vlastnost přijatého
  paketu, takže u vzdálených nebo dlouho neslyšených nodů nemusí být údaj
  dostupný

### DEV

- údaje lokálního rádia, firmware, hardware, baterie, uptime a stav spojení
- restart, shutdown a další podporované admin akce
- nebezpečné akce vždy s potvrzením a pouze pokud je firmware/hardware nabízí

### SET

- IP/hostname, port, automatické připojení a reconnect
- jednotka signálu, historie, jazyk a cesty k mapám
- později bezpečná editace vybrané konfigurace node

## Vývojové verze

### v0.1 - TCP/diagnostický prototyp

- připojení na IP:4403, framing, reconnect
- minimální protobuf codec
- načtení `MyNodeInfo`, kanálů, node databáze a dokončení konfigurace
- DEV konzole a log do souboru

### v0.2 - Chat

- seznam kanálů/rooms, příjem a odesílání textu
- broadcast a direct message
- stav fronty/ACK, omezená historie a chybové stavy

### v0.3 - Nodes

- přehled a detail node
- SNR/RSSI, sloupce/procenta/dBm, baterie, hops, poslední kontakt
- třídění a filtrování bez držení dalších kopií dat

### v0.4 - Offline mapa

- lokální OSM dlaždice, pan/zoom, GPS pozice a node markery
- RAM-limitovaný cache a nástroj/formát pro přípravu map na PC

### v0.5 - Device a Settings

- trvalé nastavení, informace o zařízení, restart/shutdown
- stabilizace reconnectu, chování po suspend/resume a CAB instalátor
- měření pracovní sady a dlouhodobý test na reálném hx4700

### v0.6+ - MeshCore

- nový transport/protokolový adaptér bez změny společného UI
- přepnutí typu sítě v nastavení; funkce se zobrazí podle capabilities adaptéru

## RAM rozpočet

| Část | Cíl |
|---|---:|
| CLR + formuláře + fonty | 5-8 MB |
| model node/chat/config | 1-2 MB |
| socket a protobuf buffery | pod 256 KB |
| mapový cache | 2-4 MB, konfigurovatelný |
| pracovní bitmapa/backbuffer | 1-2 MB |
| rezerva a fragmentace | 4 MB |
| celkem za běhu | přibližně 12-18 MB |

Bitmapy musí být po opuštění mapy explicitně uvolněné. Seznamy budou kreslené
vlastníkem/virtuální, historie omezená počtem záznamů a síťové čtení bude
streamované do jednoho opakovaně používaného bufferu.

## První akceptační test

Na reálném hx4700 se klient připojí přes Wi-Fi k Heltec V4, požádá o
konfiguraci, zobrazí název lokálního node a seznam kanálů/nodů, zůstane
stabilní po suspend/resume a po ztrátě Wi-Fi se automaticky znovu připojí.

## Potvrzené vývojové prostředí

- Visual Studio 2008 se Smart Device SDK
- C# a .NET Compact Framework 3.5
- aktuální firmware Meshtastic (při založení projektu stable v2.7.15)
