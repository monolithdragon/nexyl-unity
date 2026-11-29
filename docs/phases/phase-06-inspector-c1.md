# PHASE 06 – Inspector C1

**Állapot:** a kód kész (2026-11-29). Az 1–3. befejezési feltétel teljesül a 6.6-on és a 7-en is. A 4. (a saját játék egy éles komponense) és a P05 4. feltétele (2 hét saját használat) nyitott: a játék útvonala nem ismert (`D-057` 1.).
**Előző:** P05 – Setup és Workflow · **Következő:** P07 – Inspector C2 és 2. hullám · **Repó:** `monolithdragon/nexyl-unity`, `main`
**Környezet:** Windows 11, Unity 6000.6.11f1 és 7000.0.0a22 (a Unity 7 Preview még nem jelent meg, S-42), .NET 10.0.404, Windows PowerShell 5.1.

## 1. Mi volt a cél, egyszerűen

Az inspector az a panel a Unityben, ahol egy komponens mezőit szerkesztjük. A Nexyl Inspector attribútumokkal teszi okosabbá: egy mező csak akkor látszik, ha egy kapcsoló be van kapcsolva (`[ShowIf]`); egy metódusból gomb lesz (`[Button]`); a mezők csoportokba rendezhetők (`[BoxGroup]`). Ez az Odin Inspector modellje (`D-001`), saját kóddal, harmadik féltől független.

A P06 az alapot adta (C1):
- **property tree:** a kijelölt objektum(ok) tagjai fában, csoportokkal és gombokkal;
- **értékforrás** (`IValueSource`): minden írás a Unity `SerializedProperty`-jén át megy, így az Undo, a prefab override és a több objektum egyidejű szerkesztése ugyanúgy működik, mint a Unity saját inspectorában;
- **drawer-lánc:** minden csomópontot az első alkalmas „rajzoló” rajzol ki, és egy hibás rajzoló nem dönti le az inspectort;
- **az 1. hullám 10 attribútuma** (FR-INS-04): ShowIf/HideIf, EnableIf/DisableIf, ReadOnly, Button, FoldoutGroup, BoxGroup, HorizontalGroup, Required, InfoBox, OnValueChanged.

A tulajdonos a fázis elején **C architektúrát** választott az 1. hullám hatókörével (`D-059`). A funkciók köre nem bővült, de az alap úgy épült, hogy a P07 (kifejezések, property-k, 2. hullám) és a P12 (publikus drawer API) átírás nélkül ráférjen.

## 2. Fogalmak röviden (kezdőknek)

| Fogalom | Mit jelent itt |
|---|---|
| **CustomEditor** | A Unity mechanizmusa, amellyel egy típus saját inspectort kap. `isFallback = true`: csak akkor, ha a típusnak nincs más editora |
| **Kirajzolási szintek** (`D-058`) | 1. a generátor minden Nexyl-attribútumos típushoz saját editort ír; 2. egy fallback editor fedi le a többit; 3. a mező szintű drawer akkor is működik, ha egy másik inspector rajzol |
| **Source generator** | Fordításkor kódot író Roslyn-bővítmény. Itt az editort és az elrendezést generálja, reflection nélkül (`D-032`) |
| **Elrendezés (layout)** | Egy típus Nexyl-attribútumos tagjainak leírása sorokban (`DATA_DICTIONARY.md` 3.11); a generátor és a reflection ugyanazt adja |
| **Processzor** | Egy attribútumból kiszámolja, hogy a mező látszik-e, szerkeszthető-e, és milyen üzenetet kap |
| **Drawer** | Egy csomópont UI-ját építi fel. Ha kivételt dob, a mezőt a Unity saját `PropertyField`-je rajzolja, hibajelzéssel (NXL2001) |
| **`partial` típus** | Több fájlban deklarálható C#-osztály; így a generátor a privát mezőkhöz is hozzáfér |
| **L3 / L7** | EditMode-teszt a Unityben / teljesítményteszt (a P06-tól blokkoló) |

## 3. Bizonyítékok

Az `artifacts/` gitignore-olt. A végső sor az `artifacts/p06-final/run.log` alatt van (`1a3f844`, `chore(release)`). Windowson minden szkript a `powershell -NoProfile -ExecutionPolicy Bypass -File` előtaggal fut.

