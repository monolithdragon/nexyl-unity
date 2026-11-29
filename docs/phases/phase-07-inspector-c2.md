# PHASE 07 – Inspector C2 és 2. hullám

**Állapot:** a kód kész (2026-11-29). A ROADMAP P07 mindhárom befejezési feltétele teljesül a 6.6-on és a 7-en is. A P06 4. és a P05 4. feltétele nyitott: a tulajdonos szerint még nincs játékprojekt (`D-061` 1.).
**Előző:** P06 – Inspector C1 · **Következő:** P08 – Graph Runtime MVP · **Repó:** `monolithdragon/nexyl-unity`, `main`
**Környezet:** Windows 11, Unity 6000.6.11f1 és 7000.0.0a22 (a Unity 7 béta még nem jelent meg, S-44), .NET 10.0.404, Windows PowerShell 5.1.

## 1. Mi volt a cél, egyszerűen

A P06 után a Nexyl Inspector feltételei csak egy bool mező vagy metódus nevét fogadták el. Csak a Unity által szerializált mezőket tudták szerkeszteni, és tíz attribútumuk volt. A P07 négy dolgot hozott.

1. **Kifejezések:** `[ShowIf("@_health > 0 && _mode == Mode.Fast")]`. A nyelv szándékosan kicsi (`D-062`): tagok, literálok, `! && ||` és összehasonlítás. Nincs benne metódushívás argumentummal, értékadás és aritmetika, így egy attribútum szövegéből nem futhat tetszőleges kód.
2. **Property-k és nem szerializált tagok:** a `[ShowInInspector]` megjeleníti és szerkeszthetővé teszi őket (`D-063`), valódi Undóval akkor is, ha a Unity az értéket nem szerializálja (`D-064`). A gombok paramétert is kaphatnak.
3. **Beágyazott osztályok:** egy `[Serializable]` osztálytípusú mező tagjain is működnek a Nexyl-attribútumok. A feltételeik a beágyazott objektumra vonatkoznak (`D-065`).
4. **A 2. hullám:** TabGroup, ValueDropdown, TypePicker (polimorf típusválasztó), ValidateInput, InlineEditor, AssetsOnly, SceneObjectsOnly, MinMaxSlider és PreviewField.

## 2. Fogalmak röviden (kezdőknek)

| Fogalom | Mit jelent itt |
|---|---|
| **Kifejezés** | `@`-tal kezdődő feltételszöveg. A Nexyl típusonként egyszer fordítja le, és boxolás nélkül, reflection nélkül értékeli ki |
| **Kötés (binding)** | A kifejezés neveinek feloldása a vizsgált típus tagjaira. Itt derülnek ki a típushibák (NXL2009) |
| **`MemberSource`** | Az `IValueSource` második megvalósítása: property-t vagy nem szerializált mezőt olvas és ír, lefordított delegáltakkal |
| **Undo-proxy** | Rejtett `ScriptableObject`, amely a nem szerializált értéket az Undo-lépésbe menti. Undo és Redo után a setteren át visszaírja |
| **„Fake null”** | Undo után a null objektumreferencia egy üres `UnityEngine.Object` példány, nem C#-`null` (K-26) |
| **Managed reference** | `[SerializeReference]` mező: polimorf példányt tárol. Több objektum nem oszthat meg egy példányt |
| **Lefedettség** | A tesztek által lefuttatott sorok aránya. A ROADMAP a kifejezés-parserre legalább 90%-ot kér |

## 3. Bizonyítékok

Az `artifacts/` gitignore-olt. A végső sor az `artifacts/p07-final/run.log` alatt van: a `c54a68e` commiton, a 0.2.0-s verzióemeléssel a munkakönyvtárban, 2026-11-29 15:42–15:54, minden lépés `exit=0`. A tiszta import a `c54a68e` friss klónján fut. Windowson minden szkript a `powershell -NoProfile -ExecutionPolicy Bypass -File` előtaggal fut.

