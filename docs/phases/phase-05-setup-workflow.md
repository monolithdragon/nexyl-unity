# PHASE 05 – Setup és Workflow alapcsomag

**Állapot:** a kód kész (2026-11-28); a 4. befejezési feltétel (2 hét saját használat) nyitott, a P06 alatt zárul · **Előző:** P03 (a P04 kimarad, `D-046`) · **Következő:** P06 – Inspector C1 · **Repó:** `monolithdragon/nexyl-unity`, `main`
**Környezet:** Windows 11, Unity 6000.6.11f1 és 7000.0.0a22 (a Unity 7 Preview még nem jelent meg, S-41), .NET 10.0.404, Windows PowerShell 5.1.

## 1. Mi volt a cél, egyszerűen

A P05 az első olyan fázis, amely a saját játék fejlesztését közvetlenül gyorsítja (S1). Előtte rendbe kellett tenni az alapot:
1. **Unity 7-megfelelés.** A Unity 7 a domain reload nélkül megmaradó statikus mezőkre alapból figyelmeztet, és a szigorú fordítás miatt ebből hiba lett (K-09). Ezt javítottuk.
2. **Minimum Unity 6000.6** (`D-045`): a 6.3-as kódág megszűnt.
3. **Közös parancsréteg.** Minden eszköz egy parancs, amely menüből, tesztből, parancssorból és opcionálisan a Unity Pipeline-ból is ugyanúgy fut, és JSON-eredményt ad. Így egy AI-ügynök is biztonságosan használhatja: ami módosít, az megerősítés nélkül csak tervez (dry-run).

Utána két új csomag és egy core-típus készült:
- **`com.nexyl.setup`:** egy profil (mappák, asmdef-ek, fájlok, beállítások) alapján beállítja a projektet. Előbb mindig tervet mutat, utána atomikusan ír, mentéssel, hiba esetén rollbackkel.
- **`com.nexyl.workflow`:** típusbiztos konstansok, indítás a bootstrap jelenetből, jelenetváltó.
- **`SceneReference`** (core): jelenethivatkozás, amely átnevezés után is működik.

## 2. Fogalmak röviden (kezdőknek)

| Fogalom | Mit jelent itt |
|---|---|
| **UAL0010/0013** | A Unity statikus-állapot analyzere. A Unity 7-en alapból figyelmeztet minden statikus mezős típusra, amelyen nincs `[AutoStaticsCleanup]` vagy `[NoAutoStaticsCleanup]` |
| **`[NoAutoStaticsCleanup]`** | „Ezt a típust ne a Unity resetelje.” A Nexylben a resetet a `NexylLifecycle` végzi |
| **Parancs (`INexylCommand`)** | Egy művelet azonosítóval (`nexyl.setup.apply`), argumentumokkal és JSON-eredménnyel. A `Destructive` parancs `confirm=true` nélkül csak tervez |
| **Dry-run** | Próbafuttatás: a parancs megmondja, mit változtatna, de nem ír |
| **Profil** | A Setup leírása arról, milyen legyen a projekt. `SetupProfile` asset, vagy a beépített `builtin:default` |
| **Idempotens** | A második futtatás már nem csinál semmit, mert a projekt megfelel a profilnak |
| **Rollback** | Hiba esetén a már elvégzett lépések visszavonása fordított sorrendben |
| **Version Defines** | Asmdef-beállítás: egy csomag jelenlétéből szimbólumot képez; a Pipeline-adapter csak ezzel fordul |

## 3. Bizonyítékok

Az `artifacts/` gitignore-olt. A kivonatok a 2026-11-28-i futásokból származnak; a végső sor a `292bb1e` commiton, összesítve az `artifacts/p05-final/run.log` alatt. Windowson minden szkript a `powershell -NoProfile -ExecutionPolicy Bypass -File` előtaggal fut.

