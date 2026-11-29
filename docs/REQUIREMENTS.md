# Nexyl – Termékcél, felhasználói folyamatok és követelmények

Állapot: P01, 2026-11-28. Kapcsolódik: `ARCHITECTURE.md`, `ROADMAP.md`, `DECISIONS.md`.
Jelölések: lásd `PROJECT_STATE.md`.

## 1. Termékcél

### 1.1 A probléma, ahogy elhangzott
A Unity editorban sok az ismétlődő, kézi munka: inspector-testreszabás, projektstruktúra, típusbiztos hivatkozások, jelenetkezelés. Az Odin-szintű inspectorhoz ma fizetős harmadik fél kell. A Unity 7 megszünteti a hagyományos domain reloadot, ezért a statikus állapot kezelése sok projektben eltörik.

### 1.2 A valódi probléma (gyökérok)
A tulajdonos szűk keresztmetszete a **játékfejlesztési áteresztőképesség**. A framework ennek eszköze, nem célja. A legnagyobb stratégiai kockázat az, hogy a framework építése elveszi az időt a játéktól (`R-01`). Ezért három szabály köti a hatókört:

1. **Dogfooding-szabály** (`D-004`): egy funkció akkor kerül be, ha a saját munkában legalább háromszor hiányzott, vagy szerepel a validált terméklistán.
2. **Fájdalomnapló:** két hétig mérjük a saját játék editoros időrablóit. Ez rangsorolja a Workflow-eszközöket (P05).
3. **Fáziskapuk:** minden fázisnak mérhető befejezési feltétele van (`ROADMAP.md`).

### 1.3 Termékcélok
| # | Cél |
|---|---|
| G1 | A saját játékfejlesztés gyorsítása mérhetően (S1) |
| G2 | Odin-szintű inspector saját kódból, saját szerializációval (`D-001`) |
| G3 | Unity 7-biztos alap: a kód domain reload nélkül is helyes (`D-011`) |
| G4 | Bevétel és közönség: fizetős zászlóshajó (Graph Runtime és vertikális modul). Az ingyenes belépő termék (Reload Doctor) a P03 kapun no-go lett (`D-046`) |
| G5 | Ember és AI-ügynök számára egyformán használható parancsréteg (JSON kimenet) |

## 2. Célközönség (personák)

| ID | Persona | Mit akar | Prioritás |
|---|---|---|---|
| P-A | **Tulajdonos mint játékfejlesztő** | Kevesebb kézi munka, gyorsabb iteráció, megbízható inspector | Elsődleges |
| P-B | **Tulajdonos mint framework-karbantartó** | Tiszta struktúra, gyors teszt- és kiadási ciklus, átadható állapot AI-chatek között | Elsődleges |
| P-C | Külső Unity-fejlesztő (ingyenes csomag) | Unity 7-re átállás statikus-állapot problémák nélkül | Másodlagos (P04-től) |
| P-D | Fizető ügyfél (Graph Runtime) | Production-képes gráfvégrehajtás GTK-gráfokhoz | Másodlagos (P09-től) |
| P-E | AI-ügynök (Unity CLI-n keresztül) | Determinisztikus parancsok, JSON eredmény, biztonságos (dry-run) alapértelmezés | Keresztmetszeti |

## 3. Fő felhasználói folyamatok

