# Plán projektu MeshPDA-CE

Toto je česká verze plánu projektu. Anglická verze je v `NAVRH.md`.

## Cíl

MeshPDA-CE je lehký nativní klient pro Windows Mobile / Windows CE PDA zařízení.

První řada cílí na Meshtastic přes Wi-Fi / TCP API. MeshCore má přijít později jako samostatný adaptér za stejným UI.

Výstup není Android APK. Jde o přenositelné ARM-compatible `.exe` pro .NET Compact Framework 3.5, případně CAB balíček pro stabilní verze.

## Cílová platforma

- Vývojový/build základ: Windows Mobile 6 Professional SDK.
- Runtime cíl: Windows Mobile 5 / Windows Mobile 6 / Windows CE-class PDA.
- Framework: .NET Compact Framework 3.5.
- Low-RAM referenční zařízení: HP iPAQ hx4700, VGA 480 x 640 px.
- Praktické testovací zařízení: Honeywell Dolphin 6110 / WM6-class PDA.
- RAM cíl: udržet pracovní sadu vhodnou i pro PDA s 64 MB RAM.
- Bez těžkých závislostí: žádné WebView UI, Material UI, SQLite ani plná protobuf runtime knihovna.

## Architektura

1. `Transport` - TCP socket, reconnect, timeout a Meshtastic stream framing.
2. `MeshtasticCodec` - úsporný protobuf reader/writer jen pro používaná pole.
3. `MeshtasticAdapter` - inicializace, chat, nodes, pozice a admin příkazy.
4. `Domain` - společné modely rooms, messages, nodes, positions a device state.
5. `Storage` - malé append-only soubory, omezená historie a uživatelská nastavení.
6. `UI` - jeden hlavní formulář s panely MAP / CHAT / NODE / CON / SET.

Budoucí `MeshCoreAdapter` má implementovat stejnou hranici jako Meshtastic adaptér, aby UI nemuselo znát detaily konkrétního protokolu.

## Vývojové verze

### v0.1 - TCP / diagnostický prototyp

Status: z velké části hotovo.

- Připojení na IP:4403.
- Stream framing a reconnect.
- Minimální protobuf codec.
- Načtení MyNodeInfo, kanálů, node databáze a základní konfigurace.
- DEV diagnostická konzole a raw communication log.

### v0.2 - Chat

Status: funkční prototyp.

- Seznam kanálů / rooms.
- Příjem a odesílání textu.
- Broadcast a direct message.
- Omezená historie.
- Queue / ACK stav a chybové stavy jsou stále budoucí hardening.

### v0.3 - Nodes

Status: aktivní preview / ladění UI.

- Přehled a rozbalovací detail node.
- RSSI/SNR, dBm, baterie, hops, poslední kontakt a GPS stav.
- Třídění/filtrování musí zůstat paměťově úsporné bez držení dalších kopií dat.
- Aktuální fokus: custom-drawn LightCardUI pro čitelné PDA obrazovky.

### v0.4 - Offline mapa

Status: částečně hotovo.

- Lokální OSM-style rastrové dlaždice z úložiště.
- Pan / zoom.
- GPS pozice a node markery.
- Měřítko a map overlay.
- RAM-limitovaný tile cache a PC-side workflow pro přípravu map jsou stále plán.

### v0.5 - Device a Settings

Status: částečně hotovo.

- Trvalé nastavení po jednotlivých protokolech: automaticky ukládat změny na kartu a obnovit příslušný profil po výběru MeshCore/Meshtastic.
- DEV log od startu aplikace a průběžná RAM telemetrie zůstávají ve výchozím stavu zapnuté. Možnost logování vypnout přidat až po stabilizaci aplikace.
- Malá PDA vhodná nabídka vložitelných piktogramů pro chat; plnou emoji klávesnici ani celou sadu Unicode emoji zatím nebalit.
- Informace o zařízení.
- Reconnect chování.
- Remote restart / shutdown tam, kde to firmware podporuje.
- Suspend/resume stabilita a CAB installer workflow je potřeba ještě dotáhnout.

### v0.6+ - MeshCore

Status: budoucí milník.

- Přidat nový transport/protokolový adaptér bez změny společného UI.
- Přepínání typu sítě v nastavení.
- Funkce zobrazovat/skrývat podle capabilities adaptéru.

## Mapové podklady

PDA aplikace má používat offline rastrové dlaždice uložené na SD/CF kartě nebo vedle `.exe` ve složce `maps`.

Očekávaná struktura:

```text
maps/
  12/
    2205/
      1376.jpg
```

Aplikace nemá hromadně stahovat veřejné OpenStreetMap tile servery.

## První akceptační test

Na reálném PDA:

1. Připojit PDA do stejné sítě jako Heltec V4 / Meshtastic node.
2. Spustit MeshPDA-CE.
3. Připojit se na Meshtastic TCP API.
4. Načíst lokální node, kanály a viditelné nody.
5. Zobrazit chat, node list, telemetrii a offline mapu.
6. Přežít ztrátu Wi-Fi, reconnect a suspend/resume bez růstu paměti.

## Potvrzené vývojové prostředí

- Visual Studio 2008.
- Windows Mobile 6 Professional SDK jako build základ.
- .NET Compact Framework 3.5 SDK.
- Runtime kompatibilita: Windows Mobile 5 a novější tam, kde je to praktické.
