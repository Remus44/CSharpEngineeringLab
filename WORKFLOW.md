# Kooperációs megállapodás v1.1

## Cél és szerepek
A cél a meglévő C#/.NET tudás gyors aktiválása, elmélyítése és önálló alkalmazása, nem egy nagy alkalmazás leszállítása. A tanuló Visual Studióban tervez, implementál, futtat, tesztel és refaktorál. A mentor a dedikált ChatGPT projekt böngészős beszélgetéseiben ad feladatot, magyaráz, rávezet, ellenőriz és dokumentál. Nincs CLI-agent vagy KB-integráció. A mentor csak külön kérésre módosít gyakorló forráskódot.

## Slice-ciklus
1. Közös cél és rövid feladatleírás, ellenőrizhető elfogadási feltételekkel.
2. Saját kezű implementáció; kérdések és fokozatos segítség (tipp, magyarázat, szükség esetén különálló példa vagy kért konkrét kód).
3. Commit/push után review a tényleges commit SHA alapján. A tanuló futtatja a buildet és teszteket; a mentor megkülönbözteti a statikus és futtatással igazolt eredményt.
4. Javítás, alternatívák és tradeoffok megbeszélése. A review külön jelzi a működési hibákat, opcionális javításokat és jó megoldásokat.
5. Közös closure, rövid harvest, referenciák és következő irány meghatározása.

A slice lehet rövid vagy összetettebb; nincs kötelező óraszám, mintaszám vagy előre kitöltött backlog. Az első 1–2 slice után a módszert is értékeljük. A design patternek, SOLID, KISS, tesztelés és teljesítmény a problémából következzenek, ne legyenek öncélúak. Dan Clark OOP-könyve kiegészítő elméleti forrás, a régi framework-részleteket modern dokumentációval ellenőrizzük.

## Thread lifecycle
- MAIN: irányítás, módszertan, következő slice kiválasztása.
- S01-T01: első slice első beszélgetése; S01-T02 stb.: folytatás.
- S01-D01 stb.: elkülönített szakmai deep dive, az eredeti slice nem zárul be ettől.

A mentor minden érdemi checkpointnál felméri, hogy követhető-e a cél, a döntések és az aktuális állapot. Csak releváns váltási pontnál jelez:
- CONTINUE: ugyanabban a threadben maradunk.
- BRANCH: egy önállósult melléktéma külön threadbe kerül; visszatérési pontot rögzítünk.
- HANDOVER: ugyanaz a slice új threadben folytatódik, ha a kontextus bizonytalanná válik, a beszélgetés túl hosszú/összetett, vagy a tanuló kéri.
- CLOSURE: a slice lezárható; következő slice új threadben indul.

Nincs pontosan látható hátralévő kontextuskeret. Nem várunk arra, hogy a kontextus ténylegesen elvesszen: ha fontos döntések vagy állapot már nem követhetők megbízhatóan, checkpoint és átadás szükséges. Rövid kérdés, új osztály vagy részfeladat önmagában nem indokol új threadet. A felhasználó nyitja meg az új beszélgetést.

## Handover
Váltás előtt a mentor a Docs/HANDOVER.md állapotát frissíti, szükség esetén a slice mappájában megőrzi az átadás részleteit. Rögzítendő: slice/thread ID, állapot, utolsó ellenőrzött commit SHA és branch, cél, elkészült és nyitott tételek, döntések, tanulási észrevételek, segítség mértéke, build/teszt bizonyíték, következő konkrét lépés, releváns fájlok. Nem ellenőrzött állapotot nem állítunk be igazoltként. A mentor rövid másolható indítóüzenetet ad, és jelzi a régi thread lezárását. Az új thread előbb beolvassa a repo dokumentációját, ellenőrzi a HEAD-et és összeveti az átadással. A slice closure és a thread handover két külön esemény.

## Definition of Done
- Elfogadott követelmények teljesültek, futtatás/tesztek eredménye rögzítve.
- Review megtörtént; fontos hibák javítva vagy tudatosan elhalasztva.
- A tanuló érti a lényeges döntéseket; a segítség mértéke ismert.
- Végleges kód pusholva, hivatkozások és tanulságok rögzítve.
- Közös elfogadás; következő irány nyitott vagy egyeztetett.

## Dokumentáció
A slice dokumentumai: `Docs/Slices/Sxx/Sxx_TASK.md` és `Docs/Slices/Sxx/Sxx_REVIEW.md`; csak az adott slice indulásakor/értékelésekor készülnek. A slice-azonosító a fájlnév része (pl. `S01_TASK.md`), hogy a Visual Studio `Exercises` virtuális solution mappájában egyértelműen megkülönböztethetők legyenek. A feladatleírás eredeti fájljára hivatkozunk Solution Itemként, másolat nélkül; a tanuló adja hozzá a solutionhöz. A háttérdokumentumokat nem szükséges hozzáadni. A LEARNING_MAP tématérkép, nem határidős terv; a LEARNING_LOG megfigyeléseket tartalmaz, a COOKBOOK a tényleges futtatható referenciák mutatója. A nyilvános repóba személyes, bizalmas vagy érzékeny adat nem kerül. A mentor nem állítja, hogy lokális változást lát vagy tesztet futtatott, ha ez nem történt meg.


### Review-körök követése
Minden érdemi review után a mentor az aktív slice branch-en frissíti a TASK dokumentumot: eredeti követelmények megőrzése, aktuális állapot, azonosítózott kötelező javítások, ellenőrizhető elfogadási feltételek, későbbi/opcionális tételek elkülönítése. A REVIEW az ellenőrzött commit SHA-khoz kötött körönkénti megállapítások és tanulságok naplója; a végrehajtandó feladatlista elsődleges helye a TASK. Tételek csak igazolt re-review vagy dokumentált futtatási eredmény alapján jelölhetők késznek, az igazolás típusa feltüntetendő. Érdemi checkpointnál a HANDOVER is frissül. A mentor dokumentációs commitjait az aktív munkabranchen végzi, a tanuló pull-lal szinkronizál; a main-be integrálás külön egyeztetett lépés. Az új thread az aktív branch dokumentációját és HEAD-jét ellenőrzi, nem feltételezi, hogy main az implementációs branch.