| ID | Folyamat | Lépések (röviden) | Modulok | Első fázis |
|---|---|---|---|---|
| F1 | **Új projekt beállítása** | Csomag telepítése git URL-ről → Setup ablak → profil kiválasztása → próbafuttatás (dry-run) diffje → megerősítés → alkalmazás → napló és commit | Setup, Core | P05 |
| F2 | **Napi munka az inspectorral** | Attribútum a mezőre → az inspector feltételes UI-t, gombokat, csoportokat, validációt mutat → szerkesztés → Undo, prefab override és többobjektumos szerkesztés helyes | Inspector, Core | P06 |
| F3 | **Statikus állapot rendbetétele (Unity 7-re készülés)** | Reload Doctor scan → kockázat szerint rendezett lista → javaslat előnézettel → jóváhagyott javítás → újrascan → export vagy CI-futtatás | ~~Reload Doctor~~ (no-go, `D-046`), Core | – |
| F4 | **Típusbiztos hivatkozások** | Tag, layer vagy jelenet módosul → konstansgenerálás (kézi vagy automatikus) → a kód typo helyett fordítási hibát kap | Workflow | P05 |
| F5 | **Gyors játékindítás** | Play gomb → indulás a bootstrap jelenetből → jelenetváltó a gyors navigációhoz | Workflow | P05 |
| F6 | **Gráfalapú játéklogika** | GTK-ban gráf szerkesztése → importálás runtime modellé → futtatás → aktív csomópont kiemelése play mode-ban | Graph | P08 |
| F7 | **Saját adattípusok szerkesztése** | `NexylBehaviour`/`NexylScriptableObject` → interfész-, generikus- és polimorf mezők → inspector-szerkesztés → git-diffelhető szöveges adat | Serialization, Inspector | P10 |
| F8 | **Automatizálás és AI-ügynök** | `unity command nexyl.…` → a parancs alapból dry-run → JSON eredmény (állapot, adatok, diagnosztikák) → destruktív parancs csak explicit megerősítéssel | Core (parancsréteg), Pipeline-adapter | P04 |
| F9 | **Karbantartói kiadás** | Fejlesztés a Sandboxban → tesztek → verzióemelés → CHANGELOG → tag → csatornára publikálás | Repo, CI | P02 (alap), P04 (első kiadás) |

## 4. Kiadási szeletek

| Szelet | Tartalom | Közönség | Fázis |
|---|---|---|---|
| **Belső MVP** (0.1–0.3) | Core (a parancsréteggel), Setup, Workflow-alapok, Inspector C1 | P-A, P-B | P02, P05, P06 |
| **Nyilvános MVP** (első publikus kiadás) | Graph Runtime és az első vertikális modul (fizetős, `D-049`, `D-050`) | P-C | P09 |
| **1.0 kereskedelmi** | Graph Runtime, első vertikális modul, Inspector C2 | P-D | P07–P09 |
| **Később** | Nexyl Serialization (C3), Hierarchy, Inspector C4, Projekt-validátor | Mindenki | P10–P12 |
| **Opcionális** | Debug konzol, kijelölési előzmények és könyvjelzők, batch átnevezés, AI-módosítás-áttekintő, további vertikális modulok, automatizált játékmenet-teszt | Igény szerint | Nincs ütemezve |

## 5. Funkcionális követelmények

Prioritás: **MVP** = Belső vagy Nyilvános MVP része · **Később** = ütemezett, MVP után · **Opcionális** = csak validált igény esetén.

