# Nexyl – Kockázatok, ismeretlenek, blokkolók

Állapot: P05 zárás, 2026-11-28. Minden fázis indításakor és zárásakor felül kell vizsgálni. Jelölések: lásd `PROJECT_STATE.md`.
Skála: valószínűség és hatás **A** (alacsony), **K** (közepes), **M** (magas), **Kr** (kritikus).

## 1. Blokkolók

| ID | Leírás | Mit blokkol | Állapot |
|---|---|---|---|
| – | **A P06-nak nincs blokkolója.** Minden nyitott kérdéshez dokumentált alapértelmezés tartozik (`DECISIONS.md` 3. fejezet). | – | – |
| B-01 | A csomagnév és a namespace véglegesítése (`D-008`) | Az első nyilvános kiadást | **Lezárva 2026-11-28:** `D-048` (belső `com.nexyl.*`, az Asset Store-on publisher-namespace a P09 előtt) |
| B-02 | A terjesztési csatorna (`D-025`) | Az első nyilvános kiadást | **Lezárva 2026-11-28:** `D-049` |
| B-03 | A csomagok licence (`D-027`) | Az első nyilvános kiadást (P09) | Nyitott, határidő: az első nyilvános kiadás előtt (`D-046`, `D-049`) |
| B-04 | GTK go/no-go és licenc (`A-07`, `A-18`) | P08 | **Lezárva 2026-11-28:** go, a Graph minimuma 6000.6 (`D-047`) |

## 2. Kockázatnyilvántartás

