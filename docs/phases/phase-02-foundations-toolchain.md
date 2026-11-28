# PHASE 02 – Fejlesztői alapok és toolchain

**Állapot:** kész (2026-11-28) · **Előző:** P01 · **Következő:** P03 · **Repó:** `monolithdragon/nexyl-unity`, `main`

## 1. Mi volt a cél, egyszerűen

A P01 megtervezte a Nexylt; a P02 felállította a **műhelyt**, amelyben a további csomagok készülnek. Ennek a részei:
- egy git-repó és egy szabálygyűjtemény
- egy Unity-próbaprojekt (Sandbox)
- az első alapcsomag (`com.nexyl.core`) öt alapfunkcióval
- a kódgenerátor eszközlánca
- automatikus tesztek, és egy CI, amely minden pushnál lefut

A fázis végére minden ellenőrzés **egy paranccsal** futtatható, és géppel olvasható eredményt ad.

## 2. Fogalmak röviden (kezdőknek)

| Fogalom | Mit jelent itt |
|---|---|
| **Sandbox** | Fejlesztői Unity-projekt (`Sandbox/UnityLatest`). A csomagokat `file:` hivatkozással, másolás nélkül, közvetlenül a repóból tölti be. |
| **Domain reload ki** | Play mode-belépéskor a Unity nem tölti újra a kódot, így a statikus változók megtartják az értéküket. A Nexylnek ilyenkor is helyesen kell működnie, ezért a Sandboxban ez mindig ki van kapcsolva. |
| **Életciklus-szolgáltatás** | A `NexylLifecycle`-ban minden statikus állapot regisztrál egy „resetet”, amely minden play mode-belépéskor lefut. |
| **`Pure/` mappa** | Unity-független kód. A `dotnet` Unity nélkül is lefordítja és teszteli, ezért gyors és a CI-ben is fut. |
| **Source generator** | Fordításkor kódot író Roslyn-bővítmény (DLL). Most csak egy „hello world” típust generál, de a P10-es szerializáló erre épül. |
| **IL2CPP** | A Unity C#-ból C++-t készítő buildje. Itt derül ki, ha valami csak az editorban működik. |
| **L1–L5** | Tesztszintek: L1 tiszta dotnet, L2 generátor, L3 EditMode, L4 PlayMode, L5 IL2CPP build (`ARCHITECTURE.md` 9.). |

## 3. Mi készült el

### 3.1 `com.nexyl.core` 0.1.0
| Funkció | Típus(ok) | Lényeg |
|---|---|---|
| FR-CORE-04 stabil hash | `StableHash` | FNV-1a 64 bit UTF-8-on, allokációmentes, fagyasztva (`D-039`) |
| FR-CORE-02 diagnosztika | `Diagnostic`, `DiagnosticLocation`, `Severity`, `DiagnosticCodes` | `NXL####` kódok; core-kódok: NXL0101, 0102, 0201, 0301 |
| FR-CORE-01 naplózás | `NexylLog`, `ILogSink`, `RingBufferLogSink`, `RotatingFileLogSink`, Console-sink | A Console csak Warning és Error szintet kap; a fájlnapló a `Logs/Nexyl/` mappába kerül, 5 MB × 5 fájllal; letiltott szinten nincs allokáció (`D-040`) |
| FR-CORE-03 életciklus | `NexylLifecycle`, `LifecycleHooks` (`Compat/`) | Reset minden play mode-belépéskor; kódkiürítés előtti callback (6.5+: `[OnCodeUnloading]`, 6.3–6.4: `AssemblyReloadEvents`) |
| FR-CORE-05 útvonal | `NexylPackagePaths` (editor) | `Packages/` alól `PackageInfo` alapján, `Assets/` alól marker-GUID alapján |

### 3.2 `com.nexyl.serialization` 0.1.0 (csak a toolchain)
- A generátor-DLL a `Runtime/Analyzers/` mappában van (`D-041`), és csak a `Nexyl.Serialization`-re hivatkozó assemblykben generál kódot.
- A generátor maga is ellenőrzi a hivatkozást, és nem használ module initializert.
- A DLL commitfüggetlenül és platformfüggetlenül reprodukálható (K-08).

