# Nexyl – Architektúra

Állapot: P01, 2026-11-28. **Ez a dokumentum felváltja a `claude/nexyl-architektura.md` tervezetet.** Ellentmondás esetén ez az irányadó.
Jelölések: lásd `PROJECT_STATE.md`. Források (S-xx): `DATA_SOURCES.md`. Döntések (D-xxx): `DECISIONS.md`.

---

## 1. Architekturális hajtóerők

### 1.1 Minőségi célok, fontossági sorrendben
1. **Adatbiztonság:** a felhasználó adatai soha nem vesznek el csendben (NFR-05).
2. **Stabilitás a Unity-verziók között** (6.6 → Unity 7 / CoreCLR; a P03 kapu óta, `D-045`) (NFR-01, NFR-02).
3. **Fejleszthetőség egy fővel, AI-támogatással:** kis, jól elhatárolt egységek, erős tesztek, írásos döntések.
4. **Teljesítmény nagy projekteken** (NFR-04).
5. **Megfelelés** az Asset Store szabályainak és a Unity Package Guidelines-nak (NFR-14).

### 1.2 Kényszerek
| ID | Kényszer | Eredet |
|---|---|---|
| K1 | A szállított csomagokban nincs harmadik féltől származó függőség | `D-002` (tulajdonos) |
| K2 | Csak publikus Unity API; belső editor API-t reflectionnel nem érünk el | `D-010`, Asset Store 2.5.g (S-22) |
| K3 | C# 9 és .NET Standard 2.1 API-felület, amíg a Unity 7 nem ad .NET 10-et | `D-006`, S-03, S-15 |
| K4 | Helyes működés domain reload nélkül (Fast Enter Play Mode, code reload) | `D-011`, S-12, S-14, Asset Store 2.5.h |
| K5 | 100%-ban offline működés, nincs telemetria | `D-018` |
| K6 | 1 fejlesztő **[FELTÉTELEZÉS]** `A-01` | – |

## 2. Alapelvek

1. **A játék vezeti a frameworköt** (dogfooding, `D-004`).
2. **A függőség csak lefelé mutat.** Runtime kód soha nem hivatkozik editor kódra. Ezt az asmdef-ek kényszerítik ki.
3. **A Core vékony marad.** Minden publikus típus támogatási ígéret, ezért alapból minden `internal`.
4. **A parancsréteg a gerinc.** A menü, a gyorsbillentyű, a gomb, a teszt és a CLI ugyanazt a parancsobjektumot hívja (`D-009`).
5. **Az instabil API-kat elszigeteljük.** A kísérleti és preview Unity API-k (Graph Toolkit, új Hierarchy, Pipeline) mindig külön assemblyben vannak, feltételes fordítással és tartalék úttal.
6. **A Nexyl csak azt oldja meg, amit a Unity nem.** Ahogy a Unity fejlődik, a Nexyl érintett része zsugorodik (pl. szerializáció, `D-021`).
7. **Explicit állapot.** Nincs rejtett statikus állapot; minden reset regisztrált és tesztelt (`D-011`).
8. **Fail-closed, de adatvesztés nélkül.** Hibás vagy ismeretlen bemenetnél a műveletet megállítjuk és diagnosztikát adunk, az eredeti adatot pedig megőrizzük.

## 3. Technológiai terv (ellenőrizve a hivatalos dokumentációból, 2026-11-28)

