# Plán projektu MeshPDA-CE

Česká jazyková verze vývojového plánu; anglická verze je v [`NAVRH-EN.md`](NAVRH-EN.md). Aktuální TODO je vedeno v [`TODO.md`](TODO.md) a podrobnosti i akceptační kritéria jsou v odkazovaných GitHub Issues.

## Směr projektu

MeshPDA-CE je lehký nativní klient pro Windows Mobile / Windows CE PDA. Aktuální hlavní vývojový směr je **MeshCore**. **Meshtastic zůstává podporovaným protokolem** s vlastními funkcemi a regresní kontrolou; není odsunutý ani přejmenovaný na MeshCore.

- Aktuální PDA testovací verze: **A61 / 0.3.61.0**. Terénní ověření A61 na PDA ještě chybí.
- Bridge firmware: **0.2.19-dev**, sestavení pro M5StickC PLUS2 prošlo; nahrání a zkouška na fyzickém M5 zbývá.
- Cílová platforma: ARM-compatible `.exe` pro .NET Compact Framework 3.5; CAB se vydává až pro stabilní, ověřené sestavení.

## Cílová platforma

- Build základ: Windows Mobile 6 Professional SDK; Visual Studio 2008.
- Runtime cíl: Windows Mobile 5/6 a Windows CE-class PDA.
- Referenční zařízení s nízkou RAM: HP iPAQ hx4700, VGA 480 × 640.
- Praktické testovací zařízení: Honeywell Dolphin 6110 / WM6.
- Udržovat rozumnou pracovní sadu pro zařízení s 64 MB RAM.
- Vyhýbat se WebView, SQLite, Material UI a plné protobuf runtime knihovně.

## Architektura a rozsah

### Společný základ `[SPOLEČNÉ]`

- Windows Mobile UI, hardware tlačítka, přístupnost na malém displeji a vykreslení s omezenou RAM.
- Offline mapový engine, dlaždicový cache, pan/zoom, značka místního zařízení a společné mapové ovládání.
- Připojení jako uživatelský tok, stav spojení, logování, telemetrie RAM, úložiště a záloha.
- Sdílet ovládací prvky a datové kontejnery jen tehdy, když mají v obou protokolech stejný význam.

### MeshCore `[MESHCORE]` — hlavní vývoj

- Kontakty a advert záznamy, skutečný čas advertu, poloha, cesta/route, oblíbené položky a lokální cache.
- Role specifické pro MeshCore: klient/kontakt, repeater, sensor a room server.
- Veřejné a přímé zprávy, KAN/hashtag kanály a připojení přes LinkTool nebo bridge.
- Detail kontaktu: Contact ID, role, stáří skutečného advertu, cesta, signál/vzdálenost, případná telemetrie a akce Msg/Fav/Tele/Map.
- Ověřit místní uložení a obnovení kontaktů, zátěž velkých seznamů, reconnect a omezení místnosti/room serveru.
- Room login/posting, traceroute a zápis konfigurace zůstávají oddělené úkoly vyžadující potvrzení protokolu.

### Meshtastic `[MESHTASTIC]` — udržování a vlastní funkce

- Zachovat TCP API, NodeDB, kanály, pozice, role, hops, administraci a reconnect.
- Detail node: Node ID, role/hardware, last heard, hops, GPS, RSSI/SNR, baterie/napětí a dostupná telemetrie.
- Parser už čte mimo jiné teplotu, vlhkost, tlak, plyn/IAQ, osvětlení, vítr, srážky, půdní hodnoty, napájení a statistiky uzlu. Současné shrnutí v UI zobrazuje jen několik vybraných hodnot; plný přehled telemetrie je samostatný úkol.
- Každá společná změna v MAP, detailech, chat UI nebo spojení musí zachovat Meshtastic tok a být zkontrolována na regresi.

Současný `MainForm` obsahuje mnoho větví `activeProtocol`; čisté adaptéry nejsou hotové. Nové práce proto oddělujeme malými kroky a nepřepisujeme fungující protokol kvůli plošnému refaktoru.

## MAP: společné vykreslení, oddělené významy

- Sdílet dlaždice, měřítko, posun, přiblížení, hit-testing a základní vykreslovací komponenty.
- Udržovat dvě legendy a mapové kategorie podle skutečných dat konkrétního protokolu.
- MeshCore rozlišuje contact/client, místní zařízení, repeater, sensor, room server, stáří/signál a shluk.
- Meshtastic rozlišuje node, místní zařízení, router/repeater, starý/neznámý či slabý uzel a shluk.
- Environmentální telemetrii nekódovat jako roli uzlu. Případné vrstvy počasí/sensorů navrhnout odděleně od základní legendy.

Detail kontaktu MeshCore a detail node Meshtastic mohou sdílet rozložení/ovládání, ale seznam a názvy řádků musí zůstat protokolově specifické.

## Prioritní plán

Aktuální pořadí priorit je v [`TODO.md`](TODO.md). Každá přijatá položka odkazuje na GitHub Issue s úplným rozsahem, rozhodnutími a akceptačními kritérii. Udržujme tento plán zaměřený na produktový směr, ne jako druhou kopii TODO.

## Nástroj pro přípravu map `[NÁSTROJ]`

Nejdřív dodat srozumitelný průvodce a ověřovací nástroj pro PC; samotný převodník se začne programovat až po schválení obrazového návrhu.