### 3.3 Eszközök
| Parancs (Windows: `powershell -NoProfile -ExecutionPolicy Bypass -File …`) | Mire |
|---|---|
| `dotnet test src/Nexyl.sln` | L1 és L2 tesztek |
| `tools/run-unity-tests.ps1 -Platform All` | L3 és L4 tesztek; NUnit XML és `summary.json` az `artifacts/unity/` mappában |
| `tools/build-generators.ps1 [-Verify]` | Generátor-DLL build, illetve -Verify esetén annak ellenőrzése |
| `tools/build-il2cpp-smoke.ps1 [-Clean]` | IL2CPP player build és smoke |
| `tools/verify-clean-import.ps1` | Friss klón megnyitása, 0 hiba és 0 figyelmeztetés |
| `tools/verify-pure-isolation.ps1` | Negatív próba: Unity-hivatkozás a `Pure/` mappában |
| `tools/verify-warnings-as-errors.ps1` | A `csc.rsp` hatásának próbája |

A szkriptek a Windows PowerShell 5.1-en és a pwsh 7-en is futnak (`D-037`). Batchmode alatt **a Unity Hubnak futnia kell**, mert a licenc a Hub licenckliensén át jön (`R-23`).

## 4. Befejezési feltételek és bizonyítékok

Az `artifacts/` mappa gitignore-olt; a lenti kivonatok a 2026-11-28-i futásokból származnak. Az utolsó kódállapot a `66b7c3d` (a zárás commitja előtt).

| # | Feltétel | Parancs | Kimenet (kivonat) | Artefakt |
|---|---|---|---|---|
| 1 | Friss klón → a Sandbox megnyitása → 0 hiba és 0 figyelmeztetés | `tools/verify-clean-import.ps1` | `commit=25c7a41 unity=6000.6.11f1 exit=0 import=24,5s` · `compilerErrors=0 compilerWarnings=0 consoleErrors=0 consoleWarnings=0 exceptions=0` · `Clean import: PASSED`; mind a 10 Nexyl-assembly nulláról fordult, az import egyetlen követett fájlt sem módosított | `artifacts/verify/clean-import.json`, `clean-import.log` |
| 2 | `dotnet test` zöld lokálisan és a CI-ben | `dotnet test src/Nexyl.sln`; CI: `ci-dotnet` | Lokálisan: `Passed: 82` (Pure) és `Passed: 7` (Generator). CI a `main` ágon: success, run 46158548178 (`66b7c3d`) és 46157770243 (`25c7a41`) | `artifacts/test-results/*.trx`; https://github.com/monolithdragon/nexyl-unity/actions/runs/46158548178 |
| 3 | UTF EditMode és PlayMode zöld, egy paranccsal, XML az `artifacts/`-ban | `tools/run-unity-tests.ps1 -Platform All` | `[EditMode] exit=0 result=Passed total=17 passed=17` · `[PlayMode] exit=0 result=Passed total=5 passed=5` · `Unity tests: PASSED`; bukó teszttel a kilépési kód 1 (ellenpróba) | `artifacts/unity/editmode-results.xml`, `playmode-results.xml`, `summary.json` |
| 4 | A generátor egy paranccsal épül; a generált kód csak a hivatkozó assemblyben jelenik meg | `tools/build-generators.ps1`; L2: `dotnet test`; L3: a fenti futás | `Generator build: sha256=5a0b5452… upToDate=True` · L3 pozitív: `GeneratorScopeTests` (2 teszt); L3 negatív: `GeneratorScopeProbeTests` (2 teszt). A Bee-paraméterek szerint csak a `Nexyl.Serialization`, a `Nexyl.Serialization.Editor.Tests` és a `Nexyl.Sandbox.GeneratorSmoke` kap analyzert | `artifacts/generators/build.json`; `editmode-results.xml` |
| 5 | Az IL2CPP build lefut, és a generált kód működik | `tools/build-il2cpp-smoke.ps1 -Clean` | `build exit=0 (93,4s) il2cpp=True player exit=0` · `NEXYL_SMOKE_OK backend=IL2CPP assembly=Nexyl.Sandbox.GeneratorSmoke hello="Hello from Nexyl.Serialization.Generator in Nexyl.Sandbox.GeneratorSmoke"` · a build 0 hibát és 0 figyelmeztetést jelzett | `artifacts/il2cpp/summary.json`, `build.log`, `player.log` |
| 6 | FR-CORE-03: két egymást követő play mode-belépés után nincs maradék állapot | a 3. sor futása | `LifecyclePlayModeTests.TwoPlayModeEntries_RegisteredStaticState_IsResetEachTime: Passed`. A teszt menete: 99 → belépés → 0 → 42 → kilépés (42 marad, tehát nem volt domain reload) → belépés → 0. Ezen felül `ScriptReload_RunsCodeUnloadingCallbacks: Passed` | `artifacts/unity/editmode-results.xml` |
| 7 | Unity-hivatkozás a `Pure/`-ban elbuktatja a dotnet buildet | `tools/verify-pure-isolation.ps1` (lokálisan és a CI-ben is) | `baseline=0 probe=1 (CS0246) restored=0 probeRemoved=True` · `Pure isolation: PASSED` | `artifacts/verify/pure-isolation.json`, `pure-isolation.log` |
| 8 | `A-14`, `A-15`, `A-17` igazolva vagy cáfolva, a `DECISIONS.md` frissítve | lásd a jobb oldali oszlopot | `A-15` ✔ (`file:` relatív a `Packages/`-hoz, T05) · `A-17` ✔ (`verify-warnings-as-errors`: CS0219 és CS8600 hiba lett, `D-042`) · `A-14` ✔ (git URL `?path=` és `#com.nexyl.core/v0.1.0`, `source: git`, hash `e6973e3`, 0/0) | `DECISIONS.md` 3. fejezet; `artifacts/verify/warnings-as-errors.json`, `artifacts/t13/open.log` |

