# Átadás: PHASE 03 → PHASE 05

**Kinek szól:** a következő, külön chatben dolgozó AI-nak (és a tulajdonosnak).
**Dátum:** 2026-11-28 · **Előző fázis:** P03 – Technikai spike-ok és döntési kapu (kész) · **Következő:** P05 – Setup és Workflow alapcsomag (**a P04 kimarad**, `D-046`)

---

## 0. Kontextus egy bekezdésben
A Nexyl egy egyszemélyes, AI-támogatással fejlesztett, harmadik féltől független Unity-framework.
- **P02:** felállt a fejlesztői gerinc (`com.nexyl.core` 0.1.0, `com.nexyl.serialization` 0.1.0, `Sandbox/UnityLatest` 6000.6.11f1, zöld CI).
- **P03:** öt kódspike és három kutatás után a kapu nyolc döntést hozott.
  - Minimum Unity **6000.6** (`D-045`).
  - A **Reload Doctor no-go**: a Unity 6.5+ UAL-analyzerei és `[AutoStaticsCleanup]`-ja lefedik a fő funkciót (`D-046`).
  - A **GTK go**: az importer és a 0-allokációs executor a 6.6-on és a 7-en is fut (`D-047`).
  - A „Nexyl” csak belső név (`D-048`). Az első nyilvános kiadás a P09 fizetős terméke (`D-049`), a dialógusgráf modullal (`D-050`).
  - A sorrend P05 → P06 → … (`D-051`).
  - A Nexylnek a Unity 7-en a saját statikus tagjait UAL-kompatibilissé kell tennie (`D-052`, K-09).

A korábbi chatek tartalma nem érhető el; az igazságforrás a repó `docs/` mappája és a `CLAUDE.md`.

## 1. Kötelező olvasási sorrend
1. Ez a fájl.
2. `CLAUDE.md` (a repó gyökerében; a Claude-projektben a `repo-root/CLAUDE.md` útvonalon)
3. `docs/PROJECT_STATE.md`
4. `docs/phases/phase-03-spikes-gate.md` (különösen 3., 5.6, 7. és 8. fejezet)
5. `docs/ROADMAP.md`: 2. fejezet és P05
6. `docs/DECISIONS.md`: index, `D-044`…`D-052`, 3. fejezet
7. `docs/KNOWN_ISSUES.md`: `K-09`…`K-14`, `R-28`, `R-29`, `U-01`, `U-05`
8. `docs/ARCHITECTURE.md` (3., 5., 8.1–8.7, 9. fejezet), `docs/CODING_STANDARDS.md`, `docs/REQUIREMENTS.md` (FR-CORE-06…08, FR-SET-*, FR-WF-*, FR-AGT-01)
9. Szükség szerint: `Spikes/p03-unity7/README.md`, `Spikes/p03-pipeline/README.md` (a parancsréteg és a Pipeline-adapter mintája)

## 2. Kötelező szabályok (a korábbiak mellett, a P03 tanulságaival)
1. A `CLAUDE.md` 5. fejezete és a `CODING_STANDARDS.md` minden szabálya.
2. **Minimum Unity 6000.6** (`D-045`). 6.3-as ágat ne írj. A `"unity"` mező a `package.json`-okban a P05 0. lépésében `6000.6` lesz.
3. **Minden új statikus tag** `[NoAutoStaticsCleanup]` jelölést kap (a `Pure/`-ban `#if UNITY_6000_5_OR_NEWER` mögött), és regisztrált resetet a `NexylLifecycle`-ban (`D-052`). Ne kapcsold ki a UAL-t `-nowarn`-nal.
4. **EntityId-alapú API** (`GetEntityId()`, `hierarchyWindowItemByEntityIdOnGUI`); az `int`-es változatok a 6.6-on hibaszintű obsolete-ok (K-12).
5. **Opcionális integráció** (Pipeline): a `Spikes/p03-pipeline` mintája. `versionDefines` a csomagra (minimum `1.0.0`), `defineConstraints`, és hivatkozás csak a `Unity.Pipeline.Attributes`-ra (`A-16`, `D-009`).
6. **Batchmode:** fusson a Unity Hub (`R-23`), és ugyanazt a projektet ne tartsa nyitva Editor. Windows PowerShell 5.1: üres stringet ne adj át paraméterként (a gate-memó 7.6).
7. Spike-kód csak a `Spikes/` alá kerülhet. A P03 spike-jai referenciák, nem másolandó kódok.
8. Push csak a tulajdonos kérésére. A globális git-konfigurációt ne módosítsd (K-07).