### 5.1 Core (`com.nexyl.core`)
| ID | Követelmény | Prioritás | Fázis | Elfogadás |
|---|---|---|---|---|
| FR-CORE-01 | Naplózás: szintek, kategóriák, Console-, fájl- és memória-sink | MVP | P02 | Info szint alatt csendes konzol; fájlnapló forog; teszttel lefedve |
| FR-CORE-02 | Diagnosztikai modell (`NXL` kódok, súlyosság, helyhivatkozás) | MVP | P02 | Minden modul ezt használja hibajelzésre |
| FR-CORE-03 | Életciklus-szolgáltatás: statikus állapot regisztrált resetje domain reload nélkül, 6.6+-on (`D-045`; a 6.3-as ág tárgytalan) | MVP | P02 | EditMode-teszt: két play mode belépés között nincs maradék állapot |
| FR-CORE-04 | Determinisztikus hash és azonosító-segédek | MVP | P02 | Folyamatok között azonos érték (nem `string.GetHashCode`) |
| FR-CORE-05 | Csomag-útvonal feloldása (a `Packages/` és az `Assets/` alól is) | MVP | P02 | Mindkét telepítési móddal teszt zöld |
| FR-CORE-06 | Parancsréteg: parancs, argumentumok, dry-run, eredmény, JSON-szerializált eredményboríték | MVP | P05 ✅ (`D-046`) | Ugyanaz a parancsobjektum fut menüből és tesztből |
| FR-CORE-07 | Opcionális Unity Pipeline-adapter (`[CliCommand]`), amely csak akkor fordul, ha a `com.unity.pipeline` telepítve van | MVP | P05 ✅ | Pipeline nélkül is 0 hiba; Pipeline-nal a parancs CLI-ből fut |
| FR-CORE-08 | `SceneReference` típus (jelenet-asset hivatkozás, build-biztos) | MVP | P05 | Átnevezett jelenetre is működik |
| FR-CORE-09 | Beállítás-szkópok: Project, User, Session | MVP | Halasztva (`D-053` 7.) | Lásd `ARCHITECTURE.md` 8.4 |

### 5.2 Reload Doctor (`com.nexyl.reload-doctor`, ingyenes termék)
> **P03 kapu: no-go (`D-046`).** Az FR-RD-követelmények nem kerülnek fázisba; csak referenciaként maradnak meg.

| ID | Követelmény | Prioritás | Fázis | Elfogadás |
|---|---|---|---|---|
| FR-RD-01 | Statikus tagok (mező, auto-property, esemény) felderítése a felhasználói assemblykben, kizárási szűrőkkel (Unity-, Nexyl- és csomag-assemblyk) | MVP | P04 | Referenciaprojekten a kézi listával egyezik |
| FR-RD-02 | Kockázati besorolás: Magas (Unity-objektum, delegate/esemény, gyűjtemény), Közepes (módosítható referencia), Alacsony (inicializált primitív), Figyelmen kívül (const, immutable readonly) | MVP | P04 | A szabályok dokumentáltak és teszteltek |
| FR-RD-03 | Verziófüggő javaslat: 6.5+ esetén `[AutoStaticsCleanup]` és `partial`; 6.3–6.4 esetén generált reset-metódus. Előnézet kötelező, alkalmazás csak megerősítéssel | MVP | P04 | Az alkalmazott javítás után a projekt fordul (a CS0260 csapda kezelve, `KNOWN_ISSUES` K-01) |
| FR-RD-04 | Jelentésablak, export (JSON és Markdown), CLI-parancs | MVP | P04 | Az export determinisztikus |
| FR-RD-05 | Play mode belépés/kilépés pillanatkép-diff (szivárgásérzékelés) | Később | P04 stretch | A spike (P03) igazolja a megvalósíthatóságot |
| FR-RD-06 | CI-mód: batch scan, küszöb felett nem nulla kilépési kód | Később | P04+ | Batchmode-ban fut |

### 5.3 Setup (`com.nexyl.setup`)
| ID | Követelmény | Prioritás | Fázis | Elfogadás |
|---|---|---|---|---|
| FR-SET-01 | Verziózott projektprofil: mappák, asmdef-ek root namespace-szel, projektbeállítások, `.gitignore`/`.gitattributes`/`.editorconfig`, script templatek | MVP | P05 | Profil sémája a `DATA_DICTIONARY.md`-ben |
| FR-SET-02 | Kötelező dry-run terv és diff; megerősítés nélkül nincs írás | MVP | P05 | Teszt: dry-run után a fájlrendszer változatlan |
| FR-SET-03 | Idempotens, atomikus alkalmazás, naplóval | MVP | P05 | A második futtatás 0 műveletet tervez |
| FR-SET-04 | Csomagok hozzáadása profilból | Opcionális | P05 | **Csak belső terjesztésben**; az Asset Store-buildből kimarad (`D-029`) |
| FR-SET-05 | Futtatás parancsként (CLI) is | MVP | P05 | JSON-terv kimenet |

