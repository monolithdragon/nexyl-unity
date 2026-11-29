# Átadás: PHASE 07 → PHASE 08

**Kinek szól:** a következő, külön chatben dolgozó AI-nak (és a tulajdonosnak).
**Dátum:** 2026-11-29 · **Előző fázis:** P07 – Inspector C2 és 2. hullám (a kód kész; a P06 4. és a P05 4. feltétele nyitott, mert még nincs játékprojekt) · **Következő:** P08 – Graph Runtime MVP

---

## 0. Kontextus egy bekezdésben
A Nexyl egy egyszemélyes, AI-támogatással fejlesztett, harmadik féltől független Unity-framework. A P07 a `com.nexyl.inspector`-t 0.2.0-ra emelte:
- **Kifejezések** (`"@..."`, `D-062`): saját, kódfuttatás nélküli nyelv; a parser L1-lefedettsége 99,7%.
- **`[ShowInInspector]`** property-kre és nem szerializált tagokra, valódi Undóval, rejtett Undo-proxyval (`D-063`, `D-064`).
- **Paraméteres `[Button]`.**
- **Beágyazott `[Serializable]` osztályok tagjainak attribútumai** (`D-065`).
- **A 2. hullám kilenc attribútuma** (FR-INS-08).
- **Az NFR-04 újramérve** a teljes C2-csővel.

A P08 témája a fizetős zászlóshajó technikai magja: a Graph Runtime. A korábbi chatek tartalma nem érhető el; az igazságforrás a repó `docs/` mappája és a `CLAUDE.md`.

## 1. Kötelező olvasási sorrend
1. Ez a fájl.
2. `CLAUDE.md` (a repó gyökerében; a Claude-projektben a `repo-root/CLAUDE.md` útvonalon)
3. `docs/PROJECT_STATE.md`
4. `docs/phases/phase-07-inspector-c2.md` (különösen 3., 4., 6. és 7. fejezet)
5. `docs/ROADMAP.md`: 2. fejezet, P08 és 3. fejezet
6. `docs/DECISIONS.md`: index, `D-002`, `D-010`, `D-012`, `D-020`, `D-032`, `D-045`, `D-047`, `D-050`, `D-052`, `D-061`…`D-065`, 3. fejezet (`A-06`, `A-07`, `A-10`, `A-18`)
7. `docs/KNOWN_ISSUES.md`: `R-02`, `R-28`, `R-29`, `U-01`, `U-09`, `K-02`, `K-03`, `K-14`, `K-25`…`K-27`
8. `docs/ARCHITECTURE.md` (5., 7.6, 8.9, 9. fejezet), `docs/CODING_STANDARDS.md`, `docs/REQUIREMENTS.md` (FR-GR-01…05, NFR-04), `docs/DATA_DICTIONARY.md`
9. `Spikes/p03-gtk/README.md` (a GTK-spike: importer, runtime-modell), `docs/DATA_SOURCES.md` 8. fejezet (a 90 napos forrásfrissítés)

## 2. Kötelező szabályok (a korábbiak mellett, a P07 tanulságaival)
1. **A `CLAUDE.md` 5. fejezete és a `CODING_STANDARDS.md` minden szabálya.**
2. **Mindkét Sandbox tesztje lefut minden kódváltozás után.** A P07-ben a 7-es fordító két olyan hibát fogott meg, amelyet a 6.6 nem:
   - `Type.IsSerializable` (SYSLIB0050, K-27);
   - a nullable-annotáció (K-24).
3. **Forró út:**
   - Frame-enként nincs allokáció és nincs reflection (K-25). A Graph tick 1 000 csomópontnál legfeljebb 0,5 ms és 0 alloc (NFR-04).
   - `IReadOnlyList`-en index-ciklus.
   - A `SerializedObject.targetObjects` minden hívásnál új tömböt ad: ha a forró úton kell, gyorsítótárazd (P07-T06).
