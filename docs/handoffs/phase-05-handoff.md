# Átadás: PHASE 05 → PHASE 06

**Kinek szól:** a következő, külön chatben dolgozó AI-nak (és a tulajdonosnak).
**Dátum:** 2026-11-28 · **Előző fázis:** P05 – Setup és Workflow alapcsomag (a kódja kész; a 4. befejezési feltétel, a 2 hét saját használat, nyitott) · **Következő:** P06 – Inspector C1

---

## 0. Kontextus egy bekezdésben
A Nexyl egy egyszemélyes, AI-támogatással fejlesztett, harmadik féltől független Unity-framework. A P05 négy dolgot hozott:
- **Unity 7-megfelelés:** a K-09 javítva, típusszintű `[NoAutoStaticsCleanup]` (`D-052`); a minimum 6000.6 (`D-045`); `Sandbox/Unity7` tájékoztató Sandboxként (`D-055`).
- **Parancsréteg:** `INexylCommand`, dry-run alapértelmezés, `nexyl.command-result/1` JSON, batchmode-belépés, opcionális Pipeline-adapter (FR-CORE-06/07, FR-AGT-01).
- **`com.nexyl.setup` 0.1.0:** profilok, dry-run, atomikus alkalmazás mentéssel és rollbackkel (`D-054`).
- **`com.nexyl.workflow` 0.1.0:** konstansgenerálás, bootstrap jelenetes indítás, jelenetváltó; mellette a `SceneReference` a core-ban (`D-056`).

A `com.nexyl.core` és a `com.nexyl.serialization` 0.2.0 lett. A korábbi chatek tartalma nem érhető el; az igazságforrás a repó `docs/` mappája és a `CLAUDE.md`.

## 1. Kötelező olvasási sorrend
1. Ez a fájl.
2. `CLAUDE.md` (a repó gyökerében; a Claude-projektben a `repo-root/CLAUDE.md` útvonalon)
3. `docs/PROJECT_STATE.md`
4. `docs/phases/phase-05-setup-workflow.md` (különösen 3., 4. és 7. fejezet)
5. `docs/ROADMAP.md`: 2. fejezet, P06 és 3. fejezet
6. `docs/DECISIONS.md`: index, `D-001`, `D-010`, `D-013`, `D-022`, `D-031`, `D-052`…`D-056`, 3. fejezet (`A-19`)
7. `docs/KNOWN_ISSUES.md`: `R-06`, `R-17`, `R-18`, `R-30`, `U-01`, `U-04`, `K-12`, `K-15`…`K-20`
8. `docs/ARCHITECTURE.md` (5., 7.1, 8.9, 8.10, 9. fejezet), `docs/CODING_STANDARDS.md`, `docs/REQUIREMENTS.md` (FR-INS-01…05, NFR-04)
9. Szükség szerint: `Packages/com.nexyl.core/Documentation~/commands.md` (a parancsréteg használata)

## 2. Kötelező szabályok (a korábbiak mellett, a P05 tanulságaival)
1. A `CLAUDE.md` 5. fejezete és a `CODING_STANDARDS.md` minden szabálya.
2. **Statikus tag** (a `const` kivételével): típusszintű `[NoAutoStaticsCleanup]`, a `Pure/`-ban `#if UNITY_6000_5_OR_NEWER` mögött. A `StaticsCleanupAttributeScanTests` kikényszeríti.
3. **Minden új funkció parancs is** (`INexylCommand`), ha projektet módosít vagy gépből is hasznos. A projektmódosító parancs `Destructive`, és dry-runban nem ír.
4. **A Unity BCL nem nullable-annotált** (K-16): a dotnet zöldje nem garantálja a Unity-fordítást, ezért minden kódváltozás után futtasd a Unity-teszteket is.
5. **Unity 7:** minden core-változás után `tools/run-unity-tests.ps1 -Project Sandbox/Unity7`. Új Unity API előtt ellenőrizd, hogy a 7-en nem elavult-e (K-15, `R-30`).
6. **Sandbox:** a két Sandbox `Assets/` mappája bájtra azonos (`SandboxParityTests`). Új fájl esetén kézzel írt, közös `.meta` kell, és mindkét manifestet frissíteni kell.
7. Push csak a tulajdonos kérésére. A globális git-konfigurációt ne módosítsd (K-07).