## 3. Aktuális állapot
- **Kód:** változatlan a P02 óta (`com.nexyl.core` 0.1.0, tag: `com.nexyl.core/v0.1.0`; `com.nexyl.serialization` 0.1.0, tag nélkül). A P03 csak `Spikes/` és `docs/` változást hozott.
- **Tesztek:** 89 dotnet és 22 Unity zöld a 6.6-on (P03 eleje). A **Unity 7-en a `Nexyl.Core` nem fordul** (K-09).
- **Gép:** Windows 11, Unity 6000.6.11f1 és 7000.0.0a22 (6.3 nincs és nem kell), .NET 10.0.404, Windows PowerShell 5.1, VS 2026.
- **Privát jegyzet:** `docs/private/p03-market-notes.md` (gitignore-olt; a tulajdonos feltölti a Claude-projektbe).

## 4. PHASE 05 feladatlista (`ROADMAP.md` P05)
| # | Feladat | Elfogadás |
|---|---|---|
| P05-T00 | **Indítás:** a `D-045`…`D-052` tulajdonosi átnézése (ha eltér, új döntés); forrásfrissítés, ha a Unity 7 Preview megjelent; a 6. fejezet kérdései egy üzenetben | Kérdések feltéve, alapértelmezések a `DECISIONS.md`-ben |
| P05-T01 | **K-09 javítása (`D-052`):** előbb bukó bizonyíték (a `Spikes/p03-unity7/run-spike.ps1` 1. futása vagy egy `Sandbox/Unity7` import), utána `[NoAutoStaticsCleanup]` a `NexylLog`, `NexylLifecycle`, `RotatingFileLogSink` statikus tagjain; dotnet-teszt a feltételes fordításra | A Unity 7-en a `Nexyl.Core` 0/0-val fordul; a 6.6 és a dotnet zöld |
| P05-T02 | **`Sandbox/Unity7`** (tájékoztató): a Rider-csomag frissítése vagy eltávolítása (K-10); a `SandboxSettingsTests` verziófüggővé tétele (K-11); a `tools/` szkriptek futtatása rajta | `verify-clean-import`, `run-unity-tests -Platform All` és `build-il2cpp-smoke` eredménye a 7-en, dokumentálva |
| P05-T03 | **Minimum 6000.6:** `"unity": "6000.6"` minden `package.json`-ban; a 6.3–6.4-es `AssemblyReloadEvents`-ág eltávolítása a `LifecycleHooks`-ból (teszttel); CHANGELOG | 0 hiba és 0 figyelmeztetés; a lifecycle-tesztek zöldek |
| P05-T04 | **FR-CORE-06 parancsréteg** (azonosító, argumentumok, dry-run, eredmény, JSON; `nexyl.<csoport>.<ige>`) és **FR-AGT-01** | L1 a `Pure/`-ban, L3 az editorban; a `D-019` dry-run alapértelmezés |
| P05-T05 | **FR-CORE-07 Pipeline-adapter** levél-assemblyben (`D-009`, a `Spikes/p03-pipeline` mintája) | A csomaggal és nélküle is 0/0; a `CommandRegistry` megtalálja a Nexyl-parancsokat |
| P05-T06 | **Fájdalomnapló vagy top 3 időrabló** (U-01) → a Workflow-sorrend | Rangsor a `docs/phases/phase-05-…md`-ben |
| P05-T07 | **FR-SET-01…03 és 05**, FR-SET-04 csak belső buildben (`D-029`); a `U-05` (profilformátum) lezárása | A ROADMAP P05 1. és 2. befejezési feltétele |
| P05-T08 | **FR-CORE-08 `SceneReference`**, **FR-WF-01…03** a T06 sorrendjében | A ROADMAP P05 3. befejezési feltétele |
| P05-T09 | **Dogfooding:** a saját játékban legalább 2 hétig, a tételek újramérése | A ROADMAP P05 4. befejezési feltétele (naptári idő, akár a P06 alatt) |
| P05-T10 | **Zárás:** dokumentumok, CHANGELOG, verzióemelés, tag, `phase-05` leírás és handoff | ROADMAP 2. fejezet, „Zárás” |