| # | Mit bizonyít | Parancs | Kimenet (kivonat) | Artefakt |
|---|---|---|---|---|
| E0 | Zöld kiindulás | `dotnet test src/Nexyl.sln`; `tools/run-unity-tests.ps1 -Platform All` | `Passed: 82`, `Passed: 7`; `[EditMode] 17/17`, `[PlayMode] 5/5` | `artifacts/unity/` |
| E1 | T01 piros (K-09) | `Spikes/p03-unity7/run-spike.ps1 -Name p05-t01-red`; `dotnet test … --filter StaticsCleanup` | `importExit=1`, 15 egyedi UAL0010/0013 a `Nexyl.Core`-ban; a scan-teszt 5 típust jelez | `artifacts/spikes/p05-t01-red/summary.json` |
| E2 | T01 zöld | `… -Name p05-t01-green -SkipIl2Cpp` | 0 UAL, 0 Nexyl-diagnosztika, mind a 10 Nexyl-assembly fordul (a maradék hiba a Rider, K-10) | `artifacts/spikes/p05-t01-green/import.log` |
| E3 | T03 minimum 6000.6 | `PackagePolicyTests` (előbb piros), `dotnet test` | 2 piros → zöld | dotnet-kimenet |
| E4 | T02 Unity 7 Sandbox | `run-unity-tests -Project Sandbox/Unity7 -Platform All`; `verify-clean-import -Project Sandbox/Unity7`; `verify-warnings-as-errors -Project Sandbox/Unity7`; `build-il2cpp-smoke -Project Sandbox/Unity7 -Clean` | 42/42 és 5/5; `unity=7000.0.0a22 exit=0`, 0/0; `Warnings as errors: PASSED`; `NEXYL_SMOKE_OK backend=IL2CPP` | `artifacts/unity7/` |
| E5 | T04 parancsréteg | L1: `Nexyl.Pure.Tests/Commands`, `IO`; L3: `NexylCommandsTests`; `tools/run-nexyl-command.ps1 -Command nexyl.core.list_commands` | `status=Succeeded`, `nexyl.command-result/1`; a menü- és tesztút ugyanazt a parancsot futtatja; a destruktív parancs `PlannedOnly` megerősítés nélkül | `artifacts/commands/nexyl.core.list_commands.json` |
| E6 | T05 Pipeline-adapter | `tools/verify-pipeline-adapter.ps1` | `[A-none] import=0 errors=0 warnings=0 adapterCompiled=False`; `[B-pipeline] pipeline=1.0.1 … adapterCompiled=True`, Pipeline-tesztek 4/4 (a `CommandRegistry` megtalálja a `nexyl list` és a `nexyl run` parancsot) | `artifacts/pipeline/summary.json` |
| E7 | **ROADMAP P05 1. és 2. feltétel** | `tools/verify-setup-fresh-project.ps1` | `import=True plan=19 dryRun=PlannedOnly unchanged=True apply=Succeeded applied=19 secondPlan=0 issues=0/0/0/0` | `artifacts/setup/summary.json` |
| E8 | 2. feltétel: rollback | L1: `SetupPlannerTests.Apply_FailureInTheMiddle_RollsBackToTheStartState`, `Apply_OverwriteMode_BacksUpAndRollbackRestores`; L3: `SetupEditorTests.Apply_FailureOnLastAction_RollsBackFilesFoldersAndSetting` | zöld: a fájlok, a mappák és a beállítás visszaáll | `artifacts/unity/editmode-results.xml` |
| E9 | **ROADMAP P05 3. feltétel** | L1: `ConstantsGeneratorTests.Generate_SameInput_IsByteIdentical`; L3: `WorkflowEditorTests.GenerateConstants_RunTwice_WritesOnceAndSameBytes` | `"changed":true,"written":true`, utána `"changed":false,"written":false`; az időbélyeg és a bájtok változatlanok | `artifacts/unity/editmode-results.xml` |
| E10 | FR-CORE-08 | L3: `SceneReferenceTests` (átnevezés, eszközök és jelenetek frissítése) | zöld a 6.6-on és a 7-en | `artifacts/unity*/editmode-results.xml` |
| E11 | Végső sor (`292bb1e`) | `artifacts/p05-final/run.log` (13 lépés) | dotnet `Passed: 197`, `Passed: 7`; generátor `-Verify` 0; `Pure isolation: PASSED`; 6.6: 42/42, 5/5; 7: 42/42, 5/5; tiszta import 6.6 0/0 (25,3 s) és 7 0/0 (29 s); `Warnings as errors: PASSED`; IL2CPP 6.6 és 7 `NEXYL_SMOKE_OK`; Pipeline `PASSED`; Setup `PASSED`; teljesítmény 3/3 | `artifacts/p05-final/run.log` |
| E12 | Teljesítmény (`A-11`) | `tools/run-unity-tests.ps1 -Platform EditMode -Category Performance -ArtifactsDir artifacts/perf` | bootstrap 0,02 ms; reset 0,00 ms; play mode-belépés 31,6 ms (P02: 29,8 ms, +6%, a ±10%-on belül); domain reload 2,35 s | `artifacts/perf/editmode.log` |