| Terület | Választás | Ellenőrzött követelmény / tény | Forrás |
|---|---|---|---|
| Minimum Unity | **6000.6** (`D-045`, P03 kapu; korábban 6.3 LTS, `D-005`) | Tesztelt verzió; a GTK a 6000.4-től modul; a Lifecycle- és az EntityId-API mindenhol elérhető. Az Asset Store 2022.3-at vagy újabbat vár | S-22, S-35, S-40 |
| Editor OS (6.3) | Windows, macOS, Linux | Windows 10 21H1+ (x64) vagy Windows 11 21H2+ (Arm64); macOS Ventura 13+; Ubuntu 22.04/24.04; ajánlott RAM 8 GB. IL2CPP-hez Windowson Visual Studio 2019+ C++-eszközökkel és Windows SDK 10.0.19041.0+, macOS-en Xcode kell | S-01 |
| Nyelv | C# 9 (Roslyn) | **Nem támogatott 6.3-ban:** init-only setter, module initializer, kovariáns visszatérési típus, localsinit-elnyomás, bővíthető hívási konvenció. A Unity-szerializáció nem támogatja a recordokat | S-03 |
| .NET API-szint | .NET Standard 2.1 (vagy .NET Framework 4.8 + Unity) | Csak a .NET Standard 2.1-ben meglévő API-kat használjuk (hordozhatóság, Unity 7 felé) | S-04 |
| Unity 7 irány | Felkészülés, nem célverzió | A 7.0 alpha (2026-10-05) CoreCLR editor, egyelőre C# 9 / .NET Standard 2.1. A .NET 10 és C# 14 később jön, dátum nélkül. Az első támogatott 7.0 a 6.7 LTS-sel tart paritást **[SZOLGÁLTATÓFÜGGŐ]** | S-15, S-16 |
| Editor UI | UI Toolkit | IMGUI csak ott, ahol a Unity API kényszeríti (régi Hierarchy-callback) | `D-022` |
| Kódgenerálás | Roslyn source generator | .NET Standard 2.0 osztálykönyvtár, `Microsoft.CodeAnalysis.CSharp` **4.3**, release build, `RoslynAnalyzer` asset-label, platformok kikapcsolva. Hatókör: az asmdef-mappában lévő analyzer csak arra az assemblyre és a rá hivatkozókra hat | S-05, S-06 |
| Feltételes fordítás | asmdef Version Defines + Define Constraints | A Version Defines szimbólumai Define Constraintként is használhatók, így egy assembly csak akkor fordul, ha egy csomag adott verziója jelen van | S-07 |
| Csomagformátum | UPM | Ajánlott layout és asmdef-elnevezés (`Nexyl.<Csomag>[.Editor][.Tests]`); kisbetűs `package.json`; CHANGELOG Keep a Changelog formátumban | S-08, S-09 |
| Tesztelés | Unity Test Framework (core csomag, a Unity saját NUnit 3.5-alapú változata) és `dotnet test` | Az UTF az editor része, nem külső függőség | S-10 |
| Típusfelderítés (editor) | `TypeCache` | Natív cache-ből gyorsabb, mint a reflection | S-11 |
| Statikus reset | 6.5+: Lifecycle Management API (`Unity.Scripting.LifecycleManagement`). A 6.3–6.4-es ág (`RuntimeInitializeOnLoadMethod(SubsystemRegistration)`, `InitializeOnEnterPlayMode`, `AssemblyReloadEvents`) a `D-045` óta nem szükséges | A `[AutoStaticsCleanup]` 6.5-től létezik, és `partial` típust igényel (CS0260, K-01). A Unity 7-en a UAL0010/0013 alapból figyelmeztetés: a Nexyl statikus tagjai `[NoAutoStaticsCleanup]`-ot kapnak (`D-052`, K-09) | S-12, K-01, K-09 |
| CLI-integráció (opcionális) | `com.unity.pipeline` adapter | Kísérleti csomag (névkonvenció a 0.9.0-exp.1-től változott); Unity 6.0+; helyi HTTP/JSON API; `[CliCommand]`/`[CliArg]` **[SZOLGÁLTATÓFÜGGŐ]** | S-18, S-19 |
| Gráf-szerkesztő (P08) | `com.unity.graphtoolkit` | Kísérleti; csak szerkesztő oldal, runtime-backendet nem ad **[SZOLGÁLTATÓFÜGGŐ]** | S-20 |
| Új Hierarchy (P11) | `Unity.Hierarchy` API és a régi callback | Az új Hierarchy beállítás a dokumentáció szerint preview **[SZOLGÁLTATÓFÜGGŐ]** | S-21 |
| Fejlesztői toolchain | .NET 10 SDK (LTS), Git, PowerShell 7, GitHub Actions | Csak fejlesztéshez, nem kerül a csomagokba **[FELTÉTELEZÉS]** `A-02`, `A-03`, `A-05`, `D-003` | – |

## 4. Rétegek

```mermaid
flowchart TB
  L1["Réteg 1: Saját játékok (az igények forrása)"]
  L2["Réteg 2: Vertikális modulok: dialógus · küldetés · állapotgép"]
  L3["Réteg 3: Termékek: Graph Runtime (fizetős) · Projekt-validátor (a Reload Doctor no-go, D-046)"]
  L4["Réteg 4: Editor modulok: Hierarchy · Setup · Workflow"]
  L5["Réteg 5: Editor alap: Nexyl.Core.Editor · Nexyl Inspector"]
  L6["Réteg 6: Runtime alap: Nexyl.Core · Nexyl Serialization"]
  L7["Réteg 7: Unity 6.6 … Unity 7 (UTF, TypeCache, UI Toolkit, opcionálisan GTK és Pipeline)"]
  L1 --> L2 --> L3 --> L4 --> L5 --> L6 --> L7
```
A nyíl azt jelenti, hogy „használja”. Egy réteg csak az alatta lévőket használhatja.

## 5. Csomagok és assemblyk

### 5.1 Csomagok **[FELTÉTELEZÉS: munkanév]** `D-008`
| Csomag | Tartalom | Réteg | Első fázis |
|---|---|---|---|
| `com.nexyl.core` | Naplózás, diagnosztika, életciklus, stabil hash, útvonal-feloldás, parancsréteg, beállítás-szkópok, `SceneReference` | Runtime + editor alap | P02 |
| `com.nexyl.serialization` | Saját szerializáló, source generator, formátum, típusazonosítók, migrációk | Runtime alap | P02 (toolchain-váz), P10 |
| `com.nexyl.inspector` | Attribútumok (runtime) és property tree, értékforrások, drawer-lánc, kifejezések, UI kit (editor) | Editor alap | P06 |
| ~~`com.nexyl.reload-doctor`~~ | Statikus állapot elemzése és migrálása | **Nem készül** (`D-046`) | – |
| `com.nexyl.setup` | Projektprofilok | Editor modul | P05 |
| `com.nexyl.workflow` | Konstansgenerálás, jelenetkezelés, navigáció | Editor modul | P05 |
| `com.nexyl.graph` | Graph Runtime | Termék (fizetős) | P08 |
| `com.nexyl.hierarchy` | Adatvezérelt dekorátorok két backenddel | Editor modul | P11 |

A csomag csak akkor jön létre, amikor a fázisa elindul (YAGNI). A P02-ben csak a `core` és a `serialization` váza készül el.

