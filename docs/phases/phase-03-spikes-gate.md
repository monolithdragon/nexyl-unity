# PHASE 03 – Technikai spike-ok és döntési kapu

**Állapot:** kész (2026-11-28) · **Előző:** P02 · **Következő:** P05 (a P04 kimarad, `D-046`) · **Repó:** `monolithdragon/nexyl-unity`, `main`
**Környezet:** Windows 11, Unity 6000.6.11f1 és 7000.0.0a22, .NET 10.0.404, Windows PowerShell 5.1. 6.3 LTS nincs telepítve (`D-044`).

## 1. Mi volt a cél, egyszerűen

Mielőtt termékkód készül, a P03 kis, eldobható kísérletekkel (**spike**-okkal) megmérte a legnagyobb bizonytalanságokat:
- működik-e a Graph Toolkit a nekünk kellő módon,
- van-e értelme a Reload Doctornak,
- mit tör el a Unity 7.

A fázis egy **döntési kapuval** zárul: a mérések alapján eldől, mi épüljön és milyen sorrendben. A spike-kód a `Spikes/` mappában van. Csomag nem hivatkozik rá, és nem kerül át a termékbe.

## 2. Fogalmak röviden (kezdőknek)

| Fogalom | Mit jelent itt |
|---|---|
| **Spike** | Időkorlátos, eldobható kísérlet egy kérdés megválaszolására. A kimenete mérés és döntés, nem termékkód |
| **UAL0010…0021** | A Unity 6.5+ saját Roslyn-analyzerei (`Unity.Analyzers.LongLiving`). Jelzik a domain reload nélkül megmaradó statikus állapotot |
| **`[AutoStaticsCleanup]`** | Unity 6.5+ attribútum: a Unity kódgenerátora play mode-belépéskor visszaállítja a típus statikus mezőit. `partial` típus kell hozzá |
| **GTK** | Graph Toolkit: a Unity gráfszerkesztő-keretrendszere. A 6.4-től az Editor beépített modulja, és csak editor-oldali (runtime nincs benne) |
| **Version Defines** | Asmdef-beállítás: egy csomag jelenléte és verziója alapján fordítási szimbólumot definiál. A Define Constraints ettől teszi függővé az assembly fordítását |
| **Pillanatkép-diff** | Statikus mezők értékének összevetése két play mode-belépés között: ami megváltozott, az „szivárog” |

## 3. A kapu döntései (ROADMAP P03, 7 befejezési feltétel)

Mind **Javasolt** státuszú (`D-024`): érvényesek, amíg a tulajdonos felül nem bírálja őket.

| # | Feltétel | Döntés | Hol |
|---|---|---|---|
| 1 | Reload Doctor go/no-go | **No-go** önálló nyilvános termékként; a P04 kimarad, a P05 lép előre. Indok: a Unity 6.5+ maga detektál (UAL, pontos sorral), resetel (`[AutoStaticsCleanup]`) és javít (CodeFixProvider); a Unity 7-en ez alapból be van kapcsolva. A saját előny mérhető, de keskeny | `D-046`, 5.3 és 5.6 |
| 2 | GTK go/no-go, a Graph minimum Unity-verziója | **Go**; a Graph minimuma **6000.6**. Az importer és az executor ugyanazzal a forrással fut a 6.6-on és a 7-en; egy 1 000 csomópontos lánc egy tickje < 0,01 ms, 0 alloc | `D-047`, 5.2 |
| 3 | `D-005` megerősítése, `D-008` és `D-025` lezárása | A `D-005` helyett: **minimum 6000.6 minden csomagra** (`D-045`). `D-008` → `D-048`: a `com.nexyl.*` belső munkanév, az Asset Store-on publisher-namespace, a „Nexyl” nem nyilvános márka. `D-025` → `D-049`: az első nyilvános kiadás a P09 fizetős terméke az Asset Store-on (UPM vagy `.unitypackage`) | `D-045`, `D-048`, `D-049` |
| 4 | Workflow-funkciók sorrendje (P05) | **Halasztva a P05 elejére:** fájdalomnapló nem készült (`D-044` 2.), ezért a T10 kimaradt | 5.10 |
| 5 | Az első vertikális modul | **Dialógus- és narratívagráf** (feltételes, a P08 elején megerősítendő; második jelölt az állapotgép) | `D-050`, 5.9 |
| 6 | Fázissorrend | **P05 → P06 → P07 → P08 → P09 → P10 → P11 → P12.** Alternatíva (a tulajdonos döntése): bevétel-elsőbbségnél a P08–P09 a P05 után | `D-051` |
| 7 | Spike-onként 1 oldal, `KNOWN_ISSUES.md` frissítve | Az 5. fejezet; új: K-09…K-14, R-28, R-29; lezárva: R-24, R-25, B-01, B-02, B-04, U-06…U-09, U-12, U-13 | `KNOWN_ISSUES.md` |
| T00 | 6.3 LTS-pótlás | **Indokoltan elhalasztva** (a tulajdonos döntése, `D-044`), majd **tárgytalan** (`D-045`: a minimum 6000.6) | `D-044`, `D-045` |

