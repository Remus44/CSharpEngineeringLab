# Aktuális handover – S01 indulás

- **Forrásbeszélgetés:** MAIN (C# Engineering Lab, 2026-11-26)
- **Következő thread:** `S01-T01`
- **Állapot:** solution és konzolos projekt létrehozva, feladatleírás az Exercises mappában elérhető; a scope közösen finomítható, a slice még nincs lezárva
- **Branch:** `main`
- **Utolsó ellenőrzött implementációs commit:** `c370812f67ace4f0c63ae5cd0a7d3214ca257d28` – solution item és feladatfájl átnevezése ellenőrizve, funkcionális kódreview még nincs
- **Utolsó ellenőrzött bootstrap commit:** `02f0edbc8126dea40e273c9ed1141a0b5df2a0cc`
- **S01 feladat dokumentációs commit:** `22c50db105f0a085f92c2a0eb11f56355abb9a9a`
- **Build / teszt:** helyi eredmény még nincs jelentve

## Kontextus és döntések

A korábbi Munka projektben elfogadott böngészős mentorálási mód érvényes. A felhasználó Visual Studióban önállóan tervezi, implementálja, buildeli, teszteli és javítja a kódot; a mentor feladatot ad, fokozatosan segít, GitHub commitot review-z és a repo tanulási dokumentációját karbantartja. Nincs CLI-agent, KB-integráció, előre rögzített tanmenet vagy nagy projekt. Az első 1–2 slice tapasztalatait felhasználjuk a módszer javítására.

Az S01 induló javaslata: kisméretű, memóriában működő tárgyaló-időpontfoglalás konzolos projektben. A cél a Core C#, OOP, kollekciók, validáció és kóddöntések feltérképezése. A részletek és elfogadási esetek: [S01/S01_TASK.md](Slices/S01/S01_TASK.md).

## Ami kész / ami még nyitott

- Kész: alapdokumentáció átolvasva; repository ellenőrizve; induló S01/S01_TASK.md rögzítve; solution és BookingLab.Console létrehozva; Exercises solution folder az eredeti feladatfájlra mutat.
- Nyitott: feladat rövid egyeztetése; foglalásmodell és működés megírása; helyi ellenőrzés; commit/push; statikus review.
- **Segítség mértéke:** eddig kizárólag feladatkijelölés és dokumentáció, gyakorlókódot a mentor nem írt.
- **Tudásfelmérés:** még nincs igazolt bizonyíték, a Learning Map állapotai továbbra is felméretlenek.

## Következő konkrét lépés

A felhasználó létrehozza az `S01-T01` threadet, ott a mentor újra ellenőrzi a repo HEAD-et és a TASK-ot. A felhasználó a már létrehozott BookingLab.Console projektben megkezdi az első sikeres foglalás és egy ütközés felismerésének implementálását. Kérdés esetén a mentor rávezet, nem veszi át az implementációt. A feladat scope-ja az első visszajelzés alapján változtatható.

A MAIN a hosszabb távú koordináció helye marad, **MAIN thread váltása nem a slice closure-je**.