### 5.2 Assemblyk
| Assembly | Csomag | Platform | Hivatkozik | Megjegyzés |
|---|---|---|---|---|
| `Nexyl.Core` | core | Minden | – | Unity-független rész a `Pure/` mappában (`D-014`) |
| `Nexyl.Core.Editor` | core | Editor | Nexyl.Core | Parancsréteg, útvonal-feloldás, beállítások, `TypeCache`-burkoló |
| `Nexyl.Core.Editor.Pipeline` | core | Editor | Nexyl.Core.Editor, `Unity.Pipeline.Attributes` | Csak ha a `com.unity.pipeline` ≥ 1.0.0 telepítve van (`NEXYL_HAS_PIPELINE`); igazolva a P05-ben (`tools/verify-pipeline-adapter.ps1`) |
| `Nexyl.Serialization` | serialization | Minden | Nexyl.Core | A generátor DLL ennek a mappájában van, ezért csak a rá hivatkozó assemblykre fut |
| `Nexyl.Serialization.Editor` | serialization | Editor | Nexyl.Serialization, Nexyl.Core.Editor | – |
| `Nexyl.Serialization.Editor.Inspector` | serialization | Editor | + Nexyl.Inspector.Editor | `NexylSerializedSource`; csak ha az inspector telepítve van (`NEXYL_HAS_INSPECTOR`) |
| `Nexyl.Inspector` | inspector | Minden | Nexyl.Core | Attribútumok `[Conditional("UNITY_EDITOR")]`-dal (`D-013`); a generált kód infrastruktúrája (`NexylGeneratedLayoutAttribute`, `#if UNITY_EDITOR` `NexylEditorHook`); a `Runtime/Analyzers/Nexyl.Inspector.Generator.dll` (`D-041`, `D-058`) |
| `Nexyl.Inspector.Editor` | inspector | Editor | Nexyl.Inspector, Nexyl.Core, Nexyl.Core.Editor | Property tree, értékforrás, processzorok, drawer-lánc, fallback editorok, mező szintű drawer, parancsok (P06) |
| ~~`Nexyl.ReloadDoctor.Editor`~~ | reload-doctor (nem készül, `D-046`) | Editor | Nexyl.Core.Editor | – |
| `Nexyl.Setup.Editor` | setup | Editor | Nexyl.Core.Editor | – |
| `Nexyl.Workflow.Editor` | workflow | Editor | Nexyl.Core, Nexyl.Core.Editor | A P05-ben csak editor assembly kellett; a runtime `Nexyl.Workflow` akkor jön létre, ha runtime-kódja lesz |
| `Nexyl.Graph` / `.Editor` | graph | Minden / Editor | Nexyl.Core / + Unity.GraphToolkit.Editor | A GTK-függés csak az Editor assemblyben van |
| `Nexyl.Hierarchy.Editor` (+ új-API-s backend külön assemblyben) | hierarchy | Editor | Nexyl.Core.Editor | Backend-választás: P11 |
| `*.Tests`, `*.Editor.Tests` | mind | – | a saját csomag + core | UTF |

### 5.3 Függőségi szabályok
1. Runtime assembly soha nem hivatkozik Editor assemblyre.
2. Az editor modulok (hierarchy, setup, workflow) csak a Core-ra épülnek (a Reload Doctor no-go, `D-046`). Modulok nem hivatkoznak egymásra.
3. A termékek a core-ra, a serialization-re és az inspectorra épülhetnek.
4. Az opcionális integrációk levél-assemblyk. Version Defines és Define Constraints vezérli őket; a `package.json`-ben nem szerepelnek függőségként.
5. Nincs körkörös függőség. A `Spikes/` és a `Sandbox/` mappára csomag soha nem hivatkozik.
6. Külső csomagfüggőség csak Unity Registry-csomag lehet (pl. GTK a graph-ban). Asset Store UPM esetén csak Unity-csomag vagy azonos termékbe tartozó csomag lehet függőség (5.2.c, S-22). Ez a terjesztési topológiát is befolyásolja (`D-025`, `R-04`).

```mermaid
flowchart LR
  core[com.nexyl.core]
  ser[com.nexyl.serialization] --> core
  ins[com.nexyl.inspector] --> core
  set[com.nexyl.setup] --> core
  wf[com.nexyl.workflow] --> core
  hie[com.nexyl.hierarchy] --> core
  gr[com.nexyl.graph] --> core
  gr --> gtk[(com.unity.graphtoolkit)]
  ser -. opcionális integráció .-> ins
  core -. opcionális adapter .-> pipe[(com.unity.pipeline)]
```

## 6. Unity 7-biztos kódolási szabályok (S-14 alapján)

