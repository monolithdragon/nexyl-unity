# Átadás: PHASE 01 → PHASE 02

**Kinek szól:** a következő, külön chatben dolgozó AI-nak (és a tulajdonosnak).
**Dátum:** 2026-11-28 · **Előző fázis:** P01 – Követelmények és architektúra (kész) · **Következő:** P02 – Fejlesztői alapok és toolchain

---

## 0. Kontextus egy bekezdésben
A Nexyl egy egyszemélyes, AI-támogatással fejlesztett, harmadik féltől független Unity-framework (editor-eszközök és vékony runtime-alap). Elsődleges célja a tulajdonos saját játékfejlesztésének gyorsítása, másodlagos célja ingyenes és fizetős Asset Store-termékek alapja. A P01 csak tervezési dokumentumokat hozott létre; **kód, repo és Unity-projekt még nincs.** A korábbi chatek tartalma nem érhető el. Az igazságforrás a `docs/` mappa, illetve a Claude-projekt dokumentumai.

## 1. Kötelező olvasási sorrend
1. Ez a fájl.
2. `CLAUDE.md` (állandó munkaszabályok; a repó gyökerébe kerül, a Claude-projektben a `repo-root/CLAUDE.md` útvonalon van)
3. `docs/PROJECT_STATE.md`
4. `docs/ARCHITECTURE.md` (különösen 2., 3., 5., 6., 8.7, 9., 11., 12. fejezet)
5. `docs/DECISIONS.md` (index és 3. fejezet: feltételezések)
6. `docs/ROADMAP.md`: 2. fejezet és P02
7. `docs/KNOWN_ISSUES.md`
8. Szükség szerint: `REQUIREMENTS.md` (FR-CORE-01…05), `DATA_DICTIONARY.md` (elnevezések, 3.1 és 3.2), `DATA_SOURCES.md`

## 2. Kötelező szabályok a kódíráshoz
1. **A szállított csomagokban nincs harmadik féltől származó függőség** (`D-002`). Fejlesztői eszköz megengedett (`D-003`).
2. **Csak publikus Unity API**, belső API reflectionnel tilos (`D-010`).
3. **C# 9**, a 6.3-ban nem támogatott elemek nélkül: init-only setter, module initializer, kovariáns visszatérés, record szerializált típusban (`D-006`).
4. **Tiltott API-k:** `ARCHITECTURE.md` 6. fejezet (`D-012`).
5. **Módosítható statikus állapot csak az életciklus-szolgáltatáson át**, regisztrált resettel (`D-011`). A Sandbox mindig domain reload nélkül fut.
6. **Függőségi irány:** a runtime kód soha nem hivatkozik editor kódra; csomag csak a core-ra épül (`ARCHITECTURE.md` 5.3).
7. **Alapból minden `internal`**; a publikus API XML-dokumentált.
8. **A Unity-független logika a `Pure/` mappákba kerül**, és dotnet alatt is fordul (`D-014`).
9. **Tiszta konzol:** 0 hiba és 0 figyelmeztetés a Nexyl-assemblykből (NFR-03).
10. **Nincs hálózat és nincs telemetria** (`D-018`). A fájlírás atomikus, és csak a projektgyökéren belül történik (`D-019`).
11. **Elnevezések:** `DATA_DICTIONARY.md` 2. fejezet (`Nexyl.Core`, `NXL0001`, `Nexyl.Core.Lifecycle` stb.).
12. A P01 döntéseit nem szabad csendben felülírni. Ha új döntés kell, az új bejegyzést kap a `DECISIONS.md`-ben (`D-036`-tól).

## 3. Aktuális állapot
- Kód: nincs. Repo: nincs. Sandbox: nincs.
- Dokumentumok: a `docs/` 10 fájlja kész (`PROJECT_STATE.md` 5. fejezet), valamint a Claude-projektben a `claude/nexyl-piackutatas-2026-11.md` és a felváltott `claude/nexyl-architektura.md`.
- A tulajdonos még nem hagyta jóvá kifejezetten a „Javasolt” döntéseket; a `D-024` szerint alapértelmezésként érvényesek.

