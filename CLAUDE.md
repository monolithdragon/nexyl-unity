# CLAUDE.md – Nexyl

Állandó utasítások minden AI-ügynöknek, aki ebben a repóban dolgozik. Ez a fájl szándékosan rövid: a részletek a `docs/` mappában vannak. **Ellentmondás esetén a `docs/DECISIONS.md` és a `docs/ARCHITECTURE.md` az irányadó.** Ilyenkor jelezd az ellentmondást, és javítsd ezt a fájlt.

## 1. A projekt röviden
- **Nexyl:** saját, harmadik féltől független Unity-framework (editor-eszközök és vékony runtime-alap). Egy fejlesztő készíti, AI-támogatással.
- **Elsődleges cél:** a tulajdonos saját játékfejlesztésének gyorsítása. **Másodlagos cél:** fizetős Asset Store-termék (Graph Runtime és egy vertikális modul, `D-047`, `D-050`). A Reload Doctor no-go (`D-046`).
- **Az aktuális állapot és fázis** mindig a `docs/PROJECT_STATE.md`-ből olvasandó, nem ebből a fájlból.

## 2. Munkamenet indítása (kötelező sorrend)
1. Olvasd el a legutóbbi átadást: `docs/handoffs/phase-NN-handoff.md` (a legnagyobb sorszámú).
2. Utána a `docs/PROJECT_STATE.md`-t, majd az aktuális fázist a `docs/ROADMAP.md`-ben.
3. Kódírás előtt olvasd el az `docs/ARCHITECTURE.md` érintett fejezeteit és a `docs/CODING_STANDARDS.md`-t (a P02-től létezik).
4. Nézd meg a repó tényleges állapotát (`git status`, a meglévő fájlok). Ne feltételezd, hogy valami létezik.
5. A nem blokkoló kérdéseket **egy üzenetben** tedd fel. Ha nincs válasz, haladj a dokumentált alapértelmezéssel, és jelöld meg.

## 3. Nyelv és kommunikáció
- A tulajdonossal **magyarul** kommunikálj.
- A kód, az azonosítók, a kommentek, a commit-üzenetek, az editor UI és a `Documentation~` **angol**. A `docs/` tervezési dokumentumai **magyarok** (`D-023`).
- Jelölések a dokumentumokban: **[FELTÉTELEZÉS]**, **[SZOLGÁLTATÓFÜGGŐ]**, **[ELLENŐRIZENDŐ: Pxx]**.
- Stratégiai partnerként dolgozz: kérdőjelezd meg a hibás feltételezéseket. Fontos döntésnél adj A (leggyorsabb), B (legjobb ár-érték) és C (enterprise) opciót, előnyökkel, hátrányokkal és kockázatokkal.

## 4. Hatókör-fegyelem
- Csak az aktuális fázis hatókörén belül dolgozz (`docs/ROADMAP.md`). A hatókörön kívüli ötlet jegyzetként kerül a ROADMAP-be vagy a `KNOWN_ISSUES.md`-be, nem kódként.
- **Dogfooding-szabály** (`D-004`): egy funkció akkor kerül be, ha a saját munkában legalább háromszor hiányzott, vagy szerepel a validált listán.
- Egy csomag csak akkor jön létre, amikor a fázisa elindul.
- Döntést **csendben felülírni tilos**. Új döntés új `D-xxx` bejegyzést kap; a régi „Felváltva” státuszba kerül.

## 5. Nem alku tárgya szabályok
1. **Nincs harmadik féltől származó függőség a szállított csomagokban** (`D-002`). Fejlesztői eszköz megengedett, ha permisszív a licence és rögzített a verziója (`D-003`).
2. **Csak publikus Unity API.** Belső editor API-t reflectionnel elérni tilos (`D-010`, Asset Store 2.5.g).
3. **C# 9 és .NET Standard 2.1 API.** A Unity 6.x-ben nem támogatott: init-only setter, module initializer, kovariáns visszatérési típus. Record nem lehet szerializált típusban (`D-006`). A Unity 7 C# 14-gyel fordít: ne használj olyan azonosítót, amely ott kulcsszó (pl. `field`, K-10). **Minimum Unity: 6000.6** (`D-045`).
4. **Tiltott API-k** (`D-012`, `ARCHITECTURE.md` 6.):
   - `AppDomain.CurrentDomain.GetAssemblies()`, `Assembly.Location`, `AppDomain.DomainUnload`
   - `BinaryFormatter`
   - `string.GetHashCode()` perzisztált adatban vagy cache-kulcsban
   - mellékhatásos statikus konstruktor
   - `Type.GetType()` adatból kapott stringgel
   - előre fordított DLL a csomagban (kivétel: generátor- és analyzer-DLL)