## 4. Bizonyítékok

Az `artifacts/` gitignore-olt; a kivonatok a 2026-11-28-i futásokból származnak. Windowson minden szkript a `powershell -NoProfile -ExecutionPolicy Bypass -File` előtaggal fut.

| # | Mit bizonyít | Parancs | Kimenet (kivonat) | Artefakt |
|---|---|---|---|---|
| E0 | Zöld kiindulás | `dotnet test src/Nexyl.sln`; `tools/run-unity-tests.ps1 -Project Sandbox/UnityLatest -Platform All` | `Passed: 82`, `Passed: 7`; `[EditMode] 17/17`, `[PlayMode] 5/5`, `Unity tests: PASSED` | `artifacts/unity/*.xml` |
| E1 | T01: friss források | Unity Release API, `packages.unity.com`, webes keresés | 7000.0.0a22 a legfrissebb (ALPHA), Preview nincs; GTK = modul 6000.4-től; Pipeline 1.0.1 | `DATA_SOURCES.md` S-34…S-40 |
| E2 | T06: Unity 7 kompatibilitás | `Spikes/p03-unity7/run-spike.ps1` és `… -Workarounds -Name unity7-run2` | 1. futás: `import=1` (15× UAL0010/13 a `Nexyl.Core`-ban, Rider CS9273). 2. futás: `import=0` (0/0), `[PlayMode] 5/5`, EditMode 16/17 (`ApiCompatibility NET`), `NEXYL_SMOKE_OK backend=IL2CPP`, `Warnings as errors: PASSED` | `artifacts/spikes/unity7-run1/`, `unity7-run2/summary.json` |
| E3 | T03: statikus scan, forráshely, diff, csapdák | `Spikes/p03-statics/run-spike.ps1` | `exact=29/30 TP=16 FP=0 FN=0 located=29/29`; perf: `types=5003 statics=20000 scan=363ms`; diff: `expectedLeaks=17 detected=16 unexpected=0 handledButLeaked=0`, EditMode 1/1; UAL: 133 figyelmeztetés; próba: CS0260 ×2 | `artifacts/spikes/statics/{scan,perf,leaks,ual,probe}.json` |
| E4 | T05: Pipeline-adapter | `Spikes/p03-pipeline/run-spike.ps1` | `[A-none] adapterCompiled=false 0/0` · `[B-current] 1.0.1 adapterCompiled=true 0/0`, `nexyl.spike scan` a 197 parancs között, `directInvokeExit=Success` · `[C-old] 0.10.0-exp.1 adapterCompiled=false 0/0` | `artifacts/spikes/pipeline/summary.json` |
| E5 | T02: GTK | `Spikes/p03-gtk/run-spike.ps1` és `… -UnityVersion 7000.0.0a22` | 6.6: `result=1001 tick=0,0077ms alloc=0 ok=True`; 7: `result=1001 tick=0,0044ms alloc=0 ok=True`; mindkettő 0/0 | `artifacts/spikes/gtk-6000.6.11f1/gtk.json`, `gtk-7000.0.0a22/gtk.json` |
| E6 | T04: Hierarchy API | `Spikes/p03-hierarchy/run-spike.ps1` és `… -UnityVersion 7000.0.0a22` | Az `int`-es callback mindkettőn CS0619; az EntityId-s callback és a 6 `HierarchyWindow` event azonos; az `InitializingView` a 7-ből hiányzik | `artifacts/spikes/hierarchy-*/hierarchy.json` |
| E7 | T07–T09: kutatás | Webes források, RDAP | Fizetős UPM: ellentmondásos; namespace: domain vagy jogi név; `nexyl.com/.net/.app` foglalt | `DATA_SOURCES.md` S-37…S-39; részletek: `docs/private/p03-market-notes.md` (nem commitolt) |