### 3.1 Fontos végrehajtási korlát
**Helyi mód (Claude Code a tulajdonos gépén, pl. VS Code):** ez a korlát nem érvényes. Az AI maga futtatja a dotnetet, a gitet és a Unity batchmode-ot: projekt létrehozása, tesztek, IL2CPP build. Előtte szól, hogy a Unity Editor ne tartsa nyitva ugyanazt a projektet. A Claude-projekt dokumentumait ilyenkor nem éri el, ezért a `docs/` mappának és a `CLAUDE.md`-nek a repóban kell lennie.

**Felhő mód (claude.ai):** az AI felhőkörnyezetében **nincs Unity Editor és nincs Unity-licenc** (`R-22`). Ezért:
- Az AI megírja a kódot, a szkripteket és a dotnet-teszteket. Ha a környezetben elérhető vagy telepíthető a .NET SDK, ezeket le is futtatja; ha nem, a CI-ban és a tulajdonos gépén futnak.
- A Unity-függő ellenőrzéseket (a P02 1., 3., 4., 5. és 6. befejezési feltétele) **a tulajdonos futtatja a saját gépén** a `tools/` szkriptekkel. Az eredményt (artefakt XML, konzolkimenet) visszaadja a chatnek. Ha a chat a desktop appon keresztül a tulajdonos gépéhez kapcsolódik, és van shell-hozzáférés, ezeket az AI is futtathatja.
- A szkriptek ezért gépileg olvasható kimenetet adnak (NUnit XML és összefoglaló JSON), és egyértelmű kilépési kódot.
- A kódnak egy olyan helyre kell kerülnie, ahol a tulajdonos eléri (GitHub-repó vagy a gépe egy mappája). Ezt a fázis elején tisztázni kell (6. fejezet, 4. kérdés).