### 5.4 Workflow (`com.nexyl.workflow`)
| ID | Követelmény | Prioritás | Fázis |
|---|---|---|---|
| FR-WF-01 | Típusbiztos konstansgenerálás (tag, layer, jelenet, sorting layer; Animator-paraméter később) | MVP | P05 |
| FR-WF-02 | Indítás a bootstrap jelenetből (`EditorSceneManager.playModeStartScene`) | MVP | P05 |
| FR-WF-03 | Jelenetváltó | MVP | P05 |
| FR-WF-04 | Kijelölési előzmények és könyvjelzők | Opcionális | – |
| FR-WF-05 | Batch átnevezés | Opcionális | – |
| FR-WF-06 | Játékon belüli debug konzol (`[DebugCommand]`) | Opcionális | – |

A sorrendet a fájdalomnapló véglegesíti (P03 kapu).

### 5.5 Inspector (`com.nexyl.inspector`) – C modell (`D-001`)
| ID | Követelmény | Prioritás | Szakasz / fázis |
|---|---|---|---|
| FR-INS-01 | Property tree: mezők, több objektum egyidejű szerkesztése | MVP | C1 / P06 |
| FR-INS-02 | `IValueSource` absztrakció és `UnitySerializedSource` | MVP | C1 / P06 |
| FR-INS-03 | Prioritásos drawer-lánc és attribútum-processzorok | MVP | C1 / P06 |
| FR-INS-04 | 1. hullám: ShowIf/HideIf, EnableIf/DisableIf, ReadOnly, Button, FoldoutGroup, BoxGroup, HorizontalGroup, Required, InfoBox, OnValueChanged | MVP | C1 / P06 |
| FR-INS-05 | Írási szabály: Undo, prefab override és többobjektumos szerkesztés helyes (`ARCHITECTURE.md` 7.1) | MVP | C1 / P06 |
| FR-INS-06 | `MemberSource`: property-k és nem szerializált tagok (`[ShowInInspector]`, Undóval, `D-063`, `D-064`), paraméteres metódusok, statikus tagok csak olvashatóan (a statikus ablak az FR-INS-11-gyel) | ✅ P07 | C2 / P07 |
| FR-INS-07 | Kifejezések (`"@..."`): saját, korlátozott nyelvtan (`D-062`) | ✅ P07 | C2 / P07 |
| FR-INS-08 | 2. hullám: TabGroup, ValueDropdown, polimorf típusválasztó (`TypePicker`), InlineEditor, AssetsOnly/SceneObjectsOnly, MinMaxSlider, PreviewField, ValidateInput | ✅ P07 | P07 |
| FR-INS-09 | `NexylSerializedSource` (saját szerializált adat szerkesztése) | Később | C3 / P10 |
| FR-INS-10 | Elemenkénti prefab override | Később | C4 / P12 |
| FR-INS-11 | Menüfás adatszerkesztő ablakok | Később | C4 / P12 |
| FR-INS-12 | Publikus drawer API | Később | C4 / P12 |
| FR-INS-13 | 3. hullám: keresés és lapozás listákban; Nexyl-attribútumok lista- és tömbelemeken (`D-065`). A ShowInInspector a P07-ben elkészült (`D-063`) | Később | P12 |

A Unity saját `[Header]`, `[Tooltip]` és `[Range]` attribútumait nem duplikáljuk.