## 5. Spike-oldalak

### 5.1 T01 – Források és indítás
- A gyors források 90 napnál frissebbek voltak, de a kapu miatt mégis újraellenőriztük őket.
- **Négy fontos változás:**
  1. A Unity 7 Preview még nincs (S-34).
  2. A GTK a 6000.4-től modul (S-35).
  3. A Pipeline 1.0-s (S-36).
  4. A fizetős UPM státusza ellentmondásos (S-37, S-38).
- A kérdésekre adott válaszok és az alapértelmezések: `D-044`.

### 5.2 T02 – Graph Toolkit
- **Kérdés:** építhető-e GTK-ra importer és allokációmentes runtime? Mennyit változik az API? Engedi-e a licenc?
- **Módszer:** a gráf programozottan épül (`GraphDatabase.CreateGraph`, `AddNode`, `Connect`, `CreateConstantNode`). Egy `ScriptedImporter` a gráfot topologikus sorrendben GTK-független `[SerializeReference]` modellé alakítja; egy executor pedig slot-tömbön futtatja.
- **Eredmény:**
  - 1 000 `AddNode` → 2 001 runtime-csomópont, eredmény 1001 (helyes).
  - Tick: 0,0077 ms (6.6, Mono) és 0,0044 ms (7, CoreCLR), **0 bájt** allokáció.
  - Ugyanaz a forrás fordul mindkét verzión.
  - A dokumentált API 6.6 → 7: 193 → 383 tag, 0 eltávolított.
  - Licenc: modul, illetve Unity Package Distribution License; a Nexyl csak hivatkozik rá.
- **Csapda:** az importer által létrehozott `ScriptableObject` csak azonos nevű fájlban lehet (K-14).
- **Nem mértük:** a 6.3-as csomagváltozatot (nincs 6.3), az IL2CPP-t a gráf-runtime-mal (a P08 feltétele), és a szerkesztő UI-t.
- **Javaslat:** go; minimum 6000.6 (`D-047`).

### 5.3 T03 – Statikus állapot (Reload Doctor)
- **Kérdés:** megbízható-e a scan publikus API-val? Meghatározható-e a forráshely (`U-06`)? Működik-e a pillanatkép-diff? Mi a helyzet a `partial`-csapdával? Mit tud már a Unity?
- **Módszer:** 30 esetes korpusz, `[Expect]` jelöléssel, amely rögzíti a besorolást és a sort. Ehhez jött egy 5 000 típusos generált korpusz, a Unity UAL-analyzere `Default.globalconfig`-gal, és fordítási próbák.
- **Eredmény:**
  - **Saját scan:** 16/16 beavatkozást igénylő találat, 0 téves; 5 003 típus 363 ms alatt (NFR-04: ≤ 5 s).
  - **Forráshely:** a szövegheurisztika 29/29 pontos, de naivan lassú (763 s 20 000 tagra), ezért fájlonkénti index kell.
  - **Diff:** a várt szivárgásból 16/17-et találta, 0 téves riasztással. A `Lazy<T>` tartalmát nem látja.
  - **A Unity 6.6 UAL-ja:** 15/16 találat (a `readonly int[]` kimarad), 13-ból 7 téves jelzés, a részleges kézi resetet nem különbözteti meg. Kódjavítást (CodeFixProvider) is szállít.
  - **`[AutoStaticsCleanup]`:** a 6.6-on resetel. `partial` nélkül CS0260, a befoglaló típuson is (K-01 megerősítve).