## 3. Aktuális állapot
- **Csomagok:**
  - `com.nexyl.core` 0.2.0
  - `com.nexyl.serialization` 0.2.0
  - `com.nexyl.setup` 0.1.0
  - `com.nexyl.workflow` 0.1.0
- **Tagek:** `com.nexyl.core/v0.2.0`, `com.nexyl.serialization/v0.2.0`, `com.nexyl.setup/v0.1.0`, `com.nexyl.workflow/v0.1.0` (helyben; a pusht a tulajdonos kéri).
- **Tesztek:** a számok és a bizonyítékok a `docs/phases/phase-05-setup-workflow.md` 3. fejezetében.
- **Gép:** Windows 11, Unity 6000.6.11f1 és 7000.0.0a22 (a Unity 7 Preview még nem jelent meg, S-41), .NET 10.0.404, Windows PowerShell 5.1.

## 4. PHASE 06 feladatlista (javaslat; a `ROADMAP.md` P06 alapján)
| # | Feladat | Elfogadás |
|---|---|---|
| P06-T00 | **Indítás:** a 6. fejezet kérdései egy üzenetben; forrásfrissítés (a Unity 7 Preview decemberre várható, S-41); a P05-T09 állapotának átvétele | Kérdések feltéve, alapértelmezések a `DECISIONS.md`-ben |
| P06-T01 | **U-04 spike (2–3 nap, `Spikes/p06-inspector`):** hogyan kap a Nexyl publikus API-val kirajzolást minden objektumhoz (globális fallback `CustomEditor(typeof(Object), true)`, `editorForChildClasses`, `PropertyDrawer` attribútumokra), és ez hogyan viselkedik Odinnal vagy más inspectorral együtt | Döntés `D-057`-tól (`A-19` igazolva vagy cáfolva); a `R-06` frissítve |
| P06-T02 | **`com.nexyl.inspector` váz** (`Nexyl.Inspector` runtime attribútumok `[Conditional("UNITY_EDITOR")]`-dal, `D-013`; `Nexyl.Inspector.Editor`) | 0/0 a 6.6-on és a 7-en |
| P06-T03 | **FR-INS-01, 02:** property tree több objektumra, `IValueSource` és `UnitySerializedSource` | L1 a fa logikájára, L3 a multi-editre |
| P06-T04 | **FR-INS-03:** prioritásos drawer-lánc, attribútum-processzorok, hibás drawer izolációja | L3 izolációs teszt (ROADMAP P06 2. feltétel) |
| P06-T05 | **FR-INS-04:** az 1. hullám 10 attribútuma | Attribútumonként L3: Undo/Redo, prefab override, multi-edit (ROADMAP P06 1. feltétel) |
| P06-T06 | **FR-INS-05 és NFR-04:** írási szabály; teljesítménytesztek (L7 innentől blokkoló): 200 mező első kirajzolása legfeljebb 50 ms, újrarajzolás legfeljebb 5 ms, tétlenül 0 GC | Mérés az `artifacts/perf` alatt (ROADMAP P06 3. feltétel) |
| P06-T07 | **Saját játék:** egy éles komponens Nexyl-attribútumokkal; közben a P05-T09 zárása (2 hét napló és újramérés) | ROADMAP P06 4. feltétel; a P05 4. feltétele |
| P06-T08 | **Zárás:** dokumentumok, CHANGELOG, verzió, tag, `phase-06` leírás és handoff | ROADMAP 2. fejezet, „Zárás” |