| Tilos | Helyette |
|---|---|
| `AppDomain.CurrentDomain.GetAssemblies()` | Editorban `TypeCache` és `CompilationPipeline`; runtime-ban generált regiszter; 7.0-tól `CurrentAssemblies.GetLoadedAssemblies()`, Nexyl-burkolón keresztül |
| `Assembly.Location` (CoreCLR alatt üres) | `PackageInfo`, `AssetDatabase` vagy GUID-alapú útvonal-feloldás |
| `AppDomain.DomainUnload` | `AssemblyReloadEvents`, illetve 6.5+ lifecycle-attribútumok |
| `BinaryFormatter` | Saját szöveges formátum vagy `JsonUtility` |
| `string.GetHashCode()` perzisztált adatban vagy cache-kulcsban | Nexyl stabil hash (FR-CORE-04) |
| Mellékhatásos statikus konstruktor | Explicit inicializálás életciklus-hookból |
| Module initializer, init-only setter, kovariáns visszatérés, record szerializált típusban | Regisztráció `[InitializeOnLoadMethod]` vagy `[RuntimeInitializeOnLoadMethod]` hookkal; hagyományos setter |
| Nem UTF-8 kódolás | UTF-8 BOM nélkül, LF sorvég |
| Szűkítő `IntPtr`-konverziók | 64 bites változatok |
| Előre fordított DLL a csomagban (kivéve az analyzer- és generátor-DLL-eket) | Forráskódos terjesztés (a Unity 7 TFM-váltása megtörheti a DLL-eket) |

## 7. Adatfolyamok

### 7.1 Inspector: olvasás és írás (C1–C3)
```mermaid
sequenceDiagram
  participant U as Felhasználó
  participant E as Nexyl editor (UI Toolkit)
  participant T as Property tree
  participant S as IValueSource
  participant UN as Unity (SerializedObject · Undo · Prefab)
  U->>E: objektum(ok) kijelölése
  E->>T: fa építése a célobjektumokra
  T->>T: tagfelderítés (L1 cache) · attribútum-processzorok · drawer-lánc
  T-->>E: csomópontok és drawerek
  U->>E: érték módosítása
  E->>S: érték írása
  alt Unity-szerializált tag (C1)
    S->>UN: SerializedProperty → ApplyModifiedProperties (Undo és prefab override automatikus)
  else Nem szerializált tag (C2)
    S->>UN: Undo.RecordObjects(minden cél) → setter (csak editorban)
  else Nexyl-szerializált tag (C3)
    S->>UN: Undo.RecordObjects → érték → szerializáló → SetDirty · RecordPrefabInstancePropertyModifications
  end
  S-->>E: OnValueChanged callbackek
```
**Írási szabály:** Unity-szerializált adatot kizárólag `SerializedProperty`-n át írunk. Gomb- és metódushívás előtt `Undo.RecordObjects` fut az összes kijelölt objektumra. Ha egy drawer hibát dob, az adott csomópont a Unity alap `PropertyField`-jére esik vissza, hibajelzéssel, és a többi csomópont tovább működik.

**Kirajzolási szintek (P06-T01, `D-058`, az A-19 igazolva):**
1. generált, típusonkénti `CustomEditor` a Nexyl-attribútumos típusokra (`#if UNITY_EDITOR`, a típus assemblyjében, hookkal a `Nexyl.Inspector.Editor` felé);
2. fallback editor (`isFallback = true`) a generátor nélküli Nexyl-típusokra; a nem Nexyl-típusok a Unity alap inspectorát kapják;
3. `PropertyDrawer`-tartalék a mező szintű attribútumokra, felhasználói vagy idegen editor alatt.

A felhasználó saját editora mindig nyer. A drawerek konkrét vezérlőket építenek szinkron `BindProperty`-vel; a `PropertyField` csak tartalék (K-21).

### 7.2 Nexyl Serialization (C3)
1. **Írás:** Unity-szerializálás → `OnBeforeSerialize` → generált író → szöveges payload (string mező) és objektumreferencia-lista (Unity-szerializált lista) → a Unity menti.
2. **Olvasás:** a Unity betölti → `OnAfterDeserialize` → generált olvasó → migrációk (formátum- és típusverzió) → objektumgráf.
3. **Ismeretlen típusazonosító vagy sérült rész:** az eredeti szöveg érintetlenül megmarad (`UnknownPayload`), diagnosztika keletkezik, és a következő mentés is megőrzi.
4. **Kényszer:** a szerializációs callbackekben nem hívunk Unity API-t, mert ezek nem feltétlenül a főszálon futnak.

### 7.3 Parancsréteg
```mermaid
flowchart LR
  A[Menü · gyorsbillentyű · gomb · teszt · CLI-adapter] --> B[Parancsregiszter]
  B --> C[Argumentumok ellenőrzése]
  C --> D[Terv / dry-run]
  D -->|destruktív és nincs megerősítés| R[Eredmény: csak terv]
  D -->|megerősítve vagy csak olvasó| E[Végrehajtás]
  E --> R2[Eredmény: állapot · adatok · diagnosztikák · runId · időtartam]
  R --> P[Megjelenítő: UI · Console · JSON]
  R2 --> P
```

### 7.4 Setup
Megvalósítva a P05-ben (`com.nexyl.setup`, `D-054`). A parancsok: `nexyl.setup.plan`, `nexyl.setup.apply`.
Profil betöltése → séma-ellenőrzés és migráció → a projekt aktuális állapotának felmérése → diff → terv (műveletlista) → megjelenítés → megerősítés → napló indítása és mentés a `Library/Nexyl/Setup/Backups/` mappába → atomikus írások → `AssetDatabase.Refresh` → napló lezárása → jelentés. Hiba esetén rollback a mentésből.

### 7.5 Reload Doctor
> **P03 kapu: no-go (`D-046`).** A fejezet csak referencia; a P03 mérései: `docs/phases/phase-03-spikes-gate.md` 5.3.