- **Javaslat:** no-go (`D-046`). A Nexylnek magának meg kell felelnie a UAL-nak (`D-052`, K-09).

### 5.4 T04 – Hierarchy API
- **Eredmény:**
  - Az `int`-es `hierarchyWindowItemOnGUI` a 6.6-on és a 7-en is hibaszintű obsolete.
  - A `hierarchyWindowItemByEntityIdOnGUI` mindkettőn működik.
  - A `Unity.Hierarchy.Editor.HierarchyWindow` statikus eventjei (`BindViewItem`, `PopulateContextMenu`, `GetTooltip` stb.) és az oszlop- és cella-descriptor attribútumok azonosak. Egyetlen eltérés: az `InitializingView` a 7-ből hiányzik.
- **Nem mérhető batchmode-ban:** melyik Hierarchy-ablak az alapértelmezett.
- **Javaslat (P11):** elsődleges backend a `HierarchyWindow` API (6.6+), tartalék az EntityId-s callback; verzióhatár 6000.6 (`U-07`).

### 5.5 T05 – Pipeline-adapter
- **Eredmény:**
  - Az `A-16` igazolva (Version Defines + Define Constraints).
  - Az attribútumok a `Unity.Pipeline.Attributes`-ban vannak, define-constraint nélkül.
  - A `CommandEffect` (ReadOnly, Idempotent, Additive, Destructive) jól illeszkedik a Nexyl dry-run és destruktív-parancs modelljéhez.
  - A Pipeline dokumentációja maga is ezt az opcionális-adapter mintát ajánlja.
- **Megjegyzés:** a Pipeline telepítve egy localhost-szervert indít. Ez a felhasználó választása, és nem a Nexyl hálózati forgalma (`D-018`).
- **Javaslat:** a `D-009` változatlan; az adapter minimuma `com.unity.pipeline` 1.0.0.

### 5.6 T06 – Unity 7 (7000.0.0a22, tájékoztató)
- **Törések:**
  - K-09: UAL0010/0013 → hiba a `Nexyl.Core`-ban.
  - K-10: C# 14, a Rider 3.1.0 nem fordul.
  - K-11: az `ApiCompatibilityLevel` `NET`-re vált.
- **Ami működik (a megkerülések után):**
  - tiszta import (0/0, 29 s),
  - PlayMode 5/5 (a lifecycle-reset két belépéssel),
  - a generátor és az IL2CPP smoke (`NEXYL_SMOKE_OK`),
  - a warnings-as-errors próba (`A-17` a 7-en is igaz),
  - a GTK és a Hierarchy spike.
- **Javaslat:** a P05 első feladata a K-09 javítása (`D-052`), és egy `Sandbox/Unity7` tájékoztató CI-elemként (`D-045`). A Preview megjelenésekor meg kell ismételni.

### 5.7 T07 – Asset Store-kutatás
- Létező publisher kell, magánszemélynél Persona-azonosítással (5–7 munkanap).
- A namespace domainből vagy a jogi névből képződik, és utólag csak a supporton át módosítható.
- A termékek között megosztott függőség külön termék.
- A fizetős UPM forrásai ellentmondásosak **[SZOLGÁLTATÓFÜGGŐ]**.
- **Javaslat:** `D-048`, `D-049`; a publisher-regisztráció a P08 közben induljon.

### 5.8 T08 – Név és domain
- A `nexyl.com`, `.net` és `.app` foglalt; a `.dev`, `.games` és `.org` szabad.
- A „Nexyl” más termékek neve is, az egyiknél jogi vitával.
- **Javaslat:** a „Nexyl” csak belső kódnév (`D-048`). Kézi védjegy-ellenőrzés csak akkor kell, ha mégis nyilvános lesz.