## 4. PHASE 02 feladatlista
| # | Feladat | Elfogadás |
|---|---|---|
| P02-T01 | **Indítás:** a dokumentumok elolvasása; a 6. fejezet kérdései egy üzenetben; a Unity 6.3 LTS aktuális patch-verziójának ellenőrzése | A válaszok vagy alapértelmezések a `DECISIONS.md`-ben (`A-01…A-05`, `A-12` frissítve) |
| P02-T02 | **Repo-alap:** `.gitignore` (Unity, dotnet, `artifacts/`), `.gitattributes` (LF, `*.cs diff=csharp`), `.editorconfig`, `global.json` (.NET 10 SDK), README (előfeltételekkel), ideiglenes LICENSE (minden jog fenntartva), a `docs/` és a `CLAUDE.md` bemásolva (az utóbbi a repó gyökerébe) | Friss klón után a `git status` tiszta; a README alapján a környezet felállítható |
| P02-T03 | **`docs/CODING_STANDARDS.md`:** elnevezés, láthatóság, nullable-szabály, allokációs szabályok, tiltott API-k, napló- és diagnosztikahasználat, tesztelnevezés, Conventional Commits | Minden 2. fejezetbeli szabály szerepel benne, példákkal |
| P02-T04 | **`com.nexyl.core` váz:** `package.json` (`name`, `displayName`, `version` 0.1.0, `unity` 6000.3, `description`, `author`), README, CHANGELOG (Keep a Changelog), `LICENSE.md`, `Third Party Notices.md` („None”), `Runtime/` és `Editor/` asmdef-ek, `Tests/Editor` és `Tests/Runtime` asmdef-ek, `Documentation~/index.md` | A csomag hibátlanul importálódik a Sandboxba |
| P02-T05 | **`Sandbox/Unity63LTS`:** a manifestben `file:` hivatkozás, Enter Play Mode Options domain reload nélkül, .NET Standard 2.1, IL2CPP a desktop célplatformra, a `ProjectVersion.txt` rögzítve | 1. befejezési feltétel; `A-15` igazolva |
| P02-T06 | **Core-primitívek:** FR-CORE-04 (stabil hash, `Pure/`), FR-CORE-02 (diagnosztika, `Pure/`), FR-CORE-01 (naplózás: a `Pure/` mag és a Unity-sinkek), FR-CORE-03 (életciklus: 6.3-as hookok és a 6.5+ ág feltételes fordítással), FR-CORE-05 (útvonal-feloldás) | L1-tesztek (hash ismert értékekre és több futás között; formázás; körpuffer). L3-teszt: két play mode-belépés után nincs maradék állapot (6. feltétel). Útvonal: a `Packages/` alól automatikus teszt, az `Assets/` alól dokumentált kézi ellenőrzés (automatizálás: P04) |
| P02-T07 | **`com.nexyl.serialization` váz és generátor-toolchain:** `src/Nexyl.Serialization.Generator` (netstandard2.0, `Microsoft.CodeAnalysis.CSharp` 4.3.x, lehetőleg incremental generator), `tools/build-generators`, a DLL és a `.meta` az `Analyzers/` mappában (`RoslynAnalyzer` label, platformok kikapcsolva). Hello world: egy jelölő típust generál, module initializer nélkül | 4. feltétel (pozitív és negatív hatókörteszt két teszt-assemblyvel); 5. feltétel (IL2CPP smoke) |
| P02-T08 | **dotnet tesztinfra:** `src/Nexyl.Pure` (netstandard2.1, LangVersion 9, a `Packages/**/Pure/**` fájlokat linkeli), `src/tests/Nexyl.Pure.Tests`, `src/tests/Nexyl.Generator.Tests` (golden/snapshot), solution, NuGet lock file-ok | 2. feltétel; 7. feltétel (negatív próba: Unity-hivatkozás a `Pure/`-ban elbuktatja a buildet) |
| P02-T09 | **`tools/run-unity-tests`** (PowerShell 7): a Unity-útvonal paraméterből vagy környezeti változóból jön; batchmode EditMode és PlayMode; NUnit XML és összefoglaló JSON az `artifacts/` mappába; hibánál nem nulla kilépési kód | 3. feltétel |
| P02-T10 | **CI `ci-dotnet.yml`:** push és PR eseményre, Linux runner, `setup-dotnet` a `global.json`-ból, restore lock móddal, build figyelmeztetés-hibával, test; Actions SHA-ra pinelve; `permissions: contents: read` | A CI zöld a `main` ágon |
| P02-T11 | **Figyelmeztetés = hiba a Unity-assemblykben:** az assemblynkénti `csc.rsp` kipróbálása (`A-17`); ha nem működik, egy szkript a fordítási napló ellenőrzésére | A döntés és az indoklás a `DECISIONS.md`-ben |
| P02-T12 | **Teljesítmény-referencia** (`A-11`): a gép specifikációja; egy üres Sandbox play mode-belépési ideje; a Nexyl-inicializáció ideje (`ProfilerMarker`) | Az eredmény a `phase-02` dokumentumban; az NFR-04 szükség esetén korrigálva |
| P02-T13 | **UPM git-fogyasztás próbája** (`A-14`): tag `com.nexyl.core/v0.1.0`, egy próbaprojektben git URL-lel, `?path=` és `#tag` paraméterrel | Működik, vagy a `D-007` módosítva |

## 5. A PHASE 02 befejezési feltételei
Pontosan a `ROADMAP.md` P02 nyolc feltétele, mindegyikhez bizonyítékkal (tesztkimenet, artefakt, képernyőkép vagy fájl). Emellett a `ROADMAP.md` 2. fejezetének zárási szabályai is érvényesek.

## 6. A fázis elején egy üzenetben feltenni (egyik sem blokkoló)
| # | Kérdés | Alapértelmezés, ha nincs válasz |
|---|---|---|
| 1 | Milyen operációs rendszeren fejlesztesz? | Platformfüggetlen PowerShell 7-szkriptek (`A-02`) |
| 2 | Heti hány órát fordítasz a Nexylre? | 1 FTE (`A-01`) |
| 3 | Milyen Unity-licenced van (Personal vagy Pro)? | Personal; a Unity-tesztek lokálisan futnak (`A-04`, `D-026` A) |
| 4 | Hol legyen a kód: GitHub-repó (ki hozza létre, és van-e hozzáférés a chatből), vagy a géped egy mappája? | Privát GitHub-repó `nexyl` néven; ha nincs push-hozzáférés, a fázis végén zip-csomagban adjuk át (`A-03`) |
| 5 | Milyen Unity-verzión fut a saját játékod? | 6.3 LTS vagy újabb (`A-12`) |
| 6 | Van-e kifogásod a `DECISIONS.md` „Javasolt” döntései ellen? | Nincs; mind érvényes (`D-024`) |

