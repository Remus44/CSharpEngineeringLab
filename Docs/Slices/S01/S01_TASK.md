# S01 – Időpontfoglalás, memóriában

- Thread: `S01-T01`
- Állapot: induló feladatjavaslat, közösen finomítható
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
- Az első `A` foglalás lemondása után `A` 10:30–11:30: siker.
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