### 5.6 Nexyl Serialization (`com.nexyl.serialization`)
| ID | Követelmény | Prioritás | Fázis |
|---|---|---|---|
| FR-SER-01 | Opt-in alaposztályok: `NexylBehaviour`, `NexylScriptableObject` | Később | P10 |
| FR-SER-02 | Source generator olvasó- és írókód generálására; IL2CPP-biztos (toolchain-próba: P02) | Később | P10 |
| FR-SER-03 | Szöveges, verziózott formátum; stabil típusazonosítók; külön Unity-objektumreferencia-lista | Később | P10 |
| FR-SER-04 | Migrációs hookok formátum- és típusverzióra | Később | P10 |
| FR-SER-05 | Ismeretlen típus vagy adat megőrzése: nincs csendes adatvesztés | Később | P10 |
| FR-SER-06 | Támogatott: interfész, absztrakt típus, generikus típus, polimorf null, property, dictionary (6.3-on is) | Később | P10 |

### 5.7 Hierarchy (`com.nexyl.hierarchy`)
| ID | Követelmény | Prioritás | Fázis |
|---|---|---|---|
| FR-HIE-01 | Adatvezérelt szabályok (tag, layer, komponens, névminta) → ikon, szín, fejléc/elválasztó, komponens-ikonok, aktív kapcsoló, hiányzó script figyelmeztetés | Később | P11 |
| FR-HIE-02 | Két backend: a régi callback és az új Hierarchy API (ha stabil) | Később | P11 |
| FR-HIE-03 | Az elválasztó objektumok `EditorOnly` taget kapnak | Később | P11 |

### 5.8 Graph Runtime (`com.nexyl.graph`, fizetős zászlóshajó)
| ID | Követelmény | Prioritás | Fázis |
|---|---|---|---|
| FR-GR-01 | GTK-gráf importálása runtime modellé | Később | P08 |
| FR-GR-02 | Runtime executor: allokációmentes tick, determinisztikus sorrend | Később | P08 |
| FR-GR-03 | Debug: aktív csomópont kiemelése play mode-ban | Később | P08 |
| FR-GR-04 | Első vertikális modul (dialógus, küldetés vagy állapotgép; döntés a P03 kapun) | Később | P09 |
| FR-GR-05 | Az 1. verzió adatai Unity-szerializációban (`[SerializeReference]`) vannak (`D-020`) | Később | P08 |

### 5.9 Keresztmetszeti és egyéb
| ID | Követelmény | Prioritás | Fázis |
|---|---|---|---|
| FR-AGT-01 | Minden parancsnak JSON kimenete van; a destruktív parancsok alapból dry-run módban futnak | MVP | P04-től |
| FR-VAL-01 | Projekt-validátor: szabályok, diagnosztikák, CLI | Később | P12 |
| FR-AGT-02 | AI-módosítások áttekintése (szemantikus diff jelenetekre és prefabokra) | Opcionális | – |

## 6. Nem funkcionális követelmények