Hatókör kiválasztása → felhasználói assemblyk listája (`CompilationPipeline`) → statikus tagok felderítése (editor-reflection) → kockázati besorolás → találatok → javaslat előnézettel → jóváhagyott javítás → újrafordítás → újrascan. **Nyitott (P03 spike):** hogyan határozzuk meg a forráshelyet (fájl, sor)? Lehetőségek: saját analyzer üzenetei `CompilationPipeline`-ból, vagy szövegelemzés.

### 7.6 Graph Runtime (P08)
GTK-gráf (editor) → import és validáció → `RuntimeGraph` asset (ScriptableObject, `[SerializeReference]` csomópontok, lapított tömbök) → runtime executor (allokációmentes tick) → csak editorban futó debug-híd, amely kiemeli az aktív csomópontot.

## 8. Keresztmetszeti szempontok

### 8.1 Naplózás (FR-CORE-01, `D-015`)
- **Szintek:** Trace, Debug, Info, Warning, Error. **Kategóriák:** `Nexyl.<Csomag>[.<Alrendszer>]`.
- **Sinkek és alapértékek:**
  - Console: Warning és felette, csak a felhasználó által javítható problémákra (tiszta konzol, NFR-03).
  - Fájl (csak editor): Info és felette, a `Logs/Nexyl/nexyl-ÉÉÉÉHHNN.log` fájlba, forgatással (5 MB × 5 fájl).
  - Memória: az utolsó 2 000 bejegyzés körpufferben, a „Nexyl Diagnostics” ablak számára.
- **Runtime build:** a Trace és Debug hívásokat feltételes fordítás eltávolítja. Letiltott szinten nincs stringformázás és nincs allokáció.
- **Szálbiztonság:** a sinkek szálbiztosak; a fájlírás sorba állítva, ürítés frame-enként, reload előtt és kilépéskor.
- **Korreláció:** minden parancsfutás `runId`-t kap, amely a napló minden sorában megjelenik.
- **Adatvédelem:** a naplóban nincs személyes adat és nincs hálózati kimenet; az útvonalak projekt-relatívak.
- **Beállítás:** a kategóriánkénti szint felhasználói beállítás (`UserSettings/`).
- A mezők leírása: `DATA_DICTIONARY.md`.

### 8.2 Diagnosztika és hibakezelés
- A várható hibák `Diagnostic` objektumként jelennek meg egy eredményben. Kivétel csak programozási hibánál keletkezik.
- Kivételt csendben elnyelni tilos. A határokon (parancsvégrehajtó, editor-callbackek) elkapjuk, és Error naplót és diagnosztikát készítünk belőle.
- Kódok: `NXL` + 4 számjegy, csomagonkénti tartományokkal (`DATA_DICTIONARY.md`). Minden kódnak dokumentációs horgonya van a `Documentation~` mappában.

### 8.3 Cache (`D-016`)
| Szint | Tartalom | Kulcs | Érvénytelenítés | Hely |
|---|---|---|---|---|
| L1 memória | Típus-metaadat (tagok, attribútumok), drawer-feloldás, kifejezés-AST | típus és Nexyl-verzió | **Kódújratöltés előtt kötelezően üríteni kell.** A `Type`/`MemberInfo`-hivatkozás megakadályozza az assembly kiürítését (S-14) | memória |
| L2 lemez | Drága, determinisztikusan újraszámolható adat (Reload Doctor scan assembly-hashenként, konstansgenerálás bemeneti hashe) | séma-verzió + Unity-verzió + csomagverzió + bemeneti stabil hash | Kulcseltérésnél újraszámolás; sérült fájlnál törlés és újraépítés (Debug napló) | `Library/Nexyl/Cache/<csomag>/` |

Szabályok: a cache soha nem igazságforrás, bármikor törölhető, és nem kerülhet az `Assets/` vagy a `ProjectSettings/` mappába. A méret korlátos (csomagonként 50 MB, LRU) **[FELTÉTELEZÉS]**.

### 8.4 Hol él az adat (`D-017`)
| Adat | Hely | Verziókezelt | Megjegyzés |
|---|---|---|---|
| Projektszintű Nexyl-beállítások | `ProjectSettings/Nexyl/` | Igen | `ScriptableSingleton` és `FilePath` **[ELLENŐRIZENDŐ: P04]**; a UI a `SettingsProvider`-ben |
| Felhasználói beállítások | `UserSettings/Nexyl/` (P05: `Workflow.json`) | Nem | Az `EditorPrefs` gépszintű, ezért projekt-specifikus adatra nem használjuk |
| Munkamenet-állapot | `SessionState` | Nem | – |
| Cache | `Library/Nexyl/Cache/` | Nem | 8.3 |
| Naplók | `Logs/Nexyl/` | Nem | 8.1 |
| Setup-mentések | `Library/Nexyl/Setup/Backups/` | Nem | Rollbackhez |
| Projektprofil | A felhasználó választja (alap: `Assets/Settings/Nexyl/`) | Igen | `SetupProfile` ScriptableObject (`D-054`) |
| Generált kód | A felhasználó adja meg (alap: `Assets/Generated/Nexyl/`) | Igen | Atomikus írás, csak tényleges változáskor |

### 8.5 Offline működés (`D-018`)
- Minden funkció hálózat nélkül működik. A Nexyl egyetlen csomagja sem kezdeményez hálózati kapcsolatot.
- A dokumentáció a csomagban van (`Documentation~`); az online link csak kiegészítő.
- Nincs licencszerver, nincs frissítés-ellenőrzés és nincs telemetria. Ha később bármelyik bekerül, az csak opt-in lehet, külön assemblyben, alapból kikapcsolva (Package Guidelines, Asset Store 1.5.e).
- A Pipeline-adapter csak a Unity helyi (localhost) API-jához csatlakozik.