**Fenntartás (`D-036`):** az 1., 3., 5. és 6. feltételt a tulajdonos döntése szerint a 6000.6.11f1-en igazoltuk, nem a 6.3 LTS-en. A 6.3-as ismétlés a P03 0. lépése (`R-24`).

## 5. Eltérések a tervtől (mind dokumentálva)

| Eltérés | Ok | Döntés |
|---|---|---|
| A Sandbox `UnityLatest` (6000.6.11f1), nem `Unity63LTS` | Nincs 6.3 a gépen; a tulajdonos a telepített eszközöket választotta | `D-036` |
| A szkriptek a PowerShell 5.1-en futnak, nem a pwsh 7-en | Nincs pwsh 7 a gépen | `D-037` |
| A repó neve `nexyl-unity` | A `monolithdragon/nexyl` egy másik projekt | `D-038` |
| A repó nyilvános | A privát repóban a GitHub Actions számlázási hiba miatt nem indult el | `D-043` (felváltja a `D-038` láthatósági részét) |
| A generátor-DLL a `Runtime/Analyzers/` mappában van, nem a csomaggyökérben | Csak az asmdef mappájában korlátozza a Unity a hatókört | `D-041`, `ARCHITECTURE.md` 11. javítva |
| A kategóriaszintek mentése és az ambiens `runId` a P04-ben jön | Ezek a beállítás-szkópokhoz és a parancsréteghez tartoznak | `D-040` |

## 6. Teljesítmény-referencia (`A-11`, P02-T12)

**Gép:** i7-9750H, 15,9 GB RAM, NVMe SSD, Windows 11. **Unity:** 6000.6.11f1, batchmode `-nographics` (interaktív módban a számok magasabbak lehetnek). **Parancs:** `tools/run-unity-tests.ps1 -Platform EditMode -Category Performance -ArtifactsDir artifacts/perf`.