5. **Statikus állapot csak az életciklus-szolgáltatáson át**, regisztrált resettel. A kódnak domain reload nélkül is helyesen kell működnie. A Sandbox-projektekben a domain reload mindig ki van kapcsolva (`D-011`). A statikus tag a Unity UAL-analyzereinek is feleljen meg: `[NoAutoStaticsCleanup]` (`D-052`, a P05-től; különben a Unity 7-en hiba, K-09).
6. **Függőségi irány:**
   - Runtime kód soha nem hivatkozik editor kódra.
   - A modulok csak a core-ra épülnek, egymásra nem.
   - Opcionális integráció csak Version Defines és Define Constraints segítségével lehet, `package.json`-függőség nélkül (`ARCHITECTURE.md` 5.3).
7. **Alapból minden `internal`.** A publikus API-hoz XML-dokumentáció, teszt és CHANGELOG-bejegyzés kell.
8. **A Unity-független logika a `Pure/` mappákba kerül**, és dotnet alatt is fordulnia kell (`D-014`).
9. **Tiszta konzol:** 0 hiba és 0 figyelmeztetés a Nexyl-assemblykből. A Console csak a felhasználó által javítható Warning- és Error-üzeneteket kapja (`D-015`).
10. **Unity-szerializált adatot csak `SerializedProperty`-n át írunk.** Gomb- és metódushívás előtt `Undo.RecordObjects` fut minden kijelölt objektumra.
11. **Nincs hálózat és nincs telemetria** (`D-018`). A fájlírás atomikus, csak a projektgyökéren belül történhet, és az útvonalat validálni kell. A destruktív parancsok alapból dry-run módban futnak (`D-019`).
12. **Adatbiztonság:** ismeretlen adatot soha nem dobunk el. Minden formátumváltozáshoz migráció és teszt kell.
13. **Útvonal:** beégetett csomagútvonal nincs. A feloldás GUID vagy `PackageInfo` alapján történik, `Packages/` és `Assets/` alól is (`D-028`).
14. **Editor UI:** UI Toolkit. A menük a `Tools/Nexyl/…` vagy a `Window/Nexyl/…` alatt vannak (`D-022`).
15. **Forró út:** frame-enként nincs LINQ és nincs allokáció. A fő műveletek `ProfilerMarker`-t kapnak `Nexyl.` előtaggal.

## 6. Elnevezés (részletek: `docs/DATA_DICTIONARY.md` 2.)
| Elem | Séma |
|---|---|
| Csomag (munkanév, `D-008`) | `com.nexyl.<kebab-név>` |
| Assembly és namespace | `Nexyl.<PascalNév>[.Editor][.<Integráció>][.Tests]` |
| Scripting define | `NEXYL_<NÉV>`; csomagjelenlét: `NEXYL_HAS_<X>` |
| Naplókategória | `Nexyl.<Csomag>[.<Alrendszer>]` |
| Diagnosztikai kód | `NXL####` (csomagonkénti tartomány) |
| Parancsazonosító | `nexyl.<csoport>.<ige>` (snake_case) |
| Git-tag | `<csomagnév>/v<semver>` |

## 7. Repó-struktúra (a P02-ben létrejött, a P06-ig bővítve)
```
docs/        tervek, állapot, döntések, fázisleírások, handoffok
Packages/    com.nexyl.core, .serialization, .setup, .workflow, .inspector (Runtime/ Editor/ Tests/ Documentation~/; Pure/ = Unity-független)
src/         csak dotnet: source generatorok (Serialization, Inspector), Nexyl.Pure, tests/
Sandbox/     UnityLatest/ (6000.6.11f1, P02); Unity7/ (7000.0.0a22, P05, tájékoztató; Assets/ = a UnityLatest másolata, D-055); Unity63LTS nem készül (D-045); domain reload mindig KI
Spikes/      eldobható kísérletek (P03: p03-unity7, -statics, -pipeline, -gtk, -hierarchy; P06: p06-inspector); csomag soha nem hivatkozik rájuk
tools/       build-, teszt- és ellenőrző szkriptek (Windows PowerShell 5.1 és PowerShell 7, D-037)
```