### 8.6 Biztonsági terv (`D-019`)
| # | Fenyegetés | Kontroll |
|---|---|---|
| T1 | Adatvesztés vagy -korrupció a saját formátum miatt | Round-trip invariáns, ismeretlen adat megőrzése, verziózott formátum migrációs tesztekkel, git-barát szöveg |
| T2 | Rosszindulatú vagy hibás szerializált adat (deszerializációs támadás, DoS) | Típusfeloldás csak a generált `[NexylTypeId]`-allowlistből; **soha nincs `Type.GetType` adatból kapott stringgel**; mélység-, méret- és elemszám-korlát; fail-closed diagnosztikával |
| T3 | Rosszindulatú vagy hibás projektprofil | Deklaratív séma, kódfuttatás nélkül. Útvonal csak a projektgyökéren belül lehet (abszolút útvonal és `..` tilos, a szimlinkeket feloldjuk). Sablon csak tokencserével. Dry-run és megerősítés kötelező, mentés és rollback van |
| T4 | Kifejezés-injekció (`"@..."`) | Saját, korlátozott nyelvtan; csak a célobjektum tagjai érhetők el; nincs dinamikus fordítás vagy eval; csak editorban fut |
| T5 | Távoli vezérlés a Pipeline HTTP API-n keresztül | Csak localhost **[SZOLGÁLTATÓFÜGGŐ]**. A destruktív Nexyl-parancs alapból dry-run, és `confirm` argumentum kell hozzá. A parancsok tagelve vannak (`readonly` vagy `destructive`) |
| T6 | AI-ügynök hibás vagy túl széles művelete | Mint T5. Minden írás `runId`-vel naplózva, és diff-előnézet készül |
| T7 | Ellátási lánc (fejlesztői függőségek, GitHub Actions) | Rögzített verziók, NuGet lock file, SHA-ra pinelt Actions, minimális jogosultságú tokenek |
| T8 | Titkok szivárgása (Unity-licenc, tokenek) | GitHub encrypted secrets; licencfájl soha nem kerül a repóba; secret scanning |
| T9 | Adatvédelem | Nincs telemetria, nincs hálózat, nincs személyes adat a naplóban |
| T10 | Útvonal-hibák (`Packages/` vs `Assets/`, kis- és nagybetű) | GUID- vagy `PackageInfo`-alapú feloldás; Linux a CI-ban |
| T11 | A fizetős termék jogosulatlan terjesztése | Nincs DRM (Asset Store 1.4.a); az EULA és az Asset Store csomag-aláírása véd **[SZOLGÁLTATÓFÜGGŐ]** |
| T12 | Belső Unity API-ra épülés (törés vagy elutasítás) | Csak publikus API (`D-010`) |

**PR-checklist (biztonság):** van új fájlírás? → útvonal-validáció és atomikus írás. Van új deszerializálás? → allowlist és korlátok. Van új parancs? → readonly vagy destructive tag, dry-run. Van új függőség? → `D-002`/`D-003` szerint.

### 8.7 Életciklus és statikus állapot (`D-011`)
- Módosítható statikus állapot csak a Core életciklus-szolgáltatásán át regisztrálva lehet, kötelező resettel.
- **6.6+ és 7** (`D-045`): reset a `RuntimeInitializeOnLoadMethod(SubsystemRegistration)` hookból, kódkiürítés a Lifecycle Management API-val (`[OnCodeUnloading]`, S-12). A 6.3–6.4-es `AssemblyReloadEvents`-ág a P05-ben megszűnt (P05-T03).
- Statikus állapotú típus: `[NoAutoStaticsCleanup]` típusszinten (`D-052`, `CODING_STANDARDS.md` 7.).
- Type-, MemberInfo- és UnityEngine.Object-hivatkozást tartó cache-t kódkiürítés előtt üríteni kell.
- A **Sandbox projektek mindig domain reload nélkül futnak** (Enter Play Mode Options), így a hibák azonnal kiderülnek.
- Kötelező tesztminta: két egymást követő play mode-belépés után nincs maradék állapot.

### 8.8 Verziókompatibilitás
- Unity-verzió szerinti kód: a Unity beépített `UNITY_6000_x_OR_NEWER` szimbólumai. Csomag jelenléte: Version Defines → `NEXYL_HAS_<X>` (S-07).
- A verziófüggő kód egy `Compat/` mappában vagy külön assemblyben van, nem szétszórt `#if` blokkokban.
- Minimumot emelni 0.x alatt minor, 1.0 felett major verzióban lehet, a CHANGELOG-ban jelezve.

### 8.9 Teljesítmény
- Költségvetések: NFR-04. Minden fő művelet `ProfilerMarker`-t kap `Nexyl.` előtaggal.
- Elvek: lusta építés, virtualizált listák (UI Toolkit `ListView`), metaadat-cache, frame-enkénti úton nincs LINQ és nincs allokáció.
- Teljesítménytesztek a Sandboxban (Unity Performance Testing csomag, csak fejlesztési függőség). Regresszió-küszöb: ±10%.