| Mérés | n | Medián | Min–max |
|---|---|---|---|
| Play mode-belépés (domain reload nélkül, üres Sandbox) | 5 | 29,83 ms | 28,19–87,53 ms |
| Play mode-kilépés | 5 | 29,97 ms | 28,77–38,67 ms |
| Nexyl lifecycle-reset (`NexylLifecycle.LastResetMilliseconds`) | 5 | 0,00 ms | 0,00–0,79 ms |
| Nexyl-bootstrap (a reloadonkénti init: Console-, fájl- és memória-sink, regisztrációk) | 100 | 0,02 ms | 0,02–0,13 ms |
| Domain reload (szkript-újratöltés) | 1 | 2421,66 ms | – |

**Értékelés:** az NFR-04 „Nexyl-inicializáció reloadonként ≤ 100 ms” célja több nagyságrenddel teljesül, ezért az NFR-04 nem változik. A többi célt (inspector, scan, szerializáló, graph) a saját fázisa méri.

## 7. Tanulságok és csapdák (a következő fázisoknak)

1. **UAC0031 (K-06):** a Unity 6.5+ lifecycle-attribútumai (`[OnCodeUnloading]`) csak `partial` típusban használhatók.
2. **Privát repó UPM-ből (K-07):** a Unity a rendszer `git`-jét hívja. Batchmode-ban nem interaktív hitelesítés kell: `GCM_INTERACTIVE=never` és a `GIT_CONFIG_*` környezeti változókkal beállított gh-helper.
3. **Nem reprodukálható DLL (K-08):** az SDK a commit SHA-t a verzióba írja. Ezt a `IncludeSourceRevisionInInformationalVersion=false` kapcsolja ki. Elsőre platformkülönbségnek látszott; a mérés mutatta meg a valódi okot.
4. **A `[Conditional]` a hívó oldalán értékelődik ki:** a Trace és Debug hívás minden olyan assemblyből kiesik, amely `UNITY_EDITOR` vagy `NEXYL_LOG_VERBOSE` nélkül fordul; a dotnet-tesztprojekt ezért definiálja a `NEXYL_LOG_VERBOSE`-t.
5. **Overload-csapda:** az `Error(category, message, exception)` hívást a generikus `Error<T0>(category, format, arg)` nyelte el. A megoldás: `Error(category, exception, message)` (`D-040`). L1-teszt fogta meg.
6. **Windows PowerShell 5.1:** a `Start-Process -PassThru` `ExitCode`-ja üres marad, ha a `Handle`-t nem kérjük el várakozás előtt. A Unity-naplót egy alfolyamat a kilépés után is fogja, ezért `FileShare.ReadWrite` olvasás kell. Az üres értékű környezeti változót a PowerShell törli.
7. **A Unity-modulok számítanak:** a kivett `com.unity.modules.audio` miatt a default scene `AudioListener`-e build-figyelmeztetést adott. Az ok a `BuildReport` lépésüzeneteiből derült ki (a `SandboxBuild` most kiírja ezeket).
8. **Magányos surrogate:** NUnit `[TestCase]` stringben nem marad meg; az ilyen esetek a tesztkódba kerültek.

## 8. Nyitott tételek (a P03-ba)

- **6.3 LTS-pótlás (`D-036`, `R-24`):** telepítés (engedéllyel), `Sandbox/Unity63LTS`, a `tools/` ellenőrzések a 6.3-on, és a 6.3–6.4-es életciklus-ág igazolása.
- Az `Assets/` alóli telepítés kézi ellenőrzése (FR-CORE-05): a lépések a `Packages/com.nexyl.core/Documentation~/paths.md`-ben vannak; az automatizálás a P04-ben jön.
- A `com.nexyl.serialization/v0.1.0` tag még nem készült el (csak a core tagje van fent). Ha a játékprojekt fogyasztani akarja, tagelni kell.
- A core v0.1.0 tag a `e6973e3`-ra mutat. Azóta csak teszt- és belső láthatósági változás történt (CHANGELOG `[Unreleased]`).
