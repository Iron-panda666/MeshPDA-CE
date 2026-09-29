# Příprava offline map pro MeshPDA-CE

## Co aplikace umí načíst

MeshPDA-CE používá rastrové dlaždice o velikosti 256 × 256 px v této struktuře:

```text
maps/
  12/
    2205/
      1376.jpg
```

Čísla znamenají `zoom/x/y`. Přípona může být `.jpg` nebo `.png`. Složku `maps` umístěte vedle `MeshPDACE.exe` nebo do `\\Storage Card\\MeshPDA-CE\\maps`.

## Připravte vlastní data

1. Použijte offline mapová data, která jste si sami vytvořili nebo jejichž licence dovoluje takové použití a kopírování do PDA.
2. Zdroj musí obsahovat rastrové dlaždice XYZ/TMS, případně MBTiles. Samotná vektorová data `.pbf` nejsou rastrové dlaždice a aplikace je přímo nezobrazí.
3. Výsledné dlaždice musí být uspořádané do `maps/{z}/{x}/{y}.jpg` nebo `.png`.
4. Zkopírujte složku `maps` na kartu. Zachovejte zdrojovou atribuci/licenční soubor, pokud ji poskytovatel požaduje.
5. Začněte malou oblastí a několika úrovněmi přiblížení; vyšší zoomy mohou výrazně zvětšit potřebné místo.

## Omezení současné distribuce

- MeshPDA-CE čte připravené dlaždice, ale neobsahuje jejich převodník ani stahovač.
- Přenosný ZIP obsahuje pouze tento návod, nikoli mapy.
- Převod MBTiles a dávkové třídění dlaždic do použitelné struktury je plánovaný samostatný nástroj. Grafický návrh nástroje bude nejdřív předložen ke schválení.
- Nestahujte hromadně dlaždice z veřejných serverů způsobem, který porušuje jejich podmínky nebo přetěžuje službu.

Pokud stažený archiv nemá požadovanou strukturu, ponechte jej na PC a počkejte na převodní nástroj nebo použijte nástroj GIS, který výslovně umí exportovat rasterové XYZ dlaždice. Nezkopírujte neověřený obsah do své jediné složky s mapami.