| # | Mit bizonyít | Parancs | Kimenet (kivonat) | Artefakt |
|---|---|---|---|---|
| E0 | Zöld kiindulás | `dotnet test src/Nexyl.sln`; `tools/run-unity-tests.ps1 -Platform All` és `-Category Performance -Graphics` a két Sandboxon | `Passed: 224`, `Passed: 17`; 6.6 és 7: `[EditMode] 106/106`, `[PlayMode] 6/6`, teljesítmény 7/7 | `artifacts/p07-baseline/` |
| E1 | **ROADMAP P07 1. feltétel** (parser ≥ 90%) | `tools/verify-coverage.ps1` | `lines=677/679 lineRate=99,71% minimum=90%`, `Coverage: PASSED`; osztályonként 94,6–100% | `artifacts/p07-final/coverage/summary.json` |
| E2 | A kifejezésnyelv biztonsági korlátai | `dotnet test` (`ExpressionTests`, `ExpressionSafetyScanTests`) | 113 L1-eset: nyelvtan, hibák oszloppal, korlátok (256 karakter, 64 csomópont, 16 szint, 8 szegmens), 20 000 véletlen input kivétel nélkül, 0 bájt kiértékelés; a forrásban nincs reflection és típuskeresés | dotnet-kimenet |
| E3 | Kifejezések Unityben | `ExpressionConditionTests` (L3) | ShowIf, EnableIf, InfoBox, enum-literál, mezőlánc, a Unity null-ellenőrzése, multi-edit, a generált és a lefordított út egyezése, NXL2008/2009, a hibás kifejezés semmit nem rejt el | `artifacts/p07-final/unity*/editmode-results.xml` |
| E4 | **ROADMAP P07 2. feltétel** (a nem szerializált tagok szerkesztése Undo-képes) | `MemberSourceWriteRuleTests` (L3) | 6 tagfajta (property backing fielddel, tiszta property, nem szerializált mező, enum, objektum, paraméteres gomb) × Undo/Redo, prefab, multi-edit: **18/18**, plusz két Undo-lánc eset; mindkét verzión | `editmode-results.xml` |
| E5 | A K-26 javítása (piros → zöld) | `run-unity-tests -TestFilter ProbeUndoTests` | Előtte: `UndoRedo_Member…("PureTarget")` bukott, a próba szerint a proxy `v0=null` lett, de a cast kivételt dobott; utána zöld | `artifacts/p07-t03/probe/`, `artifacts/p07-t03/unity/` |
| E6 | Beágyazott osztályok | `NestedMemberTests` (L3) | Feltételek a beágyazott példányon, két szint, multi-edit, Undo/Redo, prefab (`settings.inner.hiddenWhenOn`), csere utáni frissítés | `editmode-results.xml` |
| E7 | **ROADMAP P07 3. feltétel** (a 2. hullám tesztelt) | `Wave2WriteRuleTests`, `Wave2SemanticsTests` (L3), `Wave2LayoutTests` (L1) | 10 eset (a MinMaxSlider Vector2 és Vector2Int) × 3 ág: **30/30**; szemantika és UI: lista, típuslista, hibaüzenetek, fülek, inline-őr, csúszka, előnézet; NXL2010/2011 | `editmode-results.xml` |
| E8 | Írási szabály | `InspectorWriteRuleScanTests` (L1) | A setter csak a `MemberSource`-ban és az Undo-proxyban hívható; a `MemberSource`-ban az `Undo.RecordObjects` (a proxyval együtt) megelőzi a settert | dotnet-kimenet |
| E9 | NFR-04 a C2-csővel | `tools/run-unity-tests.ps1 -Platform EditMode -Category Performance -Graphics` mindkét Sandboxon | lásd a 3.1. táblát | `artifacts/p07-final/perf/`, `…/perf-unity7/` |
| E10 | Végső sor | `artifacts/p07-final/run.log` (16 lépés) | lásd a 3.2. táblát | `artifacts/p07-final/` |