## 5. A PHASE 05 befejezési feltételei
A `ROADMAP.md` P05 négy befejezési feltétele, kiegészítve a 0. lépéssel (T01–T03: Unity 7-megfelelés és minimum 6000.6) és a parancsréteggel (T04–T05). A 4. feltétel (2 hét saját használat) naptári idő; ha a P06 közben teljesül, a P05 kódja addig is lezárható, és a feltétel a P06 handoffjában zárul.

## 6. A fázis elején egy üzenetben feltenni (egyik sem blokkoló)
| # | Kérdés | Alapértelmezés, ha nincs válasz |
|---|---|---|
| 1 | Elfogadod a P03 kapu döntéseit, különösen a `D-045` (minimum 6000.6), a `D-046` (Reload Doctor no-go) és a `D-051` (sorrend; alternatíva: a Graph előre) pontot? | A „Javasolt” döntések érvényesek (`D-024`) |
| 2 | Mi a saját játékod 3 legnagyobb editor-időrablója (U-01)? Vezetsz-e fájdalomnaplót? | A P05-T06 két hét naplóval indul; addig a ROADMAP FR-WF-01…03 sorrendje él |
| 3 | A Setup-profil formátuma: ScriptableObject vagy JSON (`U-05`)? | ScriptableObject (Unity-natív, Undo és Inspector) **[FELTÉTELEZÉS]** |
| 4 | Megjelent-e, illetve telepíthető-e a Unity 7 Preview? | A T02 a 7000.0.0a22-n fut, tájékoztató jelleggel |
| 5 | Tagelhető-e a `com.nexyl.serialization/v0.1.0` (P02-ből nyitott)? | Nem: a P05 végén, a core-ral együtt |

## 7. Amit NE csinálj a P05-ben
- Ne kezdj Reload Doctor-, Graph- vagy Inspector-kódot (P06, P08 hatókör).
- Ne adj ki nyilvános csomagot (`D-049`), és ne változtass licencet (`D-027`).
- Ne adj hozzá harmadik féltől származó függőséget egyetlen `package.json`-hoz sem. A Pipeline is csak opcionális, Version Defines-szal.
- Ne kapcsold vissza a domain reloadot egyik Sandboxban sem, és ne némítsd el a UAL-t.
- Ne telepíts rendszerszintű szoftvert engedély nélkül, és ne módosítsd a globális git-konfigurációt.
- Ne zárd le a fázist handoff nélkül.

## 8. Ellenőrizendő a P05-ben
`D-052` (az attribútum helye: típus vagy tag, **[ELLENŐRIZENDŐ: P05]**); K-10, K-11 a `Sandbox/Unity7`-en; `A-10` a Unity 7 Preview-n (ha megjelent); `U-01`, `U-05`. Az eredmények a `DECISIONS.md` 3. fejezetébe kerülnek, dátummal.

## 9. A fázis végén kötelező
1. Frissíteni: `PROJECT_STATE.md`, `DECISIONS.md` (új döntések `D-053`-tól), `KNOWN_ISSUES.md`; a `ROADMAP.md`-t, ha a sorrend változik; a `CLAUDE.md` parancstáblázatát, ha új parancs jön.
2. Létrehozni: `docs/phases/phase-05-setup-workflow.md` (kezdőbarát) és `docs/handoffs/phase-05-handoff.md` (a következő fázis indító promptjával).
3. CHANGELOG, verzióemelés és tag (a ROADMAP 2. fejezet, „Zárás” 4. pont).
4. A módosult dokumentumok listáját átadni a tulajdonosnak a Claude-projektbe való feltöltéshez.