## 5. A PHASE 06 befejezési feltételei
A `ROADMAP.md` P06 négy befejezési feltétele, kiegészítve a P05 nyitott 4. feltételével: a saját játékban legalább 2 hét használat, és a fájdalomnapló-tételek újramérése (`docs/phases/phase-05-setup-workflow.md` T06 sablonja).

## 6. A fázis elején egy üzenetben feltenni (egyik sem blokkoló)
| # | Kérdés | Alapértelmezés, ha nincs válasz |
|---|---|---|
| 1 | Mi a saját játékod projektjének útvonala, és telepítetted-e a P05 csomagjait (lásd 7.)? Vezetsz fájdalomnaplót? | A P05-T09 nyitva marad; a napló a P06 alatt indul |
| 2 | A `D-051` alternatívája: maradjon-e a P06 (Inspector), vagy a bevétel miatt a P08–P09 (Graph) jöjjön előbb? | A P06 marad (`D-051`) |
| 3 | Használsz-e Odint vagy más inspector-csomagot a saját játékban? (Az U-04 spike-nak tudnia kell, mivel kell együttélnie.) | Nem; a spike tiszta projekten fut |
| 4 | Megjelent-e a Unity 7 Preview, és telepíthető-e? | A `Sandbox/Unity7` a 7000.0.0a22-n marad |
| 5 | Pusholható-e a P05 (a `main` és a négy tag)? A git URL-es telepítéshez kell | A tulajdonos dönt; addig `file:` hivatkozás a saját játékban |

## 7. A P05-T09 teendői a tulajdonosnak (saját játék, 2 hét)
1. Push a kérésedre: `git push origin main --tags`.
2. A játék `Packages/manifest.json`-jába:
   ```json
   "com.nexyl.core": "https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.core#com.nexyl.core/v0.2.0",
   "com.nexyl.workflow": "https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.workflow#com.nexyl.workflow/v0.1.0",
   "com.nexyl.setup": "https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.setup#com.nexyl.setup/v0.1.0"
   ```
   A repó nyilvános (`D-043`), hitelesítés nem kell. Push nélkül a helyi útvonal is működik: `"file:C:/…/Nexyl/Packages/com.nexyl.core"`.
3. **Tools > Nexyl > Setup > Apply Default Profile...** (a terv megjelenik; csak az **Apply** ír), **Tools > Nexyl > Workflow > Generate Constants...**, **Play From Bootstrap Scene**, **Window > Nexyl > Scene Switcher**.
4. Két hétig vezesd a naplót a `docs/phases/phase-05-setup-workflow.md` T06 sablonjával. A P06 végén a top 3 újramérése dönt az S1-ről és a Workflow következő sorrendjéről.

## 8. Amit NE csinálj a P06-ban
- Ne kezdj saját szerializálót (C3, P10), Graph- (P08) vagy Hierarchy-kódot (P11).
- Ne érj el belső Unity API-t reflectionnel, és ne másold az Odin kódját vagy UI-ját (`D-010`, `D-001`: a modell követése nem kód- vagy dizájnmásolás).
- Ne adj ki nyilvános csomagot (`D-049`), és ne adj hozzá harmadik féltől származó függőséget.
- Ne kapcsold vissza a domain reloadot, és ne némítsd el a UAL-t.
- Ne zárd le a fázist handoff nélkül.

## 9. Ellenőrizendő a P06-ban
`A-19` / `U-04` (spike); `R-06`; a NFR-04 inspector-költségvetése (`A-11`); a Unity 7 Preview-n a `Sandbox/Unity7` és a P03 spike-jai (`A-06`, `A-10`), ha megjelent. Az eredmények a `DECISIONS.md` 3. fejezetébe kerülnek, dátummal.

## 10. A fázis végén kötelező
1. Frissíteni: `PROJECT_STATE.md`, `DECISIONS.md` (új döntések `D-057`-től), `KNOWN_ISSUES.md`; a `ROADMAP.md`-t, ha a sorrend változik; a `CLAUDE.md` parancstáblázatát, ha új parancs jön.
2. Létrehozni: `docs/phases/phase-06-inspector-c1.md` (kezdőbarát) és `docs/handoffs/phase-06-handoff.md` (a következő fázis indító promptjával).
3. CHANGELOG, verzióemelés és tag.
4. A módosult dokumentumok listáját átadni a tulajdonosnak a Claude-projektbe való feltöltéshez.