### 5.9 T09 – Piaci validáció
- **Statikus állapot:** nincs dedikált versenytárs, de a Unity beépített eszközei zárják a rést (`R-11`).
- **GTK:** erős a jel a runtime-hiányra (NodeCanvas-értékelés, xNode-fórum); a Unity saját mintája a vizuális regény.
- **Inspector:** az Odin értékelései pozitívak; önálló termékként nem életképes (`R-12`).
- A 20 felhasználási eset **hipotézis**. A részleteket nem commitoljuk (`R-27`): `docs/private/p03-market-notes.md`.
- **Korlát:** kis minta (`R-29`).

### 5.10 T10 – Fájdalomnapló
- Nem készült (`D-044` 2.), ezért a T10 kimaradt. A P05 Workflow-sorrendje a P05 elején dől el: két hét napló, vagy a tulajdonos top 3 időrablója.

## 6. Eltérések a tervtől

| Eltérés | Ok | Döntés |
|---|---|---|
| T00 (6.3 LTS) nem futott | A tulajdonos nem kérte a telepítést | `D-044`, majd `D-045` |
| A spike-ok a 6.6-on és a 7-en futottak, 6.3-on nem | Nincs 6.3 a gépen | `D-044` |
| A Unity 7 Preview helyett alpha | A Preview még nem jelent meg (S-34) | A Preview-n megismétlendő (P05) |
| A T09-ben nincs interjú, a 20 eset hipotézis | Egy fő, AI-kutatás, kis minta | `R-29`, a P08 előtt pótolandó |
| A T10 kimaradt | Nincs fájdalomnapló | P05 eleje |

## 7. Tanulságok és csapdák

1. A Unity a 6.5–7 között beépítette a domain reload nélküli munkát támogató eszközöket (UAL, `[AutoStaticsCleanup]`, kódjavítás). Egy eszköztermék előtt mindig meg kell nézni a Unity saját analyzereit és a Project Auditort is.
2. A `-warnaserror` jó kapu, de a Unity új alapértelmezett analyzerei (Unity 7) minden Nexyl-assemblyt eltörhetnek. A Unity 7-es tájékoztató CI ezért fontos.
3. A Unity 7 C# 14-gyel fordít, a Nexyl C# 9-cel ír (`D-006`): a régi kód új kulcsszavakba ütközhet (`field`).
4. Hibaszintű obsolete-ok a 6.6-on (K-12). Az EntityId-alapú API-k a 6.6+ alapjai.
5. A naiv szöveges keresés nagy projekten órákig tarthat; mindig indexet kell építeni.
6. A Windows PowerShell 5.1 az üres string paramétert elnyeli (`-UnityVersion ''`). A spike-szkriptek ezért paraméter nélkül futnak az alapverzión.

## 8. Nyitott tételek (a P05-be és később)

- **P05 eleje:** K-09 javítása (`D-052`) bukó teszttel; `Sandbox/Unity7` (tájékoztató); a K-11 teszt verziófüggővé tétele; a Rider-csomag frissítése a Unity 7-hez (K-10); a `package.json`-ok `"unity": "6000.6"` értékre állítása (`D-045`); a fájdalomnapló vagy a top 3 időrabló.
- **A Unity 7 Preview megjelenésekor:** a `Spikes/p03-unity7` és a GTK- és Hierarchy-spike megismétlése (`A-06`, `A-10`).
- **P08 eleje:** a `D-047`, `D-050` megerősítése (GTK-kiadási jegyzetek, `R-28`, 5–10 fórumszál, 3 interjú); publisher-regisztráció; a fizetős UPM igazolása (`A-08`); a minimum felülvizsgálata a 6.7 LTS-sel.
- Az `Assets/` alóli kézi ellenőrzés (FR-CORE-05) és a `com.nexyl.serialization` tag a P02-ből nyitott; a `D-049` miatt nem sürgős.