## 4. A befejezési feltételek állapota

| Feltétel | Állapot | Bizonyíték |
|---|---|---|
| 0. lépés: a `Nexyl.Core` 0/0-val fordul a Unity 7-en (T01) | ✅ | E1, E2, E4 |
| 0. lépés: `Sandbox/Unity7` (T02) | ✅ (tájékoztató, alpha) | E4 |
| 0. lépés: minimum 6000.6 (T03) | ✅ | E3, E11 |
| Parancsréteg, FR-AGT-01 (T04) | ✅ | E5 |
| Pipeline-adapter (T05) | ✅ | E6 |
| 1. Új üres projekt egy profillal, dry-run után, megerősítéssel; a második futás 0 műveletet tervez | ✅ | E7 |
| 2. A dry-run után a fájlrendszer változatlan; hibánál a rollback visszaállít | ✅ | E7, E8 |
| 3. A konstansgenerálás determinisztikus, és csak változáskor ír | ✅ | E9 |
| 4. A saját játékban legalább 2 hét használat, a fájdalomnapló-tételek újramérése | ⏳ **Nyitott** (naptári idő; `D-053` 6.: a játék útvonala ismeretlen). Teendő: handoff 7. fejezet | – |

## 5. Mi készült el (csomagonként)

| Csomag | Verzió | Tartalom |
|---|---|---|
| `com.nexyl.core` | 0.2.0 | UAL-megfelelés (`D-052`); minimum 6000.6; parancsréteg (`Nexyl.Core.Editor.Commands`); biztonságos fájlírás (`ProjectPaths`, `AtomicFile`); opcionális Pipeline-adapter (`Nexyl.Core.Editor.Pipeline`); `SceneReference` és frissítő parancs; `Identifiers` |
| `com.nexyl.serialization` | 0.2.0 | Csak a minimum változott (6000.6) |
| `com.nexyl.setup` | 0.1.0 | `SetupProfile`, `builtin:default`, tervező, alkalmazó mentéssel és rollbackkel, `nexyl.setup.plan` és `nexyl.setup.apply` |
| `com.nexyl.workflow` | 0.1.0 | `nexyl.workflow.generate_constants`, `set_bootstrap`, `list_scenes`, `open_scene`; **Window > Nexyl > Scene Switcher** |
| `tools/` | – | `run-nexyl-command.ps1`, `verify-pipeline-adapter.ps1`, `verify-setup-fresh-project.ps1` |
| `Sandbox/Unity7` | – | Tájékoztató Unity 7 Sandbox (`D-055`) |

## 6. Eltérések a tervtől

| Eltérés | Ok | Döntés |
|---|---|---|
| A `Sandbox/Unity7` az `Assets/` másolata, nem közös `file:` csomag | A jelenet és a build-beállítás az `Assets/`-hoz kötött | `D-055`, `SandboxParityTests` |
| Az FR-SET-04 (csomag hozzáadása) és a `Merge` fájlmód nem készült el | Aszinkron Package Manager-hívás, nincs igazolt igény (`D-004`) | `D-054`, ROADMAP 3. |
| A `SceneReference` nem használ `IProcessSceneWithReport`-ot | A Unity 7-en elavult, az utódja a 6.6-ban nincs meg (K-15) | `D-056` |
| Az FR-CORE-09 (beállítás-szkópok) nem készült el | Nem kellett: a konfiguráció asset, a felhasználói beállítás a `UserSettings/` alatt | `D-053` 7. |
| A T06 nem a tulajdonos top 3 listájából dolgozott | Nem volt válasz és napló | `D-053` 2.; naplósablon lent |
| A T09 (saját játék) nem futott | Ismeretlen a játék útvonala; naptári idő | Handoff 7. fejezet |