## 11. Bemásolandó indító prompt a PHASE 06 chathez

```text
PHASE 06 – Inspector C1 (Nexyl) – helyi mód, VS Code

A Nexyl projekt PHASE 06-át kezdjük. Claude Code-ként a gépemen futsz, a repó gyökerében (monolithdragon/nexyl-unity, main ág). Itt van a CLAUDE.md és a docs/ mappa: ezek az igazságforrások, a korábbi chatek tartalmát nem látod.

1. Olvasd el ebben a sorrendben: docs/handoffs/phase-05-handoff.md, CLAUDE.md, docs/PROJECT_STATE.md, docs/phases/phase-05-setup-workflow.md, docs/ROADMAP.md (2. fejezet, P06 és 3. fejezet), docs/DECISIONS.md (index, D-001, D-010, D-013, D-022, D-031, D-052…D-056, 3. fejezet), docs/KNOWN_ISSUES.md. A CLAUDE.md és a docs/CODING_STANDARDS.md szabályai kötelezőek.
2. Nézd meg a repó és a környezet tényleges állapotát, csak olvasó parancsokkal: git status, git log és git tag; a telepített Unity-editorok (megjelent-e a Unity 7 Preview); a .NET SDK; fut-e a Unity Hub. Futtasd le a meglévő ellenőrzéseket (dotnet test src/Nexyl.sln; tools/run-unity-tests.ps1 -Platform All a Sandbox/UnityLatest és a Sandbox/Unity7 projekten), hogy lásd, a kiindulás zöld-e. Rendszerszintű szoftvert ne telepíts az engedélyem nélkül.
3. Egy üzenetben tedd fel a handoff 6. fejezetének azon kérdéseit, amelyekre a felmérés nem adott választ. Amire nem válaszolok, arra a dokumentált alapértelmezés érvényes; ezt jelöld a DECISIONS.md-ben.
4. Plan mode-ban vagyunk: készíts tervet a P06-T00…T08 feladatokra (sorrend, időkeret, érintett csomagok és assemblyk, futtatandó parancsok, kockázatok, és melyik lépés melyik befejezési feltételt bizonyítja). A T01 az U-04 spike legyen, időkorláttal, a Spikes/ alatt. Várj a jóváhagyásomra.
5. Jóváhagyás után hajtsd végre a feladatokat, szigorúan a P06 hatókörén belül (handoff 8. fejezet). Helyi módban a Unity batchmode-ot te futtatod a tools/ szkriptekkel. Szólj előtte, ha be kell zárnom a Unity Editort.
6. Minden lezárt feladat után készíts egy commitot (Conventional Commits, angolul). Pusholni csak a kérésemre szabad.
7. A fázis akkor kész, ha a ROADMAP.md P06 befejezési feltételei és a handoff 5. fejezete teljesülnek. Mindegyikhez adj bizonyítékot: a parancsot, a kimenetet és az artefakt útvonalát.
8. Zárásként frissítsd a PROJECT_STATE.md, DECISIONS.md és KNOWN_ISSUES.md fájlt, szükség esetén a ROADMAP.md-t és a CLAUDE.md parancstáblázatát; CHANGELOG, verzióemelés és tag. Hozd létre a docs/phases/phase-06-inspector-c1.md és a docs/handoffs/phase-06-handoff.md fájlt, benne a következő fázis indító promptjával. Listázd a módosult dokumentumokat, hogy feltölthessem őket a Claude-projektbe.
9. Végül foglald össze: mi készült el, a befejezési feltételek állapota bizonyítékkal, az új döntések, a nyitott kérdések, és a következő fázis pontos indítása.
```