4. **A Unity „fake null”-ja** (K-26): Undo és deszerializáció után a null `Object`-mező nem C#-`null`. Cast előtt Unity `== null` vizsgálat kell.
5. **Statikus tag:** típusszintű `[NoAutoStaticsCleanup]` és regisztrált reset (`D-052`). A teszt adatforrása statikus metódus, ne mező.
6. **Unity-szerializált adatot csak `SerializedProperty`/`IValueSource` ír.** A Graph-asset szerkesztése is Undóval történik. A GTK csak külön Editor assemblyben lehet (`D-047`, R-02).
7. **Adatból kapott stringgel nincs típuskeresés** (`D-012`). A kifejezésnyelv mintája (`ExpressionSafetyScanTests`) a Graph adatvezérelt részeire is követendő.
8. **A commit a tesztek sikeréhez kötve.** Push csak a tulajdonos kérésére; a globális git-konfigurációt ne módosítsd (K-07).

## 3. Aktuális állapot
- **Csomagok:**
  - `com.nexyl.core` 0.2.0, `com.nexyl.serialization` 0.2.0 (változatlan);
  - `com.nexyl.setup` 0.1.0, `com.nexyl.workflow` 0.1.0 (változatlan);
  - `com.nexyl.inspector` **0.2.0**.
- **Tagek:** a P05 négy tagje fent van az originen. Helyben: `com.nexyl.inspector/v0.1.0` és `com.nexyl.inspector/v0.2.0`. A `main` a P06 végéig pusholva van; a P07 commitjai nincsenek (a tulajdonos kéri).
- **Tesztek:**
  - dotnet 371 + 20;
  - Unity EditMode 203 és PlayMode 6 a 6.6-on és a 7-en;
  - teljesítmény 11.
  - Bizonyítékok: `docs/phases/phase-07-inspector-c2.md` 3. fejezet.
- **Gép:** Windows 11; Unity 6000.6.11f1 és 7000.0.0a22 (a Unity 7 béta még nem jelent meg, S-44); .NET 10.0.404; Windows PowerShell 5.1. A batchmode-hoz a Unity Hubnak futnia kell (R-23).

## 4. PHASE 08 feladatlista (javaslat; a `ROADMAP.md` P08 alapján)
| # | Feladat | Elfogadás |
|---|---|---|
| P08-T00 | **Indítás:** a 6. fejezet kérdései egy üzenetben; forrásfrissítés (GTK, Unity 7 béta, 6.7 LTS; `DATA_SOURCES.md` 8.); a `D-050` (vertikális modul) megerősítése; a P06 4. és a P05 4. feltételének átvétele | Kérdések feltéve, alapértelmezések a `DECISIONS.md`-ben (`D-066`-tól) |
| P08-T01 | **A runtime-modell terve:** csomópont-, port- és élmodell `[SerializeReference]`-szel (FR-GR-05, `D-020`); stabil azonosítók; formátumverzió és migrációs horog | Döntés (`D-066`-tól), `DATA_DICTIONARY`-bejegyzés |
| P08-T02 | **Csomagváz:** `com.nexyl.graph` (runtime), `Nexyl.Graph.Editor` és a GTK-integráció külön Editor assemblyben (`D-047`) | Tiszta import 0/0 mindkét verzión |
| P08-T03 | **FR-GR-01 import:** `ScriptedImporter` és `GraphDatabase.LoadGraphForImporter` → runtime-asset (U-09, K-14) | L3: import, újraimport, hibás gráf diagnosztikával |
| P08-T04 | **FR-GR-02 executor:** allokációmentes tick, determinisztikus sorrend, `ProfilerMarker` | L1 (Pure: sorrend), L7: 1 000 csomópont legfeljebb 0,5 ms és 0 alloc |
| P08-T05 | **FR-GR-03 debug-kiemelés** play mode-ban (a K-03 miatt nem a GTK vizualizációs API-jára építve) | L3 / képernyőkép |
| P08-T06 | **Minta-gráf, IL2CPP build** mindkét verzión | ROADMAP P08 befejezési feltételei |
| P08-T07 | **Saját játék** (a P06 4. és a P05 4. feltétele), ha a projekt létezik | ROADMAP P06 4. és P05 4. |
| P08-T08 | **Zárás:** dokumentumok, CHANGELOG, `com.nexyl.graph` 0.1.0, tag, `phase-08` leírás és handoff | ROADMAP 2. fejezet, „Zárás” |