## 10. Bemásolandó indító prompt a PHASE 05 chathez

```text
PHASE 05 – Setup és Workflow alapcsomag (Nexyl) – helyi mód, VS Code

A Nexyl projekt PHASE 05-ét kezdjük (a P04 a P03 kapu döntése szerint kimarad, D-046). Claude Code-ként a gépemen futsz, a repó gyökerében (monolithdragon/nexyl-unity, main ág). Itt van a CLAUDE.md és a docs/ mappa: ezek az igazságforrások, a korábbi chatek tartalmát nem látod.

1. Olvasd el ebben a sorrendben: docs/handoffs/phase-03-handoff.md, CLAUDE.md, docs/PROJECT_STATE.md, docs/phases/phase-03-spikes-gate.md, docs/ROADMAP.md (2. fejezet és P05), docs/DECISIONS.md (index, D-044…D-052, 3. fejezet), docs/KNOWN_ISSUES.md. A CLAUDE.md és a docs/CODING_STANDARDS.md szabályai kötelezőek.
2. Nézd meg a repó és a környezet tényleges állapotát, csak olvasó parancsokkal: git status és git log; a telepített Unity-editorok (megjelent-e a Unity 7 Preview); a .NET SDK; fut-e a Unity Hub. Futtasd le a meglévő ellenőrzéseket (dotnet test src/Nexyl.sln, tools/run-unity-tests.ps1 -Platform All), hogy lásd, a kiindulás zöld-e. Rendszerszintű szoftvert ne telepíts az engedélyem nélkül.
3. Egy üzenetben tedd fel a handoff 6. fejezetének azon kérdéseit, amelyekre a felmérés nem adott választ. Amire nem válaszolok, arra a dokumentált alapértelmezés érvényes; ezt jelöld a DECISIONS.md-ben.
4. Plan mode-ban vagyunk: készíts tervet a P05-T00…T10 feladatokra (sorrend, időkeret, érintett csomagok és assemblyk, futtatandó parancsok, kockázatok, és melyik lépés melyik befejezési feltételt bizonyítja). A T01 (K-09, D-052) bukó teszttel kezdődjön. Várj a jóváhagyásomra.
5. Jóváhagyás után hajtsd végre a feladatokat, szigorúan a P05 hatókörén belül (handoff 7. fejezet). Helyi módban a Unity batchmode-ot te futtatod a tools/ szkriptekkel. Szólj előtte, ha be kell zárnom a Unity Editort.
6. Minden lezárt feladat után készíts egy commitot (Conventional Commits, angolul). Pusholni csak a kérésemre szabad.
7. A fázis akkor kész, ha a ROADMAP.md P05 befejezési feltételei és a handoff 5. fejezete teljesülnek (a 2 hetes saját használat lehet nyitott, ha dokumentálva van). Mindegyikhez adj bizonyítékot: a parancsot, a kimenetet és az artefakt útvonalát.
8. Zárásként frissítsd a PROJECT_STATE.md, DECISIONS.md és KNOWN_ISSUES.md fájlt, szükség esetén a ROADMAP.md-t és a CLAUDE.md parancstáblázatát; CHANGELOG, verzióemelés és tag. Hozd létre a docs/phases/phase-05-setup-workflow.md és a docs/handoffs/phase-05-handoff.md fájlt, benne a következő fázis indító promptjával. Listázd a módosult dokumentumokat, hogy feltölthessem őket a Claude-projektbe.
9. Végül foglald össze: mi készült el, a befejezési feltételek állapota bizonyítékkal, az új döntések, a nyitott kérdések, és a következő fázis pontos indítása.
```