## 7. Amit NE csinálj a P02-ben
- Ne hozz létre más csomagot a `core`-on és a `serialization` vázán kívül.
- Ne implementálj parancsréteget, Reload Doctort, Setupot, Workflow-t, Inspectort vagy szerializáló logikát (a generátor csak hello world).
- Ne adj harmadik féltől származó függőséget egyetlen `package.json`-hoz sem.
- Ne kapcsold vissza a domain reloadot a Sandboxban.
- Ne commitolj licencfájlt, tokent vagy gépspecifikus útvonalat.
- Ne zárd le a fázist handoff nélkül.

## 8. Ellenőrizendő a P02-ben
`A-14` (git URL és path), `A-15` (`file:` relatív útvonal), `A-17` (`csc.rsp`), `A-11` (teljesítménycélok). Az eredmények a `DECISIONS.md` 3. fejezetébe kerülnek (megerősítve vagy cáfolva, dátummal).

## 9. A fázis végén kötelező
1. Frissíteni: `PROJECT_STATE.md`, `DECISIONS.md`, `KNOWN_ISSUES.md`, a `CLAUDE.md` parancstáblázatát (8. fejezet) a ténylegesen létrejött parancsokkal; a `ROADMAP.md`-t csak akkor, ha a terv változott.
2. Létrehozni: `docs/phases/phase-02-foundations-toolchain.md` (kezdőbarát leírás) és `docs/handoffs/phase-02-handoff.md` (a PHASE 03 indító promptjával).
3. A dokumentumokat a Claude-projektbe is menteni (ugyanazokra a `docs/…` útvonalakra), hogy a következő chat elérje őket. Helyi módban, ahol ehhez nincs hozzáférés, a módosult fájlok listáját kell átadni a tulajdonosnak feltöltésre.

## 10. Bemásolandó indító prompt a PHASE 02 chathez

```text
PHASE 02 – Fejlesztői alapok és toolchain (Nexyl)

Ez a Nexyl projekt PHASE 02-je. A korábbi chatek tartalma nem érhető el; az igazságforrás a projekt docs/ dokumentumai (a Claude-projektben docs/… útvonalon).

1. Olvasd el ebben a sorrendben: docs/handoffs/phase-01-handoff.md, CLAUDE.md (a projektben: repo-root/CLAUDE.md), docs/PROJECT_STATE.md, docs/ARCHITECTURE.md, docs/DECISIONS.md, docs/ROADMAP.md (2. fejezet és P02), docs/KNOWN_ISSUES.md. A többit szükség szerint.
2. Nézd meg, mi létezik már a munkakönyvtárban vagy a repóban. Ha a docs/ mappa vagy a CLAUDE.md hiányzik, hozd létre a projekt dokumentumaiból (a CLAUDE.md a repó gyökerébe kerül).
3. Tedd fel egy üzenetben a handoff 6. fejezetének kérdéseit. Amire nem válaszolok, arra használd az alapértelmezést, és jelöld a DECISIONS.md-ben.
4. Hajtsd végre a handoff 4. fejezetének P02-T01…T13 feladatait a 2. fejezet kötelező szabályai szerint. Csak a P02 hatókörén belül dolgozz (7. fejezet).
5. Ami Unity-t igényel, ahhoz adj nekem pontos, bemásolható parancsokat a tools/ szkriptekkel, és értékeld ki az általam visszaküldött kimenetet (handoff 3.1).
6. A fázis akkor kész, ha a ROADMAP.md P02 mind a 8 befejezési feltétele teljesül, bizonyítékkal.
7. A végén frissítsd a PROJECT_STATE.md, DECISIONS.md és KNOWN_ISSUES.md fájlt, valamint a CLAUDE.md parancstáblázatát; hozd létre a docs/phases/phase-02-foundations-toolchain.md és a docs/handoffs/phase-02-handoff.md fájlt (benne a PHASE 03 indító promptjával); és mentsd a dokumentumokat a projektbe is.
8. Zárásként foglald össze: mi készült el, a befejezési feltételek állapota bizonyítékkal, az új döntések, a fennmaradó kérdések, és a PHASE 03 pontos indítása.
```