## 5. A PHASE 08 befejezési feltételei
A `ROADMAP.md` P08 feltételei:
- egy minta-gráf szerkeszthető, importálható és futtatható a 6.6-on és a legújabb verzión;
- a tick 1 000 csomópontnál legfeljebb 0,5 ms és 0 alloc;
- az IL2CPP build zöld;
- a debug-kiemelés működik.

Ezekhez jön a két átvett feltétel, ha a játékprojekt elkészül: a P06 4. (a saját játék egy éles komponense Nexyl-attribútumokkal) és a P05 4. (2 hét használat, a fájdalomnapló újramérése).

## 6. A fázis elején egy üzenetben feltenni (egyik sem blokkoló)
| # | Kérdés | Alapértelmezés, ha nincs válasz |
|---|---|---|
| 1 | Elkészült-e a saját játék projektje? Ha igen, mi az útvonala (`file:` telepítés, `D-061` 1.)? | A P06 4. és a P05 4. feltétele nyitva marad |
| 2 | Pusholható-e a P07 (`main` és a két `com.nexyl.inspector` tag)? | A tulajdonos dönt |
| 3 | Marad-e a dialógus- és narratívagráf mint első vertikális modul (`D-050`, R-29)? A P08 runtime-modelljének ezt kell kiszolgálnia | Marad (`D-050`) |
| 4 | Kell-e a Graph-asset szerkesztéséhez a Nexyl Inspector (kifejezések a csomópontokon)? | Nem a P08-ban; a csomópontadatok Unity-szerializációval, a Nexyl Inspector opcionális |
| 5 | Megjelent-e a Unity 7 béta vagy a 6.7 LTS? | A `Sandbox/Unity7` a 7000.0.0a22-n marad; a minimum 6000.6 (`D-045`) |

## 7. A tulajdonos teendői
1. Push a kérésedre: `git push origin main --tags`.
2. Ha elkészült a játékprojekt: add meg az útvonalát. A csomagok `file:` hivatkozással kerülnek a `Packages/manifest.json`-ba, például `"com.nexyl.inspector": "file:C:/…/Nexyl/Packages/com.nexyl.inspector"`, és ugyanígy a core, a workflow és a setup.
3. Két hétig vezesd a fájdalomnaplót (`docs/phases/phase-05-setup-workflow.md`, T06 sablon).

## 8. Amit NE csinálj a P08-ban
- Ne kezdj vertikális modult (P09), saját szerializálót (C3, P10), publikus drawer API-t (P12) vagy Hierarchy-kódot (P11).
- Ne építs a GTK vizualizációs API-jára (K-03), és ne hivatkozz rá runtime assemblyből (`D-047`).
- Ne érj el belső Unity API-t reflectionnel (`D-010`); ne keress típust adatból kapott stringgel (`D-012`).
- Ne adj ki nyilvános csomagot (`D-049`), és ne adj hozzá harmadik féltől származó függőséget (`D-002`).
- Ne kapcsold vissza a domain reloadot, és ne némítsd el a UAL-t.
- Ne zárd le a fázist handoff nélkül.

## 9. Ellenőrizendő a P08-ban
- A GTK API-ja a 6.6 és a 7 között (`A-07`, R-02); a `Spikes/p03-gtk` újrafuttatása az első napon.
- A Unity 7 bétáján a `Sandbox/Unity7`, a P03 spike-jai és a `Spikes/p06-inspector` (`A-06`, `A-10`, K-23), ha megjelent.
- A 6.7 LTS esetén a minimum (`D-045`).

Az eredmények a `DECISIONS.md` 3. fejezetébe kerülnek, dátummal.

## 10. A fázis végén kötelező
1. Frissíteni:
   - `PROJECT_STATE.md`;
   - `DECISIONS.md` (új döntések `D-066`-tól);
   - `KNOWN_ISSUES.md` (új csapdák `K-28`-tól);
   - a `ROADMAP.md`-t, ha a sorrend változik;
   - a `CLAUDE.md` parancstábláját és struktúráját (új csomag: `com.nexyl.graph`).
2. Létrehozni: `docs/phases/phase-08-graph-runtime.md` (kezdőbarát) és `docs/handoffs/phase-08-handoff.md` (a következő fázis indító promptjával).
3. CHANGELOG, verzióemelés és tag.
4. A módosult dokumentumok listáját átadni a tulajdonosnak a Claude-projektbe való feltöltéshez.