| # | Mit bizonyít | Parancs | Kimenet (kivonat) | Artefakt |
|---|---|---|---|---|
| E0 | Zöld kiindulás | `dotnet test src/Nexyl.sln`; `tools/run-unity-tests.ps1 -Platform All` a két Sandboxon | `Passed: 197`, `Passed: 7`; 6.6 és 7: `[EditMode] 42/42`, `[PlayMode] 5/5` (a Hub nélkül licenchiba, R-23) | `artifacts/unity/`, `artifacts/unity7/` |
| E1 | **T01 spike, U-04** | `Spikes/p06-inspector/run-spike.ps1` és `… -UnityVersion 7000.0.0a22` | Mindhárom változat (nincs, idegen, idegen fallback) `exit=0 errors=0`; a generált editor nyer az idegen globális editorral szemben; a felhasználói editor nyer; a playerben nincs `UnityEditor`-hivatkozás; a 6.6 és a 7 eredménye azonos | `artifacts/spikes/p06-inspector-*/result.json`, `Spikes/p06-inspector/README.md` |
| E2 | T02 csomagváz | `run-unity-tests` mindkét Sandboxon; `build-generators -Verify` | 43/43, 6/6; 0 hiba, 0 figyelmeztetés; mindkét generátor `upToDate=True` | `artifacts/generators/build.json` |
| E3 | T03 FR-INS-01/02 | `dotnet test`; `run-unity-tests` | L1 21, L2 10 (snapshot, hatókör, a generált hozzáférők lefuttatva); L3 8 (fa, multi-edit, Undo, generált = reflection soronként) | `artifacts/unity*/editmode-results.xml` |
| E4 | **ROADMAP P06 2. feltétel** (izoláció) | `DrawerIsolationTests` (L3) | A `CanDraw`-ban és a `Create`-ben dobó drawer: csak a saját mezője esik vissza `PropertyField`-re hibadobozzal; a szomszéd `IntegerField` marad; a hiba egyszer naplózva (NXL2001); a ReadOnly állapot a tartalékon is érvényes | `editmode-results.xml` (`Isolation_*`, 5 eset) |
| E5 | **ROADMAP P06 1. feltétel** | `AttributeWriteRuleTests` (L3) | Mind a 12 attribútumra (a 10 FR-tétel) Undo/Redo, prefab override és multi-edit: **36/36** a 6.6-on és a 7-en | `editmode-results.xml` (`UndoRedo_Attribute`, `PrefabOverride_Attribute`, `MultiEdit_Attribute`) |
| E6 | Attribútum-szemantika, 3. szint, parancsok | `AttributeSemanticsTests`, `InspectorCommandsTests` (L3) | Feltételek és multi-edit „mindegyiken igaz”; Required és InfoBox; csoportok és gomb a UI-ban; a mező szintű drawer IMGUI-ban elrejt; `describe` és `set_enabled` (dry-run nem ír) | `editmode-results.xml` |
| E7 | FR-INS-05 audit | `InspectorWriteRuleScanTests` (L1, Roslyn) | Nincs reflection-írás a `Nexyl.Inspector.Editor`-ban; `Undo.RecordObjects` minden hívás előtt | dotnet-kimenet |
| E8 | **ROADMAP P06 3. feltétel** (NFR-04) | `tools/run-unity-tests.ps1 -Platform EditMode -Category Performance -Graphics` mindkét Sandboxon | lásd a 3.1. táblát | `artifacts/p06-final/perf/`, `…/perf-unity7/` |
| E9 | K-25 javítás (piros → zöld) | `… -Category Performance -Graphics -TestFilter GeneratedVersusReflection` a 7-en | Előtte `conditionReadReflectionAllocBytesPer10k=240000` (bukó teszt); utána 0 | `artifacts/perf-unity7-red/`, `artifacts/perf-unity7/` |
| E10 | T07 helyettesítő demó | `InspectorDemoTests` (Sandbox, L3) | Az `EnemySpawner` a generált `Nexyl.Generated.…_NexylEditor`-t és a Nexyl-UI-t kapja, csak publikus Unity API-val | `editmode-results.xml` |
| E11 | Végső sor | `artifacts/p06-final/run.log` (15 lépés) | lásd a 3.2. táblát | `artifacts/p06-final/` |

