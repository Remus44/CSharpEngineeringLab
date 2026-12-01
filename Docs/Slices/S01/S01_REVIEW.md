# S01 – Review napló

Thread: S01-T01 | Branch: S01 | Állapot: CONTINUE, slice nyitott.

## R01 – 2026-11-30
- Ellenőrzött commit: `60b950e0434ad65e388d4b17c45e36e92cdda4e2` (statikus diff review).
- GOOD: BookingService elkülönítése, természetes MeetingRoom–Appointment kapcsolat, LINQ szűrés, csoportosított lekérdezés, EmailValidator, felhasználóváltás, helyes szigorú átfedési feltétel érvényes intervallumokra.
- B01: sikertelen felhasználóváltás null aktuális felhasználót hagyhatott; R02-ben a kötelező újrapróbálkozás megakadályozza a null értékkel menübe jutást.
- B02: intervallum-validáció csak a konzolos bevitelben; nyitott.
- B03: ID alapértelmezett 0; R02-ben kiosztás megvalósult, de B06 nyitott.
- IMPROVE: redundáns duplikációvizsgálat, Count helyett Any, időrendi lista, bool hibajelzés, felesleges paraméter, általános catch, Program.cs tagolása.
- LEARN: HashSet egyenlőség, referenciák; GetAppointments új kollekciót hoz létre, de az objektumok közösek. Törölni az eredeti kollekcióból kell.

## R02 – 2026-12-01
- Ellenőrzött commit: `39c8217bb836272c19ecb989c3c2718a68f97e43` (Program.cs, BookingService.cs, Generator.cs, Appointment.cs, MeetingRoom.cs statikus review).
- GOOD: ListAppointments újrafelhasználása, DeleteAppointment kiszervezése, TryParse, ID-ütközés felismerése, felhasználóváltás javítása, OrderBy, eredeti kollekcióból törlés, Any.
- B04 (nyitott): Program.cs csak szoba/ID szerint keres; BookingService.DeleteAppointment nem kap felhasználói identitást. Más felhasználó foglalása ismert szoba/ID alapján törölhető. A listázás szűrése nem helyettesíti a műveleti ellenőrzést.
- B05 (nyitott): DeleteAppointment First hívása létező szoba, hiányzó ID esetén kivételt dobhat közvetlen service-hívásnál; Remove eredményét figyelmen kívül hagyja.
- B06 (nyitott): Random.Next(1,1000) 999 érték; telített tárgyalónál végtelen újrapróbálkozás, egyediség csak szobán belül. Cél: egyszerű alkalmazásszintű azonosítás.
- B02 továbbra is nyitott. B01 a menübe visszajutás szempontjából javított; sikertelen váltáskor nincs visszalépés az előző felhasználóhoz, ez jelenleg nem külön követelmény.
- Időrendi listázás a felhasználó saját foglalásaira megvalósult a konzolban; az összes aktív tárgyalófoglalás lekérdezésének értelmezése még tisztázandó.
- Minőségi és tanulási tételek: lásd TASK későbbi körét. A konkrét javítási követelmények egyetlen aktuális listája: [S01_TASK.md](S01_TASK.md).
- Dokumentációs hiba: az eredeti újrafoglalási teszt a megmaradó szomszédos foglalással ütközött; TASK javítva.
- Bizonyíték: a tanuló beszámolója szerint a funkcionális alap működik; a mentor nem futtatott buildet vagy tesztet, a teljes elfogadási tesztsor nincs dokumentálva.
- Segítség: kezdeti kód önálló, internetes segédletekkel; a mentor review-t és rávezető tanácsokat adott, gyakorlókódot nem módosított. A törlés utáni változat már review-visszajelzések ismeretében készült.
- Mérföldkő: alapimplementáció elfogadva mint tanulási kiindulópont, nem DoD vagy slice closure.