### 3.1 NFR-04 (D3D12 batchmode, i7-9750H)
| Mérés | 6000.6.11f1 | 7000.0.0a22 | Költségvetés |
|---|---|---|---|
| C2: 200 tag (50 kifejezés, 20 `[ShowInInspector]`, 2. hullám), első kirajzolás meleg medián | **14,5 ms** | **8,6 ms** | ≤ 50 ms ✅ |
| C2: a processz legelső kirajzolása | 156 ms | 188 ms | jelentés (`D-060` 6.) |
| C2: újrarajzolás medián | **0,054 ms** | **0,034 ms** | ≤ 5 ms ✅ |
| C2: tétlen frissítés, 100× | 0 bájt | 0 bájt | 0 ✅ |
| Kifejezés (4 tag): generált / lefordított út | 1,26 / 0,94 µs, 0 bájt | 0,14 / 0,12 µs, 0 bájt | 0 bájt ✅ |
| C1 (P06-os 200 mező): első kirajzolás / újrarajzolás / tétlen | 12,1 ms / 0,019 ms / 0 bájt | 9,3 ms / 0,016 ms / 0 bájt | változatlanul ✅ |
| P02-referencia (grafika nélkül): play mode-belépés | 31,3 ms (P02: 29,8 ms, +5%) | – | ±10% ✅ |

### 3.2 Végső sor
| # | Lépés | Kimenet (kivonat) |
|---|---|---|
| 01 | `dotnet test src/Nexyl.sln` | `Passed: 371`, `Passed: 20` |
| 02 | `tools/build-generators.ps1 -Verify` | mindkét generátor `upToDate=True` (`5a0b5452…`, `fb789066…`) |
| 03 | `tools/verify-pure-isolation.ps1` | `Pure isolation: PASSED` |
| 04 | `tools/verify-coverage.ps1` | `lineRate=99,71%`, `Coverage: PASSED` |
| 05 | `run-unity-tests -Project Sandbox/UnityLatest -Platform All` | `[EditMode] 203/203`, `[PlayMode] 6/6` |
| 06 | `… -Project Sandbox/Unity7` | `[EditMode] 203/203`, `[PlayMode] 6/6` |
| 07 | `tools/verify-clean-import.ps1` | `unity=6000.6.11f1 exit=0`, `Clean import: PASSED` |
| 08 | `… -Project Sandbox/Unity7` | `unity=7000.0.0a22 exit=0`, `Clean import: PASSED` |
| 09 | `tools/verify-warnings-as-errors.ps1` | `Warnings as errors: PASSED` |
| 10 | `tools/build-il2cpp-smoke.ps1 -Clean` | `NEXYL_SMOKE_OK backend=IL2CPP` |
| 11 | `… -Project Sandbox/Unity7 -Clean` | `NEXYL_SMOKE_OK backend=IL2CPP` |
| 12 | `run-unity-tests -Platform EditMode -Category Performance -Graphics` | 11/11 |
| 13 | ugyanez a 7-en | 11/11 |
| 14 | ugyanez `-Graphics` nélkül (P02-referencia) | 3 zöld, 8 `Ignored` (az inspector-mérés grafikát kér, K-22) |
| 15 | `tools/verify-pipeline-adapter.ps1` | `adapterCompiled=True … success=True`, `Pipeline adapter: PASSED` |
| 16 | `tools/verify-setup-fresh-project.ps1` | `plan=19 dryRun=PlannedOnly unchanged=True apply=Succeeded applied=19 secondPlan=0` |

## 4. A befejezési feltételek állapota

| Feltétel | Állapot | Bizonyíték |
|---|---|---|
| 1. A kifejezés-parser az L1-ben legalább 90%-ban lefedve | ✅ 99,71% | E1, E2 |
| 2. A nem szerializált tagok szerkesztése Undo-képes | ✅ 18/18 + 2, a 6.6-on és a 7-en | E4, E5, E8 |
| 3. A 2. hullám attribútumai teszteltek | ✅ 30/30 + szemantika, a 6.6-on és a 7-en | E7 |
| Handoff 5.: a P06 4. feltétele (a saját játék egy éles komponense) | ⏳ **Nyitott:** még nincs játékprojekt (`D-061` 1.); átkerül a P08-ba | – |
| Handoff 5.: a P05 4. feltétele (2 hét saját használat, fájdalomnapló) | ⏳ **Nyitott:** naptári idő, nincs projekt és napló | – |