### 8.10 Publikus API és verziózás
- Alapból minden `internal`. A publikus API-hoz XML-dokumentáció, teszt és CHANGELOG-bejegyzés kell.
- **API-jóváhagyási teszt:** a publikus API listája egy jóváhagyott szövegfájlhoz van hasonlítva, így minden API-változás látható a diffben.
- SemVer csomagonként. 0.x alatt minor verzióban is lehet törő változás, migrációs megjegyzéssel. 1.0 felett eltávolítás előtt legalább egy minor verzióig `[Obsolete]` jelölés kell.
- `InternalsVisibleTo` csak tesztassemblyknek.

## 9. Tesztelési stratégia (`D-014`)

| Szint | Mit tesztel | Eszköz | Hol fut | Kapu |
|---|---|---|---|---|
| L0 Statikus | Fordítói figyelmeztetés = hiba a Nexyl-assemblykben; `.editorconfig`; később saját analyzerek (tiltott API-k, nem regisztrált statikus tag) | Roslyn, `csc.rsp` **[ELLENŐRIZENDŐ: P02]** `A-17` | lokál, CI | blokkoló |
| L1 Tiszta egységteszt | Unity-független logika (`Pure/`): hash, parserek, profil-validáció, terv-diff, kockázati szabályok | `dotnet test` | CI (Unity-licenc nélkül), lokál | blokkoló |
| L2 Generátorteszt | Generált kód (golden/snapshot), diagnosztikák | `dotnet test` és Roslyn | CI | blokkoló |
| L3 EditMode | `SerializedObject`-írás, Undo, prefab override, multi-edit, property tree, Setup ideiglenes mappában, Reload Doctor teszt-assemblyn | UTF | lokál (P02-től), CI (`D-026` után) | blokkoló kiadás előtt |
| L4 PlayMode | Runtime szerializáció, Graph executor, életciklus-reset domain reload nélkül | UTF | lokál, CI | blokkoló kiadás előtt |
| L5 Build / IL2CPP | Sandbox IL2CPP build és playerben futó tesztek (stripping, AOT) | UTF, batchmode | lokál, CI | blokkoló kiadás előtt |
| L6 Kompatibilitás | L3–L5 a CI-mátrix minden verzióján | UTF | CI | 6.6 és a legújabb (6.7 LTS): blokkoló; Unity 7: tájékoztató (`D-045`) |
| L7 Teljesítmény | NFR-04 költségvetések, regresszió | Performance Testing (csak fejlesztéshez) | lokál, kiadás előtt | figyelmeztető, P06-tól blokkoló |
| L8 Adatbiztonság | Round-trip, golden file-ok formátumverziónként, fuzz-bemenet, migrációs láncok, sérült bemenet | L1 + L3 | CI | P10-től blokkoló |
| L9 Kézi / dogfooding | UX-checklist, offline-ellenőrzés, saját játék | checklist | kiadás előtt | blokkoló |

**Definition of Done egy funkcióra:** kód, legalább L1- vagy L3-teszt, `Documentation~`-frissítés, CHANGELOG-bejegyzés, 0 figyelmeztetés, architekturális hatás esetén `DECISIONS.md`-bejegyzés, és a `PROJECT_STATE.md` frissítése. **Hibajavítás:** előbb egy bukó teszt, utána a javítás.

## 10. Kiadási stratégia

### 10.1 Verziózás és tagek
SemVer csomagonként. Tag-séma: `com.nexyl.core/v0.1.0`. A belső fogyasztás UPM git URL-lel történik, `path` paraméterrel és taggel **[ELLENŐRIZENDŐ: P02]** `A-14`.

### 10.2 Csatornák
| Csatorna | Kinek | Mit | Mikortól |
|---|---|---|---|
| Belső (git URL és tag) | Saját játék | Minden csomag | P02 |
| Előzetes (`-preview.N`) | Saját játék, korai tesztelők | Kiválasztott csomagok | P04 |
| Nyilvános ingyenes | P-C | – (a Reload Doctor no-go, `D-046`; ingyenes csatorna a P09 előtt nem indul, `D-049`) | – |
| Fizetős | P-D | graph és az első vertikális modul | P09: Asset Store. UPM, ha a fizetős UPM elérhető és a namespace rendezett; különben `.unitypackage` **[SZOLGÁLTATÓFÜGGŐ]** `A-08`, `A-09` |

### 10.3 Ágstratégia
Trunk-based (`main`), rövid életű feature-ágak, Conventional Commits. Kiadás tagből. Hotfix-ág tagből (`hotfix/<csomag>-<verzió>`), ha a `main` már előrébb jár.

### 10.4 Kiadási checklist
1. A CI zöld a mátrixon (L0–L6); az L7 nem romlott 10%-nál többet.
2. Importáláskor 0 hiba és 0 figyelmeztetés; a legújabb támogatott verzión 0 obsolete-figyelmeztetés (Asset Store 1.1.b, 2.5.i).
3. Domain reload nélküli működés ellenőrizve (2.5.h).
4. A `package.json` tartalmazza: `name`, `displayName`, `version`, `unity`, `unityRelease`, `author` (Asset Store esetén a publisher neve), `description`. Függőség csak Unity-csomag vagy azonos termékbeli csomag lehet (5.2.c, 5.2.e, 5.2.i).
5. CHANGELOG, `Documentation~`, `Third Party Notices.md`, LICENSE.
6. Menük a `Tools/Nexyl` vagy `Window/Nexyl` alatt; nincs belső API reflectionnel; a Nexyl nem módosítja a felhasználó csomagjait (2.5.1.a, 2.5.g, 2.5.1.e).
7. Az AI-közreműködés közzétéve az Asset Store „AI description” mezőjében (1.6).
8. Offline teszt; telepítési teszt `Packages/` és `Assets/` alól.
9. Minden útvonal 150 karakter alatt van (2.1.e).
10. Tag, kiadási jegyzet, `DECISIONS.md` és `PROJECT_STATE.md` frissítve.