## 11. Bemásolandó indító prompt a PHASE 08 chathez

```text
PHASE 08 – Graph Runtime MVP (Nexyl) – helyi mód, VS Code

A Nexyl projekt PHASE 08-át kezdjük. Claude Code-ként a gépemen futsz, a repó gyökerében (monolithdragon/nexyl-unity, main ág). Itt van a CLAUDE.md és a docs/ mappa: ezek az igazságforrások, a korábbi chatek tartalmát nem látod.

1. Olvasd el ebben a sorrendben: docs/handoffs/phase-07-handoff.md, CLAUDE.md, docs/PROJECT_STATE.md, docs/phases/phase-07-inspector-c2.md, docs/ROADMAP.md (2. fejezet, P08 és 3. fejezet), docs/DECISIONS.md (index, D-002, D-010, D-012, D-020, D-045, D-047, D-050, D-052, D-061…D-065, 3. fejezet), docs/KNOWN_ISSUES.md, Spikes/p03-gtk/README.md. A CLAUDE.md és a docs/CODING_STANDARDS.md szabályai kötelezőek.
2. Nézd meg a repó és a környezet tényleges állapotát, csak olvasó parancsokkal: git status, git log és git tag (fent van-e a P07); a telepített Unity-editorok (megjelent-e a Unity 7 béta vagy a 6.7 LTS); a .NET SDK; fut-e a Unity Hub. Frissítsd a gyorsan változó forrásokat (GTK, Unity 7, 6.7 LTS; DATA_SOURCES.md 8.). Futtasd le a meglévő ellenőrzéseket (dotnet test src/Nexyl.sln; tools/verify-coverage.ps1; tools/run-unity-tests.ps1 -Platform All a Sandbox/UnityLatest és a Sandbox/Unity7 projekten; a teljesítménytesztek -Category Performance -Graphics kapcsolóval; Spikes/p03-gtk/run-spike.ps1), hogy lásd, a kiindulás zöld-e. Rendszerszintű szoftvert ne telepíts az engedélyem nélkül.
3. Egy üzenetben tedd fel a handoff 6. fejezetének azon kérdéseit, amelyekre a felmérés nem adott választ. Amire nem válaszolok, arra a dokumentált alapértelmezés érvényes; ezt jelöld a DECISIONS.md-ben.
4. Plan mode-ban vagyunk: készíts tervet a P08-T00…T08 feladatokra (sorrend, időkeret, érintett csomagok és assemblyk, futtatandó parancsok, kockázatok, és melyik lépés melyik befejezési feltételt bizonyítja). A T01 a runtime-modell terve legyen ([SerializeReference], stabil azonosítók, formátumverzió, a GTK-tól független runtime). Várj a jóváhagyásomra.
5. Jóváhagyás után hajtsd végre a feladatokat, szigorúan a P08 hatókörén belül (handoff 8. fejezet). Helyi módban a Unity batchmode-ot te futtatod a tools/ szkriptekkel. Szólj előtte, ha be kell zárnom a Unity Editort.
6. Minden lezárt feladat után készíts egy commitot (Conventional Commits, angolul), csak sikeres tesztek után. Pusholni csak a kérésemre szabad.
7. A fázis akkor kész, ha a ROADMAP.md P08 befejezési feltételei és a handoff 5. fejezete teljesülnek. Mindegyikhez adj bizonyítékot: a parancsot, a kimenetet és az artefakt útvonalát.
8. Zárásként frissítsd a PROJECT_STATE.md, DECISIONS.md és KNOWN_ISSUES.md fájlt, szükség esetén a ROADMAP.md-t és a CLAUDE.md parancstáblázatát és struktúráját; CHANGELOG, verzióemelés és tag. Hozd létre a docs/phases/phase-08-graph-runtime.md és a docs/handoffs/phase-08-handoff.md fájlt, benne a következő fázis indító promptjával. Listázd a módosult dokumentumokat, hogy feltölthessem őket a Claude-projektbe.
9. Végül foglald össze: mi készült el, a befejezési feltételek állapota bizonyítékkal, az új döntések, a nyitott kérdések, és a következő fázis pontos indítása.
```