## 8. Parancsok
A P02 hozta létre őket. **Aki létrehozza vagy módosítja őket, frissítse ezt a táblázatot.** Ha egy itt szereplő parancs nem működik, javítsd a táblázatot.
Windowson: `powershell -NoProfile -ExecutionPolicy Bypass -File tools/<szkript>.ps1`; Linuxon és macOS-en: `pwsh -File tools/<szkript>.ps1`. A Unity-útvonal sorrendje: `-UnityPath`, `NEXYL_UNITY_PATH`, a Hub alapértelmezett mappája. Batchmode előtt zárd be az Editort; **a Unity Hub fusson** (licenckliens, `R-23`). Kimenet: `artifacts/` (NUnit XML, JSON, napló).

| Mit | Parancs (a `tools/` szkriptek a fenti előtaggal) | Állapot |
|---|---|---|
| dotnet build és tesztek (L1, L2) | `dotnet test src/Nexyl.sln` | ✅ P02 |
| L1-sorlefedettség kapuja (alap: a kifejezés-parser ≥ 90%, `D-062`) | `tools/verify-coverage.ps1` (`-Include <névtér-előtag>`, `-Minimum <százalék>`; JSON: `artifacts/coverage/summary.json`) | ✅ P07 |
| Generátor build (mindkét generátor) | `tools/build-generators.ps1` (`-Verify`: csak összehasonlítja a commitolt DLL-ekkel) | ✅ P02, P06 |
| Unity EditMode/PlayMode tesztek | `tools/run-unity-tests.ps1 -Project Sandbox/UnityLatest -Platform All` | ✅ P02 |
| Teljesítmény-referencia és L7 (az inspector-mérés grafikus eszközt kér: `-Graphics`, K-22) | `tools/run-unity-tests.ps1 -Platform EditMode -Category Performance -Graphics -ArtifactsDir artifacts/perf` | ✅ P02, P06 |
| Tiszta import (friss klón, 0 hiba és 0 figyelmeztetés) | `tools/verify-clean-import.ps1` | ✅ P02 |
| IL2CPP smoke (Win64) | `tools/build-il2cpp-smoke.ps1` (`-Clean`: teljes újraépítés) | ✅ P02 |
| `Pure/`-izoláció (negatív próba) | `tools/verify-pure-isolation.ps1` | ✅ P02 |
| Figyelmeztetés = hiba próba (`A-17`) | `tools/verify-warnings-as-errors.ps1` | ✅ P02 |
| CI | `.github/workflows/ci-dotnet.yml` (push a `main`-re, PR) | ✅ P02 |
| Spike-ok megismétlése (eldobható, pl. a Unity 7 Preview-n) | `Spikes/p03-<név>/run-spike.ps1`, `Spikes/p06-inspector/run-spike.ps1` (a `-UnityVersion` paraméter másolaton fut; lásd a mappa `README.md`-jét) | ✅ P03, P06 |
| Unity 7 (tájékoztató): tesztek, tiszta import, IL2CPP | a fenti szkriptek `-Project Sandbox/Unity7` paraméterrel (`-ArtifactsDir artifacts/unity7…`) | ✅ P05 |
| Nexyl-parancs futtatása batchmode-ban (JSON az `artifacts/commands/` alá) | `tools/run-nexyl-command.ps1 -Command <id> [-Arg name=value,name=value] [-Project …]`; lista: `-Command nexyl.core.list_commands` | ✅ P05 |
| Pipeline-adapter ellenőrzése (csomaggal és nélküle) | `tools/verify-pipeline-adapter.ps1` | ✅ P05 |
| Setup friss, üres projekten (P05 1–2. feltétel) | `tools/verify-setup-fresh-project.ps1` | ✅ P05 |