## 7. Tanulságok és csapdák

1. A dotnet-build nem helyettesíti a Unity-fordítást: a Unity BCL nem nullable-annotált (K-16).
2. A Unity 7 alpha új elavulásokat hoz, és a szigorú fordítás miatt ezek azonnal hibák (K-15, `R-30`). Minden core-változás után le kell futtatni a 7-es Sandboxot is.
3. Batchmode-ban ablak nem nyitható (K-17), editor-assemblyben lévő `MonoBehaviour` pedig nem tehető jelenetbe (K-18).
4. Az üres asmdef Unity-figyelmeztetést ad (K-19). Minden generált asmdef mellé script kell.
5. Windows PowerShell 5.1: a `-File` hívás a tömbparamétert egyetlen stringként adja át (K-20).
6. A „csak változáskor ír” szabály a constants-generálásnál újrafordítást spórol. A teszt az időbélyeget is ellenőrzi.

## 8. Nyitott tételek

- **P05-T09:** a saját játékban 2 hét használat és a fájdalomnapló kiértékelése (handoff 7. fejezet).
- **Push:** a `main` és a négy tag pusholása a tulajdonos kérésére (a git URL-es telepítéshez kell).
- **A Unity 7 Preview megjelenésekor:** a `Sandbox/Unity7` átállítása, a P03 spike-jainak megismétlése (`A-06`, `A-10`).
- **`D-051`:** a P06 vagy a Graph előre? A P06 elején kell eldönteni (handoff 6/2.).

## T06 – Fájdalomnapló és Workflow-sorrend (U-01)

### Mi a fájdalomnapló, és miért kell
A fájdalomnapló a saját játék fejlesztése közben vezetett, rövid lista azokról a pillanatokról, amikor az editor időt vett el. A Nexyl dogfooding-szabálya (`D-004`) szerint egy funkció akkor épül meg, ha a saját munkában legalább háromszor hiányzott. A napló ezt teszi mérhetővé, és ebből dől el a Workflow-funkciók sorrendje. A P05 után az S1 sikerkritériumot (`PROJECT_STATE.md` 2.) is ezzel mérjük.

### Átmeneti rangsor (`D-053` 2.)
A tulajdonos a fázis elején nem adott top 3 listát, és napló sem volt. Ezért a ROADMAP sorrendje érvényes, és ebben a sorrendben készült el:

| Hely | Funkció | Miért ide került |
|---|---|---|
| 1 | FR-WF-01 típusbiztos konstansok (tag, layer, sorting layer, jelenet) | Elírt string-azonosítók: futásidejű hiba fordítási hiba helyett |
| 2 | FR-WF-02 indítás a bootstrap jelenetből | Minden Play előtt jelenetváltás kézzel |
| 3 | FR-WF-03 jelenetváltó | Jelenetek keresése a Project ablakban |

A rangsort a két hét napló után újra kell számolni (P05-T09). Ha a napló más sorrendet ad, vagy egy opcionális funkciót (FR-WF-04…06) a top 3-ba emel, új döntés kell.

### Naplósablon
Másold a saját játék repójába (például `docs/pain-log.md`), és minden alkalommal írj egy sort. Elég 10 másodperc bejegyzésenként.

```markdown
| Dátum | Mit csináltam | Mi vett el időt | Becsült idő (perc) | Gyakoriság (naponta) | Nexyl-funkció, ha van |
|---|---|---|---|---|---|
| 2026-12-02 | Új ellenséget kötöttem be | Layer-nevet elírtam, csak futáskor derült ki | 10 | 1 | FR-WF-01 |
```

**Kiértékelés (két hét után):** a tételeket csoportosítsd funkció szerint, és add össze a perc × gyakoriság értéket. A legnagyobb három a top 3. Az S1 akkor teljesül, ha legalább 3 időrabló megszűnik vagy legalább a felére csökken.