| ID | Kockázat | Val. | Hatás | Kezelés | Jel, ami bekövetkezésre utal |
|---|---|---|---|---|---|
| R-01 | **A hatókör elszabadul:** a framework elveszi az időt a játéktól | M | M | `D-004` dogfooding-szabály, fájdalomnapló, fáziskapuk, YAGNI-csomaglétrehozás | Egy fázis a becslés 150%-a fölé csúszik |
| R-02 | A Graph Toolkit API-ja változik vagy megszűnik (kísérleti). **P03:** a 6.4-től editor-modul, és az API a 6.6 → 7 között csak bővült (`A-07`) | K | M | GTK csak külön Editor assemblyben; a runtime-modell független a GTK-tól; spike; a minimum verziót a P03 rögzíti | Törő változás egy Unity-frissítésben (pl. K-02) |
| R-03 | A Unity 7 / CoreCLR megtöri a feltételezéseket (TFM, Roslyn-verzió, reload) | K | M | `D-012` szabályok; Unity 7 CI-elem a Preview-tól; csak forráskódos terjesztés, kivéve a generátort | Fordítási hiba a 7.0 Preview-n |
| R-04 | Az Asset Store UPM-szabályai (namespace, 5.2.c függőség) ütköznek a monorepo-topológiával | K | M | `D-008` és `D-025` a P03-ban; a termékek magukba foglalhatják a core-t | A P03 kutatás ütközést talál |
| R-05 | A fizetős UPM nem érhető el, vagy korlátozott | K | K | Tartalék: `.unitypackage`; `D-028` (működés `Assets/` alól) | A Publisher Portal nem kínál árazást UPM-re |
| R-06 | A „csak publikus API” szabály korlátozza az Odin-szintű inspectort | K | M | Spike a P06 elején (`U-04`); opt-in tartalék (alaposztály vagy attribútum) | A spike nem talál publikus mechanizmust |
| R-07 | **Adatvesztés vagy -korrupció** a saját szerializálóval | A–K | Kr | `D-020`, `D-021`, L8 tesztszint, `UnknownPayload`, migrációs tesztek, git-barát formátum | Bármely round-trip-eltérés |
| R-08 | Az új Hierarchy API preview; a régi callback megszűnhet. **P03:** az `int`-es callback a 6.6-on már hibaszintű obsolete (K-12); az EntityId-s callback és a `HierarchyWindow` API a 6.6-on és a 7-en azonos | K | K | Két backend, a P03 spike, opcionális modul | Elavulási figyelmeztetés a callbacken |
| R-09 | A Pipeline API változik (a névkonvenció egyszer már változott). **P03:** 1.0.1, már nem experimental (S-36) | K | A | Opcionális levél-adapter (`D-009`) | Fordítási hiba az adapterben |
| R-10 | Unity-licencelés a CI-ban (Personal) | K | K | `D-026` A opció: a Unity-tesztek lokálisan, kiadási kapuként | A tag-szkript lokális tesztfuttatás nélkül futna |
| R-11 | A Reload Doctor időablaka bezárul, vagy a Unity saját eszközei elég jók lesznek. **Bekövetkezett (P03):** a Unity 6.5+ UAL-analyzerei, kódjavításai és `[AutoStaticsCleanup]`-ja lefedik a fő funkciót → `D-046` (no-go) | M | M | Kis MVP; kiadás a Unity 7 teljes kiadása előtt; a P03 go/no-go | A Unity automatikus statikus resetet jelent be |
| R-12 | Erős versenytárs (az Odin már támogatja a Unity 7-et) | M | K | A saját játék az elsődleges cél; az inspector nem önálló fizetős termék; differenciálás az integrációval | – |
| R-13 | Maga a Nexyl nem FEPM-biztos (Asset Store 2.5.h) | K | M | `D-011`; a Sandbox mindig domain reload nélkül fut; kötelező tesztminta | Maradék állapot két play mode között |
| R-14 | **Inkonzisztencia az AI-chatek között** (eltérő stílus, elfelejtett döntések) | M | K | Handoff minden fázis végén, `DECISIONS.md`, `CODING_STANDARDS.md` (P02), tesztek, API-jóváhagyási teszt | Ugyanaz a probléma két különböző mintával megoldva |
| R-15 | A source generator nehezen debugolható; IDE-támogatás | K | K | L2 snapshot-tesztek dotnetben; kis, inkrementális generátor | A generátor hibája csak Unityben jön elő |
| R-16 | A statikus konstruktorok időzítése eltér CoreCLR alatt | A | K | Nincs mellékhatásos statikus konstruktor (`D-012`) | – |
| R-17 | Teljesítményromlás nagy projekteken (reflection-heavy inspector) | K | M | L1 cache, virtualizáció, L7 tesztek, `ProfilerMarker` | Az NFR-04 költségvetés sérül |
| R-18 | Undo-, prefab- vagy multi-edit-hibák az inspectorban | M | M | Írási szabály (`ARCHITECTURE.md` 7.1), L3 tesztek minden attribútumra | Elveszett prefab override |
| R-19 | Védjegy- vagy névütközés („Nexyl”, „Unity” a nevekben). **P03:** a „Nexyl” domainjei foglaltak, a név más termékeken is fut (S-39) → `D-048`: nem nyilvános márka | K | K | `A-20` ellenőrzés a P03-ban; nincs „Unity” a nevekben (Package Guidelines, 2.5.a) | Létező „Nexyl” termék vagy védjegy |
| R-20 | Az Asset Store-review elutasít (pl. konzolfigyelmeztetés, AI-közzététel hiánya) | K | K | Kiadási checklist (`ARCHITECTURE.md` 10.4); `D-030` | – |
| R-21 | Egy fő kiesése vagy kapacitáscsökkenése | K | M | Minden állapot dokumentálva; kis fázisok; folytatható handoffok | – |
| R-22 | **Az AI felhőkörnyezetében nincs Unity Editor és Unity-licenc**, ezért a Unity-függő ellenőrzéseket nem tudja maga lefuttatni | M | K | Gépileg olvasható kimenetet adó szkriptek (`tools/`); a tulajdonos futtatja, és visszaküldi az eredményt; a Unity-független logika `dotnet test`-tel fut (`D-014`); ha a chat a tulajdonos gépéhez kapcsolódik, az AI is futtathatja (handoff 3.1). **Helyi módban** (Claude Code a tulajdonos gépén, pl. VS Code) a kockázat nem áll fenn | Unity-tesztet igénylő feltétel bizonyíték nélkül „kész” státuszt kapna |
| R-23 | A Unity Hub MSIX-változata a licencet a csomag virtualizált mappájában tárolja (`%LOCALAPPDATA%\Packages\UnityTechnologies.UnityHub_…\LocalCache\Local\Unity\licenses`). Előfordulhat, hogy a Hubon kívülről indított batchmode Unity nem találja | K | M | A P02-T05 első lépése licencpróba; batchmode alatt a Hub fusson (licenckliens); hiba esetén az Editor egyszeri megnyitása a Hubból. **P02: kezelve.** A batchmode a futó Hub licenckliensén át kapja a licencet; a Hubnak futnia kell | A batchmode-napló licenchibát jelez |
| R-27 | A repó nyilvános (`D-043`), így a tervezési dokumentumok (stratégia, roadmap, piaci döntések) és a kód bárki számára olvashatók; a „minden jog fenntartva” licenc csak jogi védelem | K | K | A titkos vagy üzletileg érzékeny anyag (pl. piackutatás) a Claude-projektben marad, nem a repóban; a `D-027` licencdöntés a P04 előtt; szükség esetén vissza lehet állítani privátra a számlázás rendezése után | Érzékeny tartalom kerülne a `docs/` mappába |
| R-24 | **Lezárva 2026-11-28 (`D-045`: a minimum 6000.6).** A 6.3 LTS-t a P02-ben nem ellenőrizzük (`D-036`), így a 6.3-specifikus fordítási és viselkedési hibák (a 6.3-ban nem támogatott C# 9 elemek, a 6.3–6.4-es életciklus-ág) csak a P03-ban derülnek ki | K | K | Szöveges tiltólista-teszt a dotnet-tesztekben; a `Sandbox/Unity63LTS` és a 6.3-as futtatás a P03 első lépése | Fordítási hiba a 6.3-on a P03-ban |
| R-25 | A Unity IL2CPP-toolchainje nem ismeri fel a Visual Studio 2026-ot (csak ez van a gépen) | K | K | A P02-T07 kipróbálja; ha elbukik, a VS 2022 Build Tools telepítése (a tulajdonos engedélyével). **Lezárva (P03):** a 6000.6.11f1 és a 7000.0.0a22 IL2CPP buildje is lefutott a VS 2026-tal; a 6.3 a `D-045` óta nem célverzió | Az IL2CPP build „no C++ toolchain” hibával áll le |
| R-28 | A Unity saját runtime-backendet ad a Graph Toolkithez (a 7-ben már State Machine API van), és ez szűkíti a Graph Runtime piacát | K | M | GTK-független runtime-modell (`D-047`); a vertikális modul (`D-050`) a Unity által nem lefedett területen; a P08 elején a GTK-kiadási jegyzetek újraellenőrzése | Runtime-osztályok megjelenése a `Unity.GraphToolkit` névtérben |
| R-29 | A vertikális modul (`D-050`) piaci validációja vékony (kis fórum- és értékelésminta, a 20 felhasználási eset hipotézis) | K | K | 5–10 fórumszál és 3 interjú a P08 előtt; a döntés feltételes | Az interjúk nem igazolják a dialógusgráf igényét |
| R-26 | A Unity 6.5+ Lifecycle Management API pontos alakja nem ismert, és változhat **[SZOLGÁLTATÓFÜGGŐ]** | K | K | Implementálás előtt a hivatalos dokumentáció; a `Compat/` mappában elszigetelve; a régi hookok a 6.5+-on is léteznek (tartalék). **P02: kezelve.** Az `[OnCodeUnloading]` a 6.6-on működik (L3-teszt); `partial` típus kell (K-06) | Elavulási figyelmeztetés vagy fordítási hiba a 6.6-on |
| R-30 | A Unity 7 alpha újabb elavulásokat vezet be, amelyek a `-warnaserror+` (`D-042`) miatt azonnal fordítási hibák (P05: `IProcessSceneWithReport`, K-15) | M | K | `Sandbox/Unity7` tájékoztató futtatása minden core-változásnál; verziófüggő kód a `Compat/`-ban; új Unity-API használata előtt a 7-es dokumentációs XML ellenőrzése | CS0618 a `Sandbox/Unity7` fordításában |

## 3. Ismeretlenek

| ID | Kérdés | Alapértelmezés addig | Kitől vagy honnan | Mikorra |
|---|---|---|---|---|
| U-01 | A saját játék: műfaj, Unity-verzió, csapatméret, a három legnagyobb időrabló az editorban | A ROADMAP sorrendje (FR-WF-01 → 03, `D-053` 2.); naplósablon: `docs/phases/phase-05-setup-workflow.md` | Tulajdonos | **Nyitott:** a P05-T09 két hete alatt (a P06 handoffjában zárul) |
| U-02 | A fejlesztői gép OS-e és a heti időkeret | Platformfüggetlen szkriptek; 1 FTE (`A-01`, `A-02`) | Tulajdonos | **Lezárva 2026-11-28:** Windows 11; 1 FTE (alapértelmezés) |
| U-03 | Unity-licenc típusa | Personal (`A-04`), `D-026` A | Tulajdonos | **Lezárva 2026-11-28:** Personal (felmérés) |
| U-04 | A globális Nexyl-inspector mechanizmusa publikus API-val | Opt-in tartalék | P06 spike | P06 |
| U-05 | A Setup-profil formátuma (ScriptableObject vagy JSON) | – | P05 | **Lezárva 2026-11-28 (P05-T07):** ScriptableObject (`SetupProfile`), mellette a kódban definiált `builtin:default` (`D-054`) |
| U-06 | A Reload Doctor forráshely-meghatározása | – | P03 spike | **Lezárva 2026-11-28:** szöveges index a `CompilationPipeline` forrásfájljain (29/29 pontos), vagy a Unity UAL-üzenetei. A termék no-go (`D-046`) |
| U-07 | Hierarchy-backend és verzióhatár | Régi callback | P03 spike | **Lezárva 2026-11-28:** elsődleges a `Unity.Hierarchy.Editor.HierarchyWindow` API (6.6+, a 7-en azonos), a tartalék a `hierarchyWindowItemByEntityIdOnGUI`; az `int`-es callback nem használható (K-12) |
| U-08 | A Pipeline assembly neve, a `[CliCommand]` regisztráció stabilitása | Az adapter kimarad | P03 spike | **Lezárva 2026-11-28:** `Unity.Pipeline.Attributes` (`Unity.Pipeline.Commands` névtér), 1.0.1; a regisztráció automatikus (`CommandRegistry`) |
| U-09 | GTK import hook API, a runtime-modell határa | – | P03 spike | **Lezárva 2026-11-28:** `ScriptedImporter` + `GraphDatabase.LoadGraphForImporter`; a runtime-modell saját `[SerializeReference]` lista (`D-047`) |
| U-10 | Source generator-követelmény Unity 7 alatt | Roslyn 4.3, netstandard2.0 (`A-10`) | Unity 7 Preview | **Részben lezárva 2026-11-28:** a 7000.0.0a22-n a P02-es generátor működik; a Preview-n megismétlendő |
| U-11 | Fizetős UPM és namespace az Asset Store-on | `.unitypackage` tartalék (`A-08`, `A-09`) | Asset Store Publisher Portal | **Részben lezárva:** a namespace-szabály igazolva (S-38); a fizetős UPM ellentmondásos → a publisher-regisztrációkor (P08) |
| U-12 | „Nexyl” domain és védjegy | `com.nexyl.*` munkanév (`A-20`) | Tulajdonos és kutatás | **Lezárva 2026-11-28:** a domainek foglaltak → `D-048`; a kézi védjegy-ellenőrzés csak akkor kell, ha a név mégis nyilvános lesz |
| U-13 | A GTK és más Unity-csomagok licence | – (`A-18`) | Csomag-licencfájlok | **Lezárva 2026-11-28:** a GTK modul (6.4+), illetve Unity Package Distribution License; Pipeline: Unity ToS |
| U-14 | A Unity 7 Preview és teljes kiadás, illetve a 6.7 LTS pontos dátuma | 2026 december / 2027 Q1 (`A-06`) | Unity-közlemények | Folyamatos |

## 4. Ismert külső hibák és csapdák

| ID | Leírás | Hatás a Nexylre | Forrás |
|---|---|---|---|
| K-01 | A UAL0010/UAL0013 figyelmeztetés által javasolt attribútumot `partial` nélkül alkalmazva CS0260 fordítási hiba keletkezik | A Reload Doctor javításának mindig `partial`-lá kell tennie a típust és minden befoglaló típusát (FR-RD-03) | S-26, S-12 |
| K-02 | A GTK 0.4.0-exp.2 egy 6.3-as patch-verzión hibás volt (fórumjelzés) | A GTK-verziót patch-szinten kell rögzíteni és a mátrixban tesztelni | S-28 (közösségi) |
| K-03 | A GTK vizualizációs API-ja a Unity munkatársai szerint instabil (6.7 béta) | A P08 debug-kiemelését erre nem szabad építeni, amíg nem stabil | S-20 |
| K-04 | Az `AppDomain.GetAssemblies` CoreCLR alatt kiürítés alatt álló assemblyket is visszaadhat; az `Assembly.Location` üres | `D-012` | S-14 |
| K-05 | A szerializációs callbackek nem feltétlenül a főszálon futnak | A Nexyl Serialization callbackjeiben nincs Unity API-hívás (`ARCHITECTURE.md` 7.2) | Unity-szerializációs dokumentáció **[ELLENŐRIZENDŐ: P10]** |
| K-07 | Privát GitHub-repóból a Unity Package Manager a rendszer `git` parancsát hívja, és nem tud interaktívan bejelentkezni. Tárolt hitelesítés nélkül a feloldás elbukik, interaktív GCM esetén batchmode-ban pedig megakadhat (2026-11-28) | A saját játék projektjében a GCM-ben tárolt GitHub-hitelesítés kell, vagy a `gh auth setup-git`. Batchmode-ban: `GCM_INTERACTIVE=never`, és a `GIT_CONFIG_COUNT`/`KEY`/`VALUE` környezeti változókkal a `credential.https://github.com.helper=!gh auth git-credential` beállítás (a globális konfiguráció nem változik). Üres értékű környezeti változót a PowerShell töröl, azzal ne próbálkozz | Saját mérés (P02-T13) |
| K-08 | A .NET SDK alapból a git commit SHA-ját írja az `AssemblyInformationalVersion`-be (`0.1.0+<sha>`). Ettől a generátor-DLL minden commitnál más bájtokat kapott, így a commitolt DLL azonnal elavult lett, és első ránézésre platformfüggőségnek tűnt (Windows `bb373ae5…` a `1d4cd18`-on, Linux CI `dd7dca29…` a `25c7a41`-en; 2026-11-28) | **Javítva:** `IncludeSourceRevisionInInformationalVersion=false` a `src/Directory.Build.props`-ban. Azóta a DLL (`5a0b5452…`) projekt- és solution-buildből, tiszta állapotból, valamint Windowson és a Linux CI-ben (run 46158548178) is bájtra azonos; a CI `-Verify` lépése blokkoló | Saját mérés (P02-T10), CI |
| K-09 | **Unity 7 (7000.0.0a22):** a UAL0010 és a UAL0013 (statikus tag `[AutoStaticsCleanup]`/`[NoAutoStaticsCleanup]` nélkül) alapból figyelmeztetés; a `-warnaserror+` (`D-042`) miatt hiba. A `Nexyl.Core` nem fordul (15 hely: `NexylLog`, `NexylLifecycle`, `RotatingFileLogSink`). A 6.6-on ugyanez az analyzer csak a `Default.globalconfig`-gal jelez | **Javítva (2026-11-28, P05-T01):** típusszintű `[NoAutoStaticsCleanup]` (`D-052`); a `StaticsCleanupAttributeScanTests` védi | Saját mérés (P03-T06, P05-T01, `Spikes/p03-unity7`) |
| K-10 | **Unity 7 C# 14-gyel fordít.** A `field` kulcsszó a property-accessorban (CS9273, CS9258); a `com.unity.ide.rider` 3.1.0 nem fordul | A Sandbox manifestjében a Rider-csomagot frissíteni kell a Unity 7-hez; a Nexyl-kód nem érintett (C# 9, `D-006`). **Kezelve (2026-11-28, P05-T02):** a `Sandbox/Unity7` manifestjében nincs Rider-csomag (a VS-csomag marad); a `UnityLatest` változatlan | Saját mérés (P03-T06, P05-T02) |
| K-11 | Unity 7: a projekt `ApiCompatibilityLevel`-e automatikusan `NET`-re vált (a `NET_Standard` helyett) | **Javítva (2026-11-28, P05-T02):** `SandboxSetup.ExpectedApiCompatibility` a 7-en `NET`, a 6.x-en `NET_Standard`; a teszt neve `StandaloneApiCompatibility_IsExpectedForUnityVersion`. A 7-en 17/17 EditMode | Saját mérés (P03-T06, P05-T02) |
| K-12 | Unity 6.6 és 7: hibaszintű obsolete (CS0619) az `Object.GetInstanceID()` (helyette `GetEntityId()`) és az `EditorApplication.hierarchyWindowItemOnGUI` (helyette `…ByEntityIdOnGUI`) | Ezek nem használhatók (`D-045`); a P06 inspector és a P11 Hierarchy is az EntityId-alapú API-t használja | Saját mérés (P03-T03, T04) |
| K-13 | Az `[AutoStaticsCleanup]` generátora saját statikus mezőt ad a típushoz (`__autoCleanup_UnityEngine_PlayModeScope_Both`) | Reflection-alapú statikus-scan ezt szűrje ki | Saját mérés (P03-T03) |
| K-14 | Az importer által előállított `ScriptableObject` csak a vele azonos nevű fájlban lehet („Failed to add object of type …”) | P08 Graph-importer: minden runtime-asset típus saját fájlban | Saját mérés (P03-T02) |
| K-06 | Unity 6.5+: a Lifecycle Management attribútummal (`[OnCodeUnloading]` stb.) jelölt metódus típusának `partial`-nak kell lennie, különben UAC0031 fordítási hiba keletkezik (2026-11-28, 6000.6.11f1) | A `Nexyl.Core` `LifecycleHooks` osztálya `partial`; minden jövőbeli lifecycle-attribútumos típusra érvényes (`CODING_STANDARDS.md` 7.) | Saját mérés (P02-T06) |
| K-15 | **Unity 7 (7000.0.0a22):** az `IProcessSceneWithReport` elavult („Use `AssetPostprocessor.OnProcessScene` instead”, CS0618), a `-warnaserror+` miatt hiba. Az utód (`AssetPostprocessor.OnProcessScene` és `SceneImportContext`) a 6.6-ban nincs meg (2026-11-28) | A `SceneReference` build-hookja nem használja (`D-056`); a jelenetek frissítése a `nexyl.core.refresh_scene_references` parancsban történik | Saját mérés (P05-T08) |
| K-16 | A Unity 6.6 BCL-je nem nullable-annotált: a `string.IsNullOrEmpty`/`IsNullOrWhiteSpace` után a flow-analízis nem tekinti nem-nullnak a változót. A dotnet (netstandard2.1, annotált) alatt ugyanaz a kód hibátlan, a Unityben CS8602/CS8604 hiba lesz, ha a változó egy saját, annotált paraméterbe kerül | A `Pure/` kódban explicit `x == null \|\| x.Length == 0` ellenőrzés; a dotnet-build nem helyettesíti a Unity-fordítást | Saját mérés (P05-T04) |
| K-17 | Batchmode `-nographics` alatt `EditorWindow.GetWindow` hibát naplóz („No graphic device is available”), és a teszt elbukik | Az ablak UI-felépítése külön `Build()` metódusban; a teszt `ScriptableObject.CreateInstance` és `Build()` hívással, megjelenítés nélkül fut | Saját mérés (P05-T08) |
| K-18 | Editor-assemblyben (`includePlatforms: Editor`) lévő `MonoBehaviour` nem adható GameObjecthez („it is an editor script”), az `AddComponent` null-t ad | A jelenetbe tett tesztkomponens a runtime tesztassemblyben van (`Nexyl.Core.Tests`), saját fájlban | Saját mérés (P05-T08) |
| K-19 | Script nélküli asmdef-re a Unity figyelmeztet („will not be compiled, because it has no scripts”), ez sérti a tiszta konzolt | A Setup minden asmdef mellé `AssemblyInfo.cs` horgonyt tesz (`D-054` 5.) | Saját mérés (P05-T07, `verify-setup-fresh-project`) |
| K-20 | Windows PowerShell 5.1: `powershell -File x.ps1 -Arg a=1,b=2` hívásnál a `[string[]]` paraméter egyetlen `"a=1,b=2"` stringként érkezik | A `run-nexyl-command.ps1` vesszőnél bont (az értékben ezért nem lehet vessző) | Saját mérés (P05-T07) |

## 5. Felülvizsgálati napló
| Dátum | Fázis | Változás |
|---|---|---|
| 2026-11-28 | P01 | Első változat |
| 2026-11-28 | P02 indítás | Új: R-23…R-26 (környezeti felmérés, `D-036`) |
| 2026-11-28 | P02 zárás | Új: R-27, K-06, K-07, K-08. Az R-23 és az R-26 kezelve, az R-25 nem következett be. Az U-02 és az U-03 lezárva. Az R-24 a P03-ban zárul |
| 2026-11-28 | P03 zárás | Új: R-28, R-29, K-09…K-14. Az R-11 bekövetkezett (`D-046`); az R-24 és az R-25 lezárva (`D-045`); az R-02, R-08, R-09, R-19 frissítve. A B-01, B-02, B-04 lezárva; a B-03 határideje az első nyilvános kiadás. Az U-06…U-09, U-12, U-13 lezárva; az U-10 és az U-11 részben |
| 2026-11-28 | P05 zárás | Új: R-30, K-15…K-20. A K-09 javítva (`D-052`), a K-10 kezelve, a K-11 javítva (P05-T02). Az U-05 lezárva (`D-054`); az U-01 nyitva (fájdalomnapló, P05-T09) |