## 5. Mi készült el

| Elem | Verzió | Tartalom |
|---|---|---|
| `com.nexyl.inspector` | 0.2.0 | Kifejezésnyelv (`Editor/Pure/Expressions`); `[ShowInInspector]`, `MemberSource`, `MemberUndoState`, `MemberAccess`; paraméteres `[Button]`; beágyazott osztályok (`FieldPath`, csomópontonkénti `ProcessorContext`); 9 új attribútum, 4 drawer, 3 processzor, TabGroup; az 1. hullám attribútumai property-ken is; NXL2008…2011; NXL2003 megszűnt |
| `Nexyl.Inspector.Generator` | 0.2.0 | Elrendezésformátum 2: `property` sor, típusos kifejezés-olvasók (`TryGetNumber`, `TryGetEnum`, `TryGetString`, `TryGetObject`); az editor az 1. formátumot is olvassa |
| `tools/` | – | `verify-coverage.ps1` (coverlet, `D-003`) |
| core, serialization, setup, workflow, Sandbox | változatlan | – |

A tesztszámok: dotnet 371 (L1) + 20 (L2); Unity EditMode 203, PlayMode 6 mindkét verzión; teljesítmény 11.

## 6. Eltérések a tervtől

| Eltérés | Ok | Döntés |
|---|---|---|
| A beágyazott struct, a tömb- és listaelem nincs benne | A struct olvasása minden frissítéskor boxolna; a listák saját drawert kívánnának | `D-065` |
| A beágyazott típusokra nincs generált elrendezés | A generátor csak `MonoBehaviour`/`ScriptableObject`-re fut; a lefordított delegált allokációmentes | `D-065` 3. |
| A ValidateInput feltételt kap (bool tag vagy kifejezés), nem validáló metódust paraméterrel | A `D-062` A szintű nyelve | `D-061` 4. |
| A T05 egy commit lett attribútumonkénti helyett | A kilenc attribútum közös modellt (fajták, sorok, drawerek) módosít | – |
| A C2-mérés új célkomponensen fut | A P06-os 200 mezős mérés összevethető maradt | – |
| A T07 nem készült el | Nincs még játékprojekt | `D-061` 1. |

## 7. Tanulságok és csapdák

1. **„Fake null” Undo után** (K-26): a deszerializált null objektumreferencia nem C#-`null`, ezért a cast kivételt dob, és egy Undo-eseményben dobott kivétel csendben elveszik. A bukó teszt és egy célzott próba 15 perc alatt megtalálta.
2. **A Unity 7 fordítója szigorúbb** (K-27): a `Type.IsSerializable` ott hiba. A „mindkét Sandbox minden változás után” szabály ismét megtérült.
3. **A `SerializedObject.targetObjects` minden hívásnál új tömb:** a tétlen frissítésben ez sértené a 0 bájtos költségvetést. Építéskor kell gyorsítótárazni.
4. **Egy `[SerializeReference]` példány nem osztható meg** több objektum között: multi-editnél objektumonként új példány kell.
5. **UI Toolkit:** a `MinMaxSlider` értéke panel nélkül nem töltődik ki a `BindProperty`-től; kötés előtt explicit értéket kell adni.
6. **A coverlet és a `PathMap`:** a `/_/` útvonal miatt a coverlet „forrás nélküli” assemblyként kizárja a kódot; ezért kell az `ExcludeAssembliesWithoutSources=None`.

## 8. Nyitott tételek

- **P06 4. és P05 4. feltétel (P08):** játékprojekt, `file:` telepítés, egy éles komponens, két hét fájdalomnapló.
- **Push:** a P07 commitjai és a `com.nexyl.inspector/v0.1.0`, `v0.2.0` tag a tulajdonos kérésére.
- **A Unity 7 béta megjelenésekor:** a `Sandbox/Unity7` átállítása, a spike-ok újrafuttatása.
- **P12:** lista- és tömbelemek Nexyl-attribútumai, listakeresés (FR-INS-13), statikus inspectorablak (FR-INS-11).