### Návrh první verze

- Vstup: lokální MBTiles nebo již stažená rastrová XYZ/TMS složka či ZIP. Vektorové `.pbf`/OSM vykreslování je pozdější rozšíření, protože vyžaduje stylování a renderovací engine.
- Výběr oblasti, rozsahu zoomu a výstupního adresáře; ukázat počet dlaždic, odhad velikosti a volné místo před převodem.
- Výstup odpovídající aplikaci: `maps/{z}/{x}/{y}.jpg` nebo `.png` (dlaždice 256 × 256 px).
- Průběh, možnost přerušení, validace několika dlaždic a krátký report s cestou a zdrojem.
- Zpracování zdrojových souborů lokálně; žádné automatické hromadné stahování veřejných mapových serverů.
- Uživatel musí mít oprávnění zdroj použít a dodržet jeho licenci/atribuci.
- Nabídnout odkazy na oficiální stránky poskytovatelů a jejich licenční podmínky; kompatibilitu vstupního formátu ukázat před stažením.
- `.osm.pbf` a vektorové MBTiles aplikace přímo nezobrazí; vyžadují samostatné vykreslení do rastru.
- Nestahovat offline dlaždice hromadně ze standardního serveru `tile.openstreetmap.org`; viz [pravidla zdrojů a licencí](docs/MAP_DATA_SOURCES.md).

Rozhraní nástroje bude anglicky a česky; ostatní vývojářská dokumentace zůstává anglicky.

## Pravidla vývoje a dokončení práce

Vývojářská dokumentace se vede anglicky; `NAVRH-CZ.md` je záměrná česká výjimka a udržuje se vedle `NAVRH-EN.md`.

Před prací:

1. Zkontrolovat větev, stav Git, remote a místní/ignorované soubory. Existující změny uživatele zachovat.
2. Každý úkol označit `[SPOLEČNÉ]`, `[MESHCORE]`, `[MESHTASTIC]`, `[BRIDGE]` nebo `[NÁSTROJ]` a určit, které protokoly se smějí změnit.
3. Projít příslušné zdrojové cesty a současné chování; neopakovat již dokončenou práci.

Po práci:

1. Sestavit dotčené cíle. Zvlášť uvést, co je pouze sestavené a co bylo ověřeno na fyzickém PDA/M5.
2. Při změně PDA verze synchronizovat `MainForm.cs`, `AssemblyInfo.cs`, `Assets/MeshPDACE_version.rc/.res` a nový záznam v `CHANGELOG.md`.
3. Aktualizovat `README.md` jen pro veřejné chování/aktuální stav, `CODEX_HANDOFF.md` pro aktuální technický stav a plán pro změnu priorit či TODO.
4. Aktualizovat `ReleasePackages/README.md` a sestavit kompletní přenosný adresář + ZIP. CAB připravit až pro stabilní a na zařízení ověřenou verzi.
5. Před commitem projít diff, ponechat jen zamýšlené soubory a použít anglický Conventional Commit do 72 znaků.
6. Podle už dohodnutého postupu po dokončení práce odeslat zdroj a dokumentaci na GitHub `main`; oznámit commit a výsledek sestavení.

### Obsah přenosného balíčku

- `MeshPDACE.exe`, `README.txt`, poznámky k verzi a prázdné adresáře `MeshPDA-CE/logs`, `data`, `backup` a `maps` s krátkým vysvětlujícím README.
- Do ZIP nepřidávat osobní data, logy, zálohy ani mapové dlaždice. Uživatel si dodá/připraví vlastní mapy podle návodu.
- ZIP/EXE/CAB a velké mapy nedávat do zdrojových commitů. Zdrojový Git obsahuje kód a dokumentaci; hotové balíčky patří jako přílohy k GitHub Release. Testovací balíček označit jako prerelease, stabilní CAB až po terénním ověření.
- Nikdy nepřepisovat uživatelovu složku `maps`; při nasazení na kartu nahradit pouze výslovně určený EXE/balíček a doplnit chybějící prázdné složky.
- Release index musí uvádět přesnou verzi, typ (test/stable), obsah, ověřený hardware, datum a cestu k balíčku. Starší verze označit jako historické, ne jako aktuální.

## Mapové podklady

Aplikace čte offline rasterové dlaždice z `maps` vedle EXE nebo z `\Storage Card\MeshPDA-CE\maps`.

```text
maps/
  12/
    2205/
      1376.jpg
```

Balíček aplikace obsahuje pouze návod, nikoli datové dlaždice. Aplikace ani nástroj nemají hromadně stahovat veřejné OSM dlaždice.

## Akceptace na zařízení

- **MeshCore:** připojit bridge, načíst kontakty/zprávy, vyzkoušet MAP/detail, opětovné připojení a SD úložiště.
- **Meshtastic:** připojit testovací uzel, načíst NodeDB/kanály, ověřit polohu, zprávy a známé telemetrické hodnoty.
- **Společné:** opakovat po změnách UI/transportu; ověřit RAM, otočení/minimalizaci/probuzení a že vlastní mapa na kartě zůstala nedotčená.

## Vývojové prostředí

- Visual Studio 2008 / Windows Mobile 6 Professional SDK.
- .NET Compact Framework 3.5.
- PlatformIO pro firmware M5; uvádět prostředí cílové desky a výsledek sestavení.