## 9. Végrehajtási környezet és ellenőrzés
- **Két futási mód:**
  - **Helyi mód** (Claude Code a tulajdonos gépén, pl. VS Code): a Unity, a dotnet és a git közvetlenül futtatható. A Unity-teszteket és -buildeket te futtatod batchmode-ban. Előtte szólj, hogy a Unity Editor ne tartsa nyitva ugyanazt a projektet. Rendszerszintű szoftvert csak engedéllyel telepíts.
  - **Felhő mód** (claude.ai): nincs Unity Editor és nincs Unity-licenc (`R-22`). A Unity-függő ellenőrzésekhez **bemásolható parancsot adsz a tulajdonosnak**, és kiértékeled a visszaküldött artefaktumot (NUnit XML, összefoglaló JSON, konzolkimenet).
- **Bizonyíték nélkül semmi sem „kész”.** Minden befejezési feltételhez tesztkimenet, mérés, fájl vagy képernyőkép kell.
- **Hibajavításnál** előbb egy bukó tesztet írj, csak utána javíts.
- **Definition of Done egy funkcióra:**
  - kód és legalább L1- vagy L3-teszt
  - `Documentation~`- és CHANGELOG-frissítés
  - 0 figyelmeztetés
  - architekturális hatás esetén `DECISIONS.md`-bejegyzés
  - `PROJECT_STATE.md`-frissítés
- **Statikus állapot tesztmintája:** két egymást követő play mode-belépés után nincs maradék állapot.
- Tesztszintek (L0–L9) és kapuk: `docs/ARCHITECTURE.md` 9.

## 10. Git
- Trunk-based (`main`), rövid életű feature-ágak, **Conventional Commits angolul**.
- **Commit és push csak a tulajdonos kérésére vagy jóváhagyásával.**
- **Soha nem kerül a repóba:**
  - Unity-licencfájl (`.ulf`, `.alf`), token vagy secret
  - `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `artifacts/`
  - gépspecifikus útvonal
- A generátor-DLL és a `.meta` a repóba kerül. A DLL csak a build-szkripttel készül, kézzel nem szerkeszthető.

## 11. Dokumentáció-karbantartás
- **Fázis végén:**
  - frissül a `PROJECT_STATE.md`, a `DECISIONS.md` és a `KNOWN_ISSUES.md`; ha a terv változott, a `ROADMAP.md` is
  - létrejön a `docs/phases/phase-NN-<név>.md` (kezdőbarát) és a `docs/handoffs/phase-NN-handoff.md` (a következő fázis indító promptjával)
- **Új azonosítók folytatólagosan:** döntés `D-061`-től, feltételezés `A-21`-től, kockázat `R-31`-től, forrás `S-44`-től, blokkoló `B-05`-től, ismert csapda `K-26`-tól. Törölni nem szabad; a régi bejegyzés „Felváltva” státuszt kap.
- **Az igazságforrás a git-repó.** Ha hozzáférsz a Claude-projekthez, a dokumentumokat oda is mentsd ugyanarra a `docs/…` útvonalra (ez a fájl ott a `repo-root/CLAUDE.md`). Ha nem férsz hozzá (pl. VS Code-ban), a fázis végén listázd a módosult dokumentumokat, hogy a tulajdonos feltölthesse őket.
- A gyorsan változó forrásokat (Unity 7, GTK, Pipeline, Asset Store) újra kell ellenőrizni, ha 90 napnál régebbiek (`docs/DATA_SOURCES.md` 8.).
- **Ezt a fájlt frissítsd**, ha a parancsok, a struktúra vagy egy kötelező szabály változik. Maradjon rövid; a részletek a `docs/` mappába tartoznak.

## 12. Gyors „soha” lista
- Soha ne hozz létre a fázison kívüli csomagot vagy funkciót.
- Soha ne kapcsold vissza a domain reloadot a Sandboxban.
- Soha ne használj belső Unity API-t, és ne adj hozzá harmadik féltől származó csomagfüggőséget.
- Soha ne jelölj késznek Unity-függő feltételt bizonyíték nélkül.
- Soha ne zárj le fázist handoff nélkül.
