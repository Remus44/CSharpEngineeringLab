# S01 – Időpontfoglalás, memóriában

- Thread: `S01-T01`
- Állapot: alapimplementáció elkészült; R02 utáni hibajavítás (CONTINUE)
- Aktív branch: `S01`
- Utolsó review-zott implementáció: `39c8217bb836272c19ecb989c3c2718a68f97e43`
- Részletes review: [S01_REVIEW.md](S01_REVIEW.md)
- Kiinduló branch / commit: `main` / `02f0edbc8126dea40e273c9ed1141a0b5df2a0cc`
- Témák: Core C#, OOP, kollekciók, validáció, állapotkezelés, döntések indoklása
- Nem cél: teljes alkalmazás, adatbázis, Web API, DI, async, UI

## Cél

Hozz létre saját kezűleg Visual Studióban egy `CSharpEngineeringLab` solutiont és benne egy konzolos C# projektet (javasolt név: `BookingLab.Console`). A konzolos program legyen egy egyszerű, memóriában működő **tárgyalófoglaló motor** bemutatója.

## Funkcionális elvárások

1. Lehessen egy névvel/azonosítóval megkülönböztethető tárgyalóhoz foglalást létrehozni kezdő és záró időponttal.
2. Egy tárgyalóban két aktív foglalás időintervalluma nem fedheti egymást. **A pontosan egymáshoz érő intervallumok megengedettek** (pl. 10:00–11:00, 11:00–12:00).
3. Különböző tárgyalók ugyanarra az időre foglalhatók.
4. Hibás időintervallum (zárás nem későbbi a kezdésnél) ne kerülhessen a foglalások közé.
5. Egy meglévő foglalás azonosító alapján lemondható; a felszabadult idő újra foglalható.
6. Legyen mód az aktív foglalások lekérdezésére, legalább tárgyalónként, időrendben.
7. A sikertelen műveletekből is derüljön ki a hiba oka; a pontos API-t, típusokat és hibakezelési stratégiát te választod.

## Ellenőrzési esetek

A konzolprogrammal vagy saját tesztekkel mutasd be legalább ezeket:
- `A` tárgyaló 10:00–11:00: siker.
- `A` tárgyaló 10:30–11:30: elutasítás (ütközés).
- `A` tárgyaló 11:00–12:00: siker (szomszédos időszak).
- `B` tárgyaló 10:30–11:30: siker (másik erőforrás).
- Az első `A` foglalás lemondása után `A` 10:00–11:00: siker (a 11:00–12:00 foglalás megmarad). Az `A` 10:30–11:30 továbbra is elutasítandó. (R02 dokumentációs korrekció: az eredeti sikerelvárás ellentmondott az átfedési szabálynak.)
- 12:00–12:00 vagy 13:00–12:00: elutasítás (hibás intervallum).
- Nem létező foglalás lemondása: kezelhető, ismert eredmény.

Az ellenőrzéshez használhatsz rögzített dátumot; időzónakezelés nem része a feladatnak.

## Korlátok és önálló döntések

- Ne használj adatbázist vagy külső csomagot. Egy konzolos projekt elegendő.
- Ne építs fölösleges rétegeket, patterneket vagy generikus keretrendszert.
- Az osztályok, rekordok, kollekciók, metódusszignatúrák, hibajelzés és a programstruktúra **a te döntéseid**.
- Nem kell előzetesen „tankönyvi” megoldást kitalálni: először működő kód, utána review/refaktor.
- Opcionális továbblépés csak közös döntés alapján, nem része a mostani DoD-nak.

## Első konkrét lépés

Visual Studióban hozd létre a solutiont és a Console App projektet; tervezd meg a minimális foglalásmodellt és az azt kezelő típust; implementáld az első sikeres foglalás és egy ütközés ellenőrzését. Utána bővíts a fenti esetekre.

## Review és elfogadás

Push után add meg a branch-et és commit SHA-t. A mentor statikus review-t készít: működési problémák, jó döntések, minőségi javítások és opcionális alternatívák. A lokális build/futtatás eredményét a tanuló jelzi. Closure csak az elfogadási esetek, a review, a dokumentált bizonyíték és a közös elfogadás után.


## Aktuális teendők – R02 / javítási csomag 01 (2026-12-01)

Az önálló funkcionális alap elkészült, a törlés és időrendi listázás implementálva. A review statikus; teljes helyi build és elfogadási tesztsor még nincs dokumentálva. A slice nyitott.

### Kötelező, most végrehajtandó javítások

- [ ] **B04 – Tulajdonos ellenőrzése:** a törlési üzleti művelet ellenőrizze az aktuális felhasználó és a foglalás tulajdonosának egyezését. Más felhasználó ismert szoba/ID párral se törölhessen foglalást; az állapot maradjon változatlan. Ez a szimulált felhasználói identitás ellenőrzése, nem valódi autentikáció.
- [ ] **B05 – Biztonságos törlés:** létező tárgyaló, de hiányzó foglalás esetén a service közvetlen hívása se dobjon váratlan kivételt. A visszatérési érték tükrözze a tényleges törlést. Ismételt törlés kezelhető sikertelenség.
- [ ] **B02 – Intervallum-validáció:** a BookingService közvetlen hívásakor is utasítsa el a zárás <= kezdés esetet; a kollekció ne változzon. Az érvényes szomszédos foglalás továbbra is sikeres.
- [ ] **B06 – ID-generálás:** egyszerű, véletlenszerűségtől független, alkalmazásszinten egyedi és a foglalás élettartama alatt változatlan azonosító; ne legyen újrapróbálkozási ciklus. A törölt azonosító ne kerüljön újra kiosztásra az adott futás során.

Javasolt sorrend: B04, B05, B02, B06. Az implementáció a tanuló döntése; mentor szükség esetén rávezet.

### Ellenőrzés a csomag után

- [ ] Saját foglalás törölhető, a listából eltűnik, az időpont újrafoglalható.
- [ ] Más felhasználó foglalása ismert azonosítóval sem törölhető.
- [ ] Hibás input, nem létező és már törölt ID kezelhető.
- [ ] Service közvetlen hívásával hibás intervallum nem tárolható.
- [ ] Több tárgyalóban, törlés és új foglalás után sincs azonosítóütközés.
- [ ] Helyi build/futtatás eredménye és commit SHA jelentve; mentor re-review.

### Későbbi kör – még nem az aktuális csomag

- Kötelező closure előtt: sikertelen üzleti műveletek okának megkülönböztetése (jelenlegi bool kevés); az eredeti elfogadási esetek végigfuttatása.
- Minőségi review/refaktor: redundáns duplikációellenőrzés, felesleges ToList és ismételt keresések, használatlan paraméterek és kommentelt kód, nullability, célzott kivételkezelés, modell/kollekció módosíthatósága, tulajdonos konzisztenciája létrehozáskor, tárgyalónkénti teljes lekérdezés szükségességének tisztázása.
- Tanulási témák: HashSet és objektumegyenlőség, referencia-szemantika, LINQ deferred execution, kollekcióválasztás, állapotkezelés, eredménymodellezés.
- A HashSet/Dictionary szerkezetet és a bool eredményt az első javítási csomagban egyelőre megtartjuk. Nem kötelező új réteg, interface vagy pattern.