### 10.5 Támogatási szabály
Támogatott Unity-verziók: az aktuális LTS(-ek) és a legújabb Update release. Egy LTS-t addig támogatunk, amíg a Unity is.

## 11. Repo- és projektstruktúra

```
nexyl/
├─ README.md
├─ docs/                          # tervezési és állapotdokumentumok (ez a mappa)
│  ├─ phases/  handoffs/
├─ Packages/
│  ├─ com.nexyl.core/
│  │  ├─ package.json  README.md  CHANGELOG.md  LICENSE.md  "Third Party Notices.md"
│  │  ├─ Runtime/  (Nexyl.Core.asmdef, Pure/, Compat/)
│  │  ├─ Editor/   (Nexyl.Core.Editor.asmdef, Pure/, Integrations/Pipeline/)
│  │  ├─ Tests/Editor/  Tests/Runtime/
│  │  ├─ Documentation~/  Samples~/
│  ├─ com.nexyl.serialization/
│  │  ├─ Runtime/ (Nexyl.Serialization.asmdef, Analyzers/: generátor-DLL + .meta, RoslynAnalyzer label; D-041)  Editor/  Tests/
│  ├─ com.nexyl.inspector/        # P06: Runtime/ (attribútumok, Analyzers/: Nexyl.Inspector.Generator.dll), Editor/ (Pure/), Tests/
│  ├─ com.nexyl.setup/  com.nexyl.workflow/   # P05
│  └─ com.nexyl.<további>/        # a saját fázisában jön létre
├─ src/                           # csak dotnet-projektek (Unity nem látja)
│  ├─ Nexyl.Serialization.Generator/   # netstandard2.0, Microsoft.CodeAnalysis.CSharp 4.3
│  ├─ Nexyl.Inspector.Generator/       # ugyanígy (P06, D-058)
│  ├─ Nexyl.Pure/                       # a Packages/**/Pure/** forrásait linkeli (netstandard2.1, C# 9)
│  └─ tests/ (Nexyl.Pure.Tests, Nexyl.Generator.Tests)
├─ Sandbox/
│  ├─ Unity63LTS/                 # Packages/manifest.json: "file:" hivatkozás a csomagokra [ELLENŐRIZENDŐ: P02] A-15
│  ├─ UnityLatest/                # most 6.6, később 6.7 LTS
│  └─ Unity7/                     # a Preview megjelenése után
├─ Spikes/                        # eldobható kísérletek, csomag soha nem hivatkozik rájuk
├─ tools/                         # szkriptek: generátor-build, Unity-tesztek, csomagolás, kiadás
├─ .github/workflows/             # ci-dotnet, ci-unity, release
├─ global.json  .editorconfig  .gitignore  .gitattributes
```

## 12. Build és toolchain
- **Előfeltételek:** Unity Hub és Unity 6000.6 (`D-045`; a pontos patch a Sandbox `ProjectVersion.txt` fájljában rögzítve), .NET 10 SDK (`global.json`-ban rögzítve), Git, PowerShell 7, IDE **[FELTÉTELEZÉS]** `A-02`, `A-05`.
- **Generátor:** a `tools/build-generators` release buildet készít, a DLL-t a `Packages/com.nexyl.serialization/Runtime/Analyzers/` mappába másolja (`D-041`: az asmdef mappáján belül, különben a Unity nem korlátozza a hatókört). A DLL és a `.meta` a repóba kerül, így a felhasználónak nem kell .NET SDK.
- **Tiszta forrás ellenőrzése:** a `src/Nexyl.Pure` projekt linkeli a `Pure/` mappák fájljait. Ha egy ilyen fájl Unity-típusra hivatkozik, a dotnet build elbukik, így a szabályt maga a build kényszeríti ki.
- **Unity-tesztek:** a `tools/run-unity-tests` batchmode-ban futtatja az EditMode és PlayMode teszteket, az eredményt az `artifacts/` mappába írja.
- **CI:** `ci-dotnet` (L0–L2, minden pushra), `ci-unity` (L3–L6, a `D-026` után), `release` (tagre: validáció és artefaktumok).

## 13. Nyitott architekturális kérdések
| ID | Kérdés | Mikor dől el |
|---|---|---|
| U-04 | A Nexyl Inspector globális rajzolási mechanizmusa publikus API-val | P06 eleje (spike) |
| U-05 | Setup-profil formátuma (ScriptableObject vagy JSON) | P05 eleje |
| U-06 | Reload Doctor forráshely-meghatározás | P03 spike |
| U-07 | Hierarchy-backend választás és Unity-verzióhatár | P03 spike, P11 |
| U-08 | A Pipeline assembly neve és a `[CliCommand]` API stabilitása | P03 spike |
| U-09 | GTK import hook API és a runtime-modell határa | P03 spike, P08 |

Részletek és kockázatok: `KNOWN_ISSUES.md`.