### 3.1 NFR-04, 200 mező (D3D12 batchmode, i7-9750H)
| Mérés | 6000.6.11f1 | 7000.0.0a22 | Költségvetés |
|---|---|---|---|
| Első kirajzolás, meleg medián (10 minta) | **11,8 ms** (max 28,5) | **9,0 ms** (max 23,4) | ≤ 50 ms ✅ |
| A processz legelső kirajzolása | 109,2 ms | 130,6 ms | jelentés (`D-060` 6.) |
| Újrarajzolás medián (50 minta) | **0,017 ms** | **0,017 ms** | ≤ 5 ms ✅ |
| Tétlen frissítés, 100× | 0 bájt | 0 bájt | 0 ✅ |
| Elrendezés: generált / reflection | 0,025 / 0,248 ms | 0,006 / 0,316 ms | – |
| Feltételolvasás: generált / reflection | 12 / 41 ns | 2,8 / 13 ns | – (mindkettő 0 bájt) |
| P02-referencia (grafika nélkül): play mode-belépés | 30,9 ms (P02: 29,8 ms, +3,8%) | – | ±10% ✅ |

### 3.2 Végső sor
`artifacts/p06-final/run.log`, a `1a3f844` commiton, 2026-11-29 11:54–12:05, minden lépés `exit=0`:

| # | Lépés | Kimenet (kivonat) |
|---|---|---|
| 01 | `dotnet test src/Nexyl.sln` | `Passed: 224`, `Passed: 17` |
| 02 | `tools/build-generators.ps1 -Verify` | mindkét generátor `upToDate=True` (`5a0b5452…`, `22a7638d…`) |
| 03 | `tools/verify-pure-isolation.ps1` | `Pure isolation: PASSED` |
| 04 | `run-unity-tests -Project Sandbox/UnityLatest -Platform All` | `[EditMode] 106/106`, `[PlayMode] 6/6` |
| 05 | `run-unity-tests -Project Sandbox/Unity7 -Platform All` | `[EditMode] 106/106`, `[PlayMode] 6/6` |
| 06 | `tools/verify-clean-import.ps1` | `unity=6000.6.11f1 exit=0`, 0 hiba, 0 figyelmeztetés, 0 konzolüzenet (30,9 s) |
| 07 | `… -Project Sandbox/Unity7` | `unity=7000.0.0a22 exit=0`, 0/0/0/0 (31,6 s) |
| 08 | `tools/verify-warnings-as-errors.ps1` | `Warnings as errors: PASSED` |
| 09 | `tools/build-il2cpp-smoke.ps1 -Clean` | `NEXYL_SMOKE_OK backend=IL2CPP` (a generált inspector-kód mellett is) |
| 10 | `… -Project Sandbox/Unity7 -Clean` | `NEXYL_SMOKE_OK backend=IL2CPP` |
| 11 | `run-unity-tests -Platform EditMode -Category Performance -Graphics` | 7/7 |
| 12 | ugyanez a 7-en | 7/7 |
| 13 | ugyanez `-Graphics` nélkül (P02-referencia) | 3 zöld, 4 `Ignored` (az inspector-mérés grafikát kér, K-22) |
| 14 | `tools/verify-pipeline-adapter.ps1` | `[A-none] … success=True`, `[B-pipeline] pipeline=1.0.1 … adapterCompiled=True`, `Pipeline adapter: PASSED` |
| 15 | `tools/verify-setup-fresh-project.ps1` | `plan=19 dryRun=PlannedOnly unchanged=True apply=Succeeded applied=19 secondPlan=0` |

## 4. A befejezési feltételek állapota

| Feltétel | Állapot | Bizonyíték |
|---|---|---|
| Spike az U-04-ről (első 2–3 nap) | ✅ (1 nap; `D-058`, az A-19 igazolva) | E1 |
| 1. Az 1. hullám minden attribútuma EditMode-teszttel lefedve: Undo/Redo, prefab override, multi-edit | ✅ 36/36 a 6.6-on és a 7-en | E5, E6 |
| 2. Egy hibás drawer nem dönti le az inspectort (izolációs teszt) | ✅ | E4 |
| 3. Az NFR-04 inspector-költségvetései teljesülnek | ✅ (a meleg első kirajzolásra, `D-060` 6.) | E8, 3.1 |
| 4. A saját játék egy éles komponense Nexyl-attribútumokkal működik | ⏳ **Nyitott:** a játék útvonala nem ismert (`D-057` 1.). Helyettesítő: Sandbox-demó (E10) | E10 |
| Handoff 5.: a P05 4. feltétele (2 hét saját használat, fájdalomnapló) | ⏳ **Nyitott:** naptári idő, nincs napló | – |

## 5. Mi készült el