| ID | Terület | Követelmény | Ellenőrzés |
|---|---|---|---|
| NFR-01 | Kompatibilitás | Minimum Unity 6000.6 (`D-045`). Blokkoló CI-mátrix: 6.6 és a legújabb támogatott verzió (a 6.7 LTS, ha megjelenik). Tájékoztató elem: Unity 7 (Preview). Editor: Windows, macOS, Linux | CI-mátrix |
| NFR-02 | Code reload | Minden Nexyl-kód helyes domain reload nélkül (Fast Enter Play Mode). Asset Store-követelmény is 6.6-tól | A Sandbox mindig domain reload nélkül fut; dedikált tesztek |
| NFR-03 | Tiszta konzol | Telepítés után 0 hiba és 0 figyelmeztetés Nexyl-tartalomból; a legújabb támogatott verzión nincs obsolete-figyelmeztetés | CI: a figyelmeztetés hibának számít a Nexyl-assemblykben |
| NFR-04 | Teljesítmény **[FELTÉTELEZÉS]** `A-11` | Kezdeti célok: inspector első kirajzolás 200 mezőnél ≤ 50 ms, újrarajzolás ≤ 5 ms, tétlen állapotban nincs folyamatos GC-allokáció; hierarchy-dekoráció ≤ 0,05 ms látható soronként; Reload Doctor scan 5 000 típuson ≤ 5 s; szerializáló round-trip 10 000 elemen ≤ 100 ms; Nexyl-inicializáció reloadonként ≤ 100 ms; Graph-tick 1 000 aktív csomópontra ≤ 0,5 ms és 0 alloc | Teljesítménytesztek; a P02-ben referenciagépen kalibrálandó |
| NFR-05 | Adatbiztonság | Unity-szerializált adatot csak `SerializedProperty`-n át írunk; a saját formátumra round-trip invariáns érvényes; ismeretlen adatot megőrzünk; minden formátumváltozásnak migrációs tesztje van; a fájlírás atomikus | Round-trip, golden file és fuzz tesztek |
| NFR-06 | Biztonság | Nincs hálózati hívás és nincs telemetria. Adatból típus csak allowlisten keresztül oldható fel. Fájlútvonal csak a projektgyökéren belül lehet. Lásd `ARCHITECTURE.md` 8.6 | Biztonsági tesztek, review-checklist |
| NFR-07 | Offline | 100%-ban offline működik; a dokumentáció a csomagban van | Hálózat nélküli kézi teszt kiadás előtt |
| NFR-08 | Karbantarthatóság | Alapból minden `internal`. A publikus API XML-dokumentált. Lefedettségi célok: Core és Serialization logika ≥ 90%, Inspector logika ≥ 70%. Minden architekturális döntés a `DECISIONS.md`-be kerül | Lefedettségi riport |
| NFR-09 | Unity API-fegyelem | Csak publikus Unity API-t használunk; belső editor API-t reflectionnel nem érünk el (Asset Store 2.5.g) | Review-checklist; később saját analyzer |
| NFR-10 | IL2CPP/AOT | A runtime kód forró útján nincs reflection; stripping-biztos | IL2CPP build-teszt a CI-ban |
| NFR-11 | Hordozhatóság | A csomagok a `Packages/` és az `Assets/` alól is működnek. Nincs beégetett útvonal. A fájlnevek kis- és nagybetűre érzékenyen konzisztensek (Linux) | Kétféle telepítéssel futó teszt |
| NFR-12 | UX | UI Toolkit, Unity-stílus, világos és sötét téma. Menük a `Tools/Nexyl` vagy `Window/Nexyl` alatt (Asset Store 2.5.1.a). A gyorsbillentyűk a Shortcut Managerben vannak, ütközés nélkül | Kézi UX-checklist |
| NFR-13 | Dokumentáció | Minden csomagban offline dokumentáció (`Documentation~`) és CHANGELOG (Keep a Changelog) | Kiadási checklist |
| NFR-14 | Megfelelés | Asset Store Submission Guidelines és Unity Package Guidelines; az AI-közreműködést közzé kell tenni (1.6) | Kiadási checklist (`ARCHITECTURE.md` 10.4) |
| NFR-15 | Nyelv **[FELTÉTELEZÉS]** `A-13` | Az editor UI, a kód, az API és a publikus dokumentáció angol; a belső tervek magyarok | – |

## 7. Hatókörön kívül (nem építjük)

- Saját Hierarchy-ablak (csak dekorátorok, `D-034`)
- Saját CLI vagy MCP-szerver (a Unity CLI/Pipeline-t használjuk opcionálisan, `D-009`)
- Referenciakereső és ScriptableObject-táblázatszerkesztő (telített piac, és a Unity Search részben megoldja)
- Input Action wrapper; mesh painting; általános vizuális scripting
- Licencszerver, DRM, telemetria, automatikus frissítés-ellenőrzés az MVP-ben
- Multiplayer-specifikus eszközök

## 8. Kapcsolódó feltételezések
`A-01` (1 fő, kb. 1 FTE), `A-11` (teljesítménycélok), `A-12` (a saját játék Unity-verziója), `A-13` (nyelv). Részletek: `DECISIONS.md` 3. fejezet.
