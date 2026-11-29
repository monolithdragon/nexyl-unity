# Nexyl – Adatforrások, korlátok és licenc-megjegyzések

Állapot: P01, 2026-11-28. Minden forrás **2026-11-28-án ellenőrizve**, hacsak másként nem jelöljük.
Megbízhatóság: **H** = hivatalos Unity-dokumentáció vagy hivatalos Unity-közlemény · **HS** = hivatalos fórumposzt Unity-munkatárstól (élő dokumentum, változhat) · **K** = közösségi vagy harmadik féltől származó forrás (csak tájékoztató) · **B** = belső projektdokumentum.

## 1. Unity Engine – hivatalos dokumentáció

| ID | Forrás | Mire használjuk | Megb. | Megjegyzés |
|---|---|---|---|---|
| S-01 | [System requirements for Unity 6.3](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements) | Editor OS-, CPU-, GPU- és RAM-követelmények; IL2CPP-előfeltételek | H | `ARCHITECTURE.md` 3. |
| S-02 | [Unity 6 release support](https://unity.com/releases/unity-6/support) | 6.3 LTS támogatás 2027 decemberéig; 6.0 LTS 2026 októberéig; LTS-modell | H | Verzióstratégia (`D-005`) |
| S-03 | [C# compiler and language version reference (6.3)](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/overview-of-dot-net-in-unity/csharp-compiler) | C# 9, nem támogatott nyelvi elemek, record-korlát | H | `D-006` |
| S-04 | [.NET profile support](https://docs.unity3d.com/Manual/dotnetProfileSupport.html) · [EditorAssembliesCompatibilityLevel (6.3)](https://docs.unity3d.com/ScriptReference/EditorAssembliesCompatibilityLevel.html) | .NET Standard 2.1, illetve .NET Framework 4.8 profil | H | `D-006` |
| S-05 | [Create and use a source generator (6.3)](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/script-compilation/roslyn-analyzers/create-source-generator) · [6.6-os változat](https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/roslyn-analyzers/create-source-generator) | netstandard2.0, `Microsoft.CodeAnalysis.CSharp` 4.3, `RoslynAnalyzer` label | H | Generátor-toolchain (P02) |
| S-06 | [Analyzer scope and rule set files](https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/script-compilation/roslyn-analyzers/analyzer-scope-and-diagnostics) | Az asmdef-mappában lévő analyzer csak az adott és a rá hivatkozó assemblykre hat | H | `ARCHITECTURE.md` 5.2 |
| S-07 | [Conditionally including assemblies](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/script-compilation/assembly-definition-files/includes) | Version Defines és Define Constraints, csomagverzió szerinti feltételes fordítás | H | `D-009`, opcionális integrációk |
| S-08 | [Package layout (6.3)](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/cus-pkg-lp/cus-pkg-development/cus-pkg-structure/cus-layout) | Mappastruktúra, asmdef-elnevezés, `~` mappák | H | `ARCHITECTURE.md` 11. |
| S-09 | [Package manifest reference (6.3)](https://docs.unity3d.com/Manual/upm-manifestPkg.html) | `package.json` kötelező és ajánlott mezői; SemVer; a függőségeknél nincs tartomány-szintaxis | H | Kiadási checklist |
| S-10 | [Testing your code / Unity Test Framework (6.3)](https://docs.unity3d.com/Manual/test-framework/test-framework-introduction.html) | A UTF core csomag, a Unity saját NUnit 3.5-alapú változata | H | `ARCHITECTURE.md` 9. |
| S-11 | [TypeCache (6.3)](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/typecache) | Gyors típus- és attribútumfelderítés editorban | H | `D-012` |
| S-12 | [Enter Play mode without domain reload (6.7)](https://docs.unity.com/en-us/engine/6000.7/manual/scripting/compilation-and-code-reload/code-reloading-editor/domain-reloading) · [AutoStaticsCleanupAttribute (6.5)](https://docs.unity3d.com/ScriptReference/Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute.html) | Lifecycle Management API (6.5+), a `partial` követelmény, UAL-analyzerek | H | `D-011`, Reload Doctor |
| S-13 | [CoreCLR scripting back end (7000.0)](https://docs.unity.com/en-us/engine/7000.0/manual/programming-environment/scripting-backends/coreclr) | A CoreCLR code reload modellje | H | Unity 7-felkészülés |

## 2. Unity – hivatalos közlemények és fórumposztok

| ID | Forrás | Mire használjuk | Megb. | Megjegyzés |
|---|---|---|---|---|
| S-14 | [Path to CoreCLR, 2026: Upgrade Guide](https://discussions.unity.com/t/path-to-coreclr-2026-upgrade-guide/1714279) | Code reload, a statikus állapot nem nullázódik, `GetAssemblies`/`Location`/`DomainUnload` alternatívák, `BinaryFormatter`, `string.GetHashCode`, statikus konstruktorok | HS | **Élő dokumentum.** A régebbi szövegrészek a Mono kiváltását a „6.8”-hoz kötik. Az S-15 szerint a CoreCLR editor a 7.0 alphában jelent meg; **értelmezésünk szerint** a „6.8” az azóta Unity 7-ként bejelentett verzió. A P03-ban ellenőrizendő |
| S-15 | [CoreCLR, Scripting, and .NET Update, October 2026](https://discussions.unity.com/t/coreclr-scripting-and-net-update-october-2026/1738338) | A 7.0 alpha 2026-10-05-től; C# 9 / .NET Standard 2.1; .NET 10 / C# 14 dátum nélkül; 6.7 LTS-paritás; MSBuild-irány | HS | `PROJECT_STATE.md` 8. |
| S-16 | [Unity 7.0 alpha is now available](https://discussions.unity.com/t/unity-7-0-alpha-is-now-available/1738310) | Alpha-állapot | HS | **Közvetett:** a GameFromScratch összefoglalója hivatkozik rá; közvetlenül nem olvastuk |
| S-17 | [Unite Seoul 2026 keynote recap](https://unity.com/blog/unite-seoul-keynote-2026-recap) | Unity 7 Preview 2026 decemberében, teljes kiadás 2027 Q1-ben | H | **[SZOLGÁLTATÓFÜGGŐ]** `A-06` |
| S-18 | [Define and name Unity CLI commands](https://docs.unity.com/en-us/unity-cli/command-name-conventions/define-command) · [Command naming conventions](https://docs.unity.com/en-us/unity-cli/command-name-conventions) | `[CliCommand]`, snake_case csoport- és parancsnevek; a konvenció a `com.unity.pipeline` 0.9.0-exp.1-től érvényes | H | `D-009` |
| S-19 | [Unity Pipeline package & CLI walkthrough](https://unity.com/resources/unity-pipeline-cli-technical-walkthrough) · [Meet the Unity CLI](https://unity.com/blog/meet-the-unity-cli) | A Pipeline HTTP/JSON API-ja, Unity 6.0+, kísérleti, localhost | H | T5 fenyegetés |
| S-20 | [Graph Toolkit – Introduction](https://docs.unity3d.com/Packages/com.unity.graphtoolkit@0.1/manual/introduction.html) · [GTK experimental release (6.2)](https://discussions.unity.com/t/unity-s-graph-toolkit-experimental-available-today-in-unity-6-2/1664909) · [GTK update in 6.7 beta](https://discussions.unity.com/t/graph-toolkit-update-in-unity-6-7-beta/1735612) | Nincs runtime-backend; minimum 6.2; kísérleti; 6.7 béta: State Machine, polimorf portok; a vizualizációs API instabil | H/HS | `R-02`, P08 |
| S-21 | [Hierarchy window reference (6.4)](https://docs.unity3d.com/6000.4/Documentation/Manual/hierarchy-reference.html) · [New Hierarchy window (6.7 alpha)](https://docs.unity.cn/6000.7/Documentation/Manual/new-hierarchy.html) · [HierarchyWindow API (6.6)](https://docs.unity.cn/6000.6/Documentation/ScriptReference/Unity.Hierarchy.Editor.HierarchyWindow.html) | Az új Hierarchy preview; `Unity.Hierarchy.Editor` API | H | `U-07`, P11 |

## 3. Asset Store és csomagszabályok

| ID | Forrás | Mire használjuk | Megb. |
|---|---|---|---|
| S-22 | [Asset Store Submission Guidelines](https://assetstore.unity.com/publishing/submission-guidelines) | Kötelező: 1.1.b (nincs hiba vagy figyelmeztetés), 1.2 (harmadik fél licencei; GPL/LGPL tilos), 1.3.a (2022.3+), 1.5.e (opt-in analitika), 1.6 (AI-közzététel), 2.1.e (150 karakteres útvonal), 2.3 (dokumentáció), 2.5.a (namespace), 2.5.g (belső API reflection tilos), 2.5.h (Fast Enter Play Mode 6.6-tól), 2.5.i (nincs obsolete-figyelmeztetés), 2.5.1.a (menük), 2.5.1.e (csomagmódosítás tilos), 5.2.c (UPM-függőség), 5.2.e (manifest), 5.2.i (author = publisher) | H |
| S-23 | [Unity Package Guidelines](https://unity.com/legal/terms-of-service/software/package-guidelines) | Opt-in adatgyűjtés és projektmódosítás; reklám és vásárlásra ösztönzés tilos az editorban; Unity-védjegy nem használható. Az oldal 2020-11-04-i dátumú, és az editoron keresztül terjesztett csomagokra vonatkozik | H |
| S-24 | [UPM publishing on the Asset Store](https://assetstore.unity.com/publishing/upm-publishing) · [Create a Publisher Portal product draft](https://docs.unity.com/en-us/asset-store/publishing/upm-packages/create-draft) · [UPM product revenue and sales](https://docs.unity.com/en-us/asset-store/publishing/upm-packages/revenue) | Namespace-séma (`com.publisher.product[.package]`); a mappanév egyezik a `name` mezővel; ID- és szelfi-ellenőrzés; aláírt csomagok; a fizetős UPM státusza nem egyértelmű | H, **[SZOLGÁLTATÓFÜGGŐ]** |
| S-25 | [Unity Core Standards](https://unity.com/core-standards) | A csomagok aláírása; a UPM-publikálás korai hozzáférésben | H |

## 4. Közösségi és egyéb források (csak tájékoztató)

| ID | Forrás | Mire használjuk | Megb. |
|---|---|---|---|
| S-26 | [Unity Issue Tracker: UAL0010/UAL0013 fix → CS0260](https://issuetracker.unity.com/issues/24221/statics-analyzers-prescribed-fix-breaks-the-build-ual0010ual0013-tell-you-to-add-an-attribute-and-doing-exactly-that-produces-cs0260) | Ha a javasolt attribútumot `partial` nélkül alkalmazzuk, a build eltörik | H (hibajegy) |
| S-27 | [Unity no longer supports manual activation of Personal licenses](https://discussions.unity.com/t/unity-no-longer-supports-manual-activation-of-personal-licenses/926760) | A CI-licencelés korlátja | K |
| S-28 | [Graph Toolkit fórumtag](https://discussions.unity.com/tag/graph-toolkit/159610) | Verziótörések jelei (pl. GTK 0.4.0-exp.2 hibás a 6.3.23-on) | K |

## 5. Belső források

| ID | Forrás | Tartalom |
|---|---|---|
| S-29 | `claude/nexyl-piackutatas-2026-11.md` (projektdokumentum) | Piaci rések, versenytársak, javasolt stratégia, a validálás lépései |
| S-30 | `claude/nexyl-architektura.md` (projektdokumentum) | A korábbi architektúra-tervezet; a `docs/ARCHITECTURE.md` felváltja |
| S-31 | Unity Release API (`services.api.unity.com/unity/editor/release/v1/releases`, lekérdezve 2026-11-28) | A legfrissebb 6.3 LTS patch: 6000.3.29f1 (2026-11-19, changeset `96d2fe17529c`) **[SZOLGÁLTATÓFÜGGŐ]** |
| S-32 | A Unity 6000.6.11f1 XML-dokumentációja (`Editor/Data/Managed/UnityEngine/UnityEngine.xml`, helyben) | `Unity.Scripting.LifecycleManagement`: `OnCodeLoaded`, `OnCodeUnloading`, `OnCodeInitializing`, `OnCodeDeinitializing`, `AutoStaticsCleanup`, `NoAutoStaticsCleanup` |
| S-33 | Saját mérések, P02 (`docs/phases/phase-02-foundations-toolchain.md`) | Analyzer-hatókör (Bee rsp), UAC0031 (K-06), privát repós UPM-hitelesítés (K-07), a DLL reprodukálhatósága (K-08), teljesítmény-referencia |

## 6. Futás közbeni adatforrások (amit a Nexyl olvas és ír)

Csak publikus Unity API (`D-010`).

| Adat | Forrás (publikus API) | Modul | Korlát |
|---|---|---|---|
| Szerializált mezők | `SerializedObject`, `SerializedProperty` | Inspector | Főszál; az írás `ApplyModifiedProperties`-szel |
| Típusok és attribútumok | `TypeCache` (editor), generált regiszter (runtime) | Core, Inspector, Reload Doctor | `TypeCache` csak editorban |
| Assemblyk listája | `CompilationPipeline` | Reload Doctor | Csak editor |
| Assetek és útvonalak | `AssetDatabase`, `PackageManager.PackageInfo` | Core, Setup, Workflow | Főszál; tömeges írás batch-elve |
| Tagek és layerek | `ProjectSettings/TagManager.asset` `SerializedObject`-en át, `LayerMask.LayerToName` | Workflow, Hierarchy | A pontos API-választás P05-ben |
| Sorting layerek | `SortingLayer.layers` | Workflow | – |
| Build-jelenetek | `EditorBuildSettings.scenes` | Workflow | – |
| Animator-paraméterek | `UnityEditor.Animations.AnimatorController` | Workflow (később) | – |
| Hierarchy-sorok | `EditorApplication.hierarchyWindowItemOnGUI`; `Unity.Hierarchy` (preview) | Hierarchy | IMGUI-callback; az új API preview |
| GTK-gráfok | `Unity.GraphToolkit.Editor` | Graph | Kísérleti |
| Fordítói üzenetek | `CompilationPipeline.assemblyCompilationFinished` | Reload Doctor (lehetséges forráshely, `U-06`) | Csak editor |

## 7. Licenc-megjegyzések

| Tétel | Licenc / feltétel | Teendő |
|---|---|---|
| Unity-dokumentáció | A Unity felhasználási feltételei | Nem másolunk belőle szöveget a saját dokumentációba; csak hivatkozunk rá |
| Unity Registry-csomagok és -modulok (GTK, Pipeline, Test Framework, Performance Testing, Code Coverage) | **Ellenőrizve 2026-11-28 (P03-T02, T05):** a GTK 6000.4-től editor-modul, az Editor része. A régi csomag (6.2–6.3) licence a Unity Package Distribution License. A `com.unity.pipeline` 1.0.1 licence a Unity Terms of Service | A Nexyl csak hivatkozik rájuk, nem terjeszti őket: a felhasználó a Unitytől kapja. Fizetős termékben a GTK-modul használata így nem licencakadály (`A-18`). A Pipeline-adapter opcionális marad (`D-009`) |
| Fejlesztői eszközök (.NET SDK, Roslyn NuGet, NUnit NuGet, Roslyn-tesztkönyvtárak) | MIT (a felhasználás előtt csomagonként ellenőrizendő) | Csak fejlesztéshez; a csomagokba nem kerülnek (`D-003`) |
| GitHub Actions (hivatalos és közösségi) | Az adott Action licence | SHA-ra pinelve; csak permisszív licenc |
| Nexyl saját csomagjai | Még nincs döntés (`D-027`); addig minden jog fenntartva | Minden csomagban `LICENSE.md` és `Third Party Notices.md` (harmadik fél nélkül: „None”) |
| Asset Store-korlát | GPL/LGPL és nyílt forrást kikényszerítő függő licenc tilos (1.2.b) | A `D-002` ezt eleve kizárja |

## 7a. P03-as újraellenőrzés (2026-11-28, P03-T01)

A gyors források mind 90 napnál frissebbek (P01, 2026-11), ezért a szabály nem követelte meg az újraellenőrzést. Mivel a kapu döntései ezeken múlnak, a P03 elején mégis újraellenőriztük őket. Az eredmény négy új forrás:

| ID | Forrás | Mit mond (2026-11-28) | Megb. | Érintett |
|---|---|---|---|---|
| S-34 | Unity Release API (`services.api.unity.com/unity/editor/release/v1/releases?version=<x>`) | Unity 7: a legfrissebb a 7000.0.0a22 (ALPHA, 2026-11-26). **Preview vagy béta még nincs.** 6.7: 6000.7.0b11 (BETA). 6.6: 6000.6.11f1 (SUPPORTED, ez a telepített). 6.3 LTS: 6000.3.29f1 | H | `A-06`, `U-14`, T06 |
| S-35 | A helyben telepített editorok `BuiltInPackages/com.unity.graphtoolkit/package.json` és `LICENSE.md` fájlja (6000.6.11f1, 7000.0.0a22); a Unity Registry `com.unity.graphtoolkit` bejegyzése | **A GTK a 6000.4-től editor-modul** (`UnityEditor.GraphToolkitModule.dll`, névtér: `Unity.GraphToolkit.Editor`). A csomag csak `shim` (0.5.0-exp.1: „no longer supported”). A registryben a legfrissebb 0.4.0-exp.2 (2025-09-18, `unity: 6000.2`), ez szolgálja ki a 6.2–6.3-at. Licenc: Unity Package Distribution License | H | `A-07`, `A-18`, `U-13`, T02 |
| S-36 | Unity Registry `com.unity.pipeline` (`packages.unity.com`) | 1.0.0 (2026-11-11) és 1.0.1 (2026-11-20): **már nem experimental**. `unity: 6000.0`; függőségei: `test-framework`, `nuget.mono-cecil`, `nuget.newtonsoft-json`, `modules.uielements`, `modules.jsonserialize`, `modules.screencapture`. A Unity CLI 1.0.0 2026-11-12-én jelent meg ([release notes](https://docs.unity.com/en-us/unity-cli/release-notes/2026/november)) | H | `A-16`, `U-08`, `R-09`, T05 |
| S-37 | [Publishing UPM packages (Unity 6.4 Manual)](https://docs.unity3d.com/Manual/asset-store-upm-publish.html) · [UPM publishing](https://assetstore.unity.com/publishing/upm-publishing) | A Publisher Portalon **fizetős UPM-csomag még nem érhető el**, ingyenes igen. A publisher-namespace fordított DNS, és domainellenőrzéssel foglalható le. A módosításához a supporthoz kell fordulni | H, **[SZOLGÁLTATÓFÜGGŐ]** | `A-08`, `A-09`, `D-008`, `D-025`, T07 |

| S-38 | [Enroll as a UPM publisher](https://docs.unity.com/en-us/asset-store/publishing/upm-packages/apply) · [UPM product revenue and sales](https://docs.unity.com/en-us/asset-store/publishing/upm-packages/revenue) · [Create a product draft](https://docs.unity.com/en-us/asset-store/publishing/upm-packages/create-draft) (2026-os oldalak) | Magánszemély domain nélkül is regisztrálhat: a namespace a Persona-ellenőrzött jogi névből képződik, a DNS-ellenőrzés opcionális. A namespace a regisztrációkor rögzül. A termékek között megosztott függőség külön termék. A revenue-oldal UPM-vásárlásról ír, ami **ellentmond az S-37-nek** (fizetős UPM) | H, **[SZOLGÁLTATÓFÜGGŐ]** | `A-08`, `A-09`, `D-008`, `D-025` |
| S-39 | RDAP (`rdap.verisign.com`, `rdap.org`), lekérdezve 2026-11-28 · webes keresés „Nexyl” névre | `nexyl.com` foglalt (2014 óta), `nexyl.net` és `nexyl.app` foglalt (2026-02-02 óta). `nexyl.dev`, `.games`, `.org` szabad. „Nexyl” néven fut egy filament és egy gyógyszer is; a filamentnél 2026-11-ben jogi okból névcsere történt. Védjegy-adatbázist közvetlenül nem kérdeztünk le | K | `A-20`, `U-12`, `R-19` |
| S-40 | Saját mérések, P03 (`Spikes/p03-*/README.md`, `docs/phases/phase-03-spikes-gate.md`) | Unity 7-kompatibilitás, statikus scan és UAL, Pipeline-adapter, GTK importer és executor, Hierarchy API | B (mérés) | P03 kapu |
| S-41 | P05-ös újraellenőrzés (2026-11-28): Unity Release API (mint S-34) · [Unity 7 Roadmap Revealed at Unite Seoul](https://unity.com/en/news/unity-7-roadmap-revealed-at-unite-seoul) · [Game Developer: Unity 7 roadmap](https://www.gamedeveloper.com/programming/unity-unveils-unity-7-roadmap-with-update-path-that-won-t-break-your-build) | Változatlan: 7000.0.0a22 (ALPHA, 2026-11-26), 6000.7.0b11 (BETA), 6000.6.11f1 (SUPPORTED). A Unity 7 bétája a bejelentés szerint decemberben indul, a teljes kiadás 2027 Q1 | H, **[SZOLGÁLTATÓFÜGGŐ]** | `A-06`, `U-14`, `D-053` |
| S-42 | P06-os újraellenőrzés (2026-11-29): webes keresés a Unity 7 bétájáról · [Unity 7 Roadmap Revealed at Unite Seoul](https://unity.com/kr/news/unity-7-roadmap-revealed-at-unite-seoul) · [GamesBeat: Unity 7 in Q1 2027](https://gamesbeat.com/unity-says-ai-enabled-unity-7-game-engine-coming-in-q1-2027/) · helyben telepített editorok | Változatlan: a béta (Preview) decemberre, a teljes kiadás 2027 Q1-re van bejelentve; 2026-11-29-ig nincs hír a béta indulásáról. Helyben 6000.6.11f1 és 7000.0.0a22 | H, **[SZOLGÁLTATÓFÜGGŐ]** | `A-06`, `U-14`, `D-057` |
| S-43 | Saját mérések, P06 (`Spikes/p06-inspector/README.md`, `docs/phases/phase-06-inspector-c1.md`, `artifacts/p06-final/`) | Inspector-mechanizmus publikus API-val (U-04), UI Toolkit batchmode-ban, `PropertyField` és konkrét vezérlők, NFR-04 inspector-költségvetések a 6.6-on és a 7-en, CoreCLR reflection-boxing | B (mérés) | `D-058`, `D-060`, K-21…K-25 |
| S-44 | P07-es újraellenőrzés (2026-11-29): webes keresés a Unity 7 bétájáról · [Unity 7 Roadmap Revealed at Unite Seoul](https://unity.com/news/unity-7-roadmap-revealed-at-unite-seoul) · [Unity 7.0 Alpha User Manual](https://docs.unity.com/ja-jp/engine/7000.0/manual) · helyben telepített editorok | Változatlan: a béta (Preview) decemberre, a teljes kiadás 2027 Q1-re van bejelentve; a kézikönyv a 7000.0-t még alphaként írja le. Helyben 6000.6.11f1 és 7000.0.0a22 | H, **[SZOLGÁLTATÓFÜGGŐ]** | `A-06`, `U-14`, `D-061` |

A Unity 7 keynote-tervén (S-17) nincs változás: a Preview (a Unity szóhasználatában „early Beta”) 2026 decemberére, a teljes kiadás 2027 Q1-re várható. Pontos dátum nincs ([Unite Seoul recap](https://unity.com/blog/unite-seoul-keynote-2026-recap)).

## 8. Forrásfrissítési szabály
- **Gyorsan változó témák** (Unity 7, CoreCLR, GTK, Pipeline, új Hierarchy, Asset Store-szabályok): minden fázis indításakor újraellenőrizni, ha a legutóbbi ellenőrzés 90 napnál régebbi.
- **Stabil témák** (csomagformátum, asmdef, C#-nyelvi szint): főverzió-váltáskor ellenőrizni.
- Új forrás felvétele: ID, link, ellenőrzés dátuma, megbízhatóság, és melyik döntést vagy követelményt támasztja alá.
- Ha egy forrás ellentmond a dokumentációnak: a `KNOWN_ISSUES.md`-be új tétel kerül, és az érintett döntés felülvizsgálatra jelölődik.