| Elem | Verzió | Tartalom |
|---|---|---|
| `com.nexyl.inspector` | 0.1.0 (új) | 12 attribútum; property tree; `UnitySerializedSource`; processzorok; drawer-lánc izolációval; konkrét vezérlők és `PropertyField`; csoport- és gombdrawer; `InspectorActions` (Undo, prefab, `SetDirty`); fallback editorok; mező szintű drawer (UI Toolkit és IMGUI); felhasználói kikapcsolás; `nexyl.inspector.describe`, `nexyl.inspector.set_enabled`; NXL2001…2007, NXL2101 |
| `Nexyl.Inspector.Generator` | 0.1.0 | Típusonkénti `CustomEditor` és elrendezés switch-alapú hozzáférőkkel, `#if UNITY_EDITOR`, statikus mező nélkül; L2-tesztek |
| `tools/` | – | `build-generators.ps1`: két generátor; `run-unity-tests.ps1 -Graphics` |
| `Spikes/p06-inspector` | – | U-04 spike: 3 változat × 2 Unity-verzió, player-DLL-ellenőrzés |
| `Sandbox` | – | `Nexyl.Sandbox.Gameplay/EnemySpawner` demó és teszt, mindkét Sandboxban azonosan |
| core, serialization, setup, workflow | változatlan | – |

A tesztszámok: dotnet 224 (L1) + 17 (L2); Unity EditMode 106, PlayMode 6 mindkét verzión; teljesítmény 7 (4 inspector + 3 P02-es).

## 6. Eltérések a tervtől

| Eltérés | Ok | Döntés |
|---|---|---|
| A spike 1 nap alatt elkészült (keret: 3 nap) | A próbák egyértelműek voltak | – |
| A generátor nem ad fordítási diagnosztikát | `-warnaserror+` mellett a felhasználó buildjét törné | `D-060` 5. |
| Nincs külön `Graphics` tesztkategória | A UTF kizáró kategórialistái nem egyértelműek | `D-058` 8. (pontosítva) |
| Az `OnValueChanged` Undo/Redo-ra nem fut | A Redo-lánc védelme | `D-060` 2. |
| A reflection-tartalék lefordított delegáltakat kapott | A CoreCLR boxolása (K-25) | `D-060` 7. |
| A T07 a Sandboxban készült | A játék útvonala nem ismert | `D-057` 1. |

## 7. Tanulságok és csapdák

1. A **Unity 7 BCL-je nullable-annotált** (K-24), a 6.6-é nem (K-16): ugyanaz a kód az egyiken hibátlan, a másikon hiba. Mindig mindkét Sandboxot futtatni kell.
2. A **CoreCLR minden reflection-olvasásnál boxol** (K-25): tétlen lekérdezésnél ez folyamatos GC. Lefordított delegált kell.
3. A **`PropertyField` lassú és késleltetett** (K-21): a gyors inspectorhoz konkrét vezérlők kellenek, de csak ott, ahol nincs Unity-attribútum.
4. A **UI Toolkit-binding panel nélkül nem épül fel**; `-nographics` alatt a Unity „No graphic device” sorokat naplóz (K-22). A panelt igénylő mérés `-Graphics`-szel fut.
5. A **felhasználó editora a generáltat is felülírja** (K-23): ez a kívánt viselkedés, és a 3. szint így is véd.
6. Egy csak inspectorból olvasott privát mező CS0414-et ad a `-warnaserror+` mellett: a valós komponensben a mezőnek a játéklogikában is szerepe kell legyen.
7. A commitparancsot a tesztek sikeréhez kell kötni (`&&`): a T05-ben egy statikus `TestCaseSource`-mező (`D-052`) bukó dotnet-teszttel került be, és egy javító commit kellett (`1783dd2`).

## 8. Nyitott tételek

- **P06 4. feltétel és P05-T09:** a saját játék útvonala, telepítés (`file:` vagy git URL, `com.nexyl.inspector#com.nexyl.inspector/v0.1.0`), egy éles komponens Nexyl-attribútumokkal, két hét fájdalomnapló.
- **Push:** a P06 commitjai és a `com.nexyl.inspector/v0.1.0` tag a tulajdonos kérésére.
- **A Unity 7 Preview megjelenésekor:** a `Sandbox/Unity7` átállítása, a P03 spike-jai és a `Spikes/p06-inspector` újrafuttatása.
- **Valódi Odin mellett** nem mértünk (`D-057` 3.); a spike egy szimulált globális editorral fut.
