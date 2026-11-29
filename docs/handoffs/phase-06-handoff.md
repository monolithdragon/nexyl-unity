# Átadás: PHASE 06 → PHASE 07

**Kinek szól:** a következő, külön chatben dolgozó AI-nak (és a tulajdonosnak).
**Dátum:** 2026-11-29 · **Előző fázis:** P06 – Inspector C1 (a kódja kész; a 4. befejezési feltétel, a saját játékbeli használat, és a P05 4. feltétele nyitott) · **Következő:** P07 – Inspector C2 és 2. hullám

---

## 0. Kontextus egy bekezdésben
A Nexyl egy egyszemélyes, AI-támogatással fejlesztett, harmadik féltől független Unity-framework. A P06 elkészítette a `com.nexyl.inspector` 0.1.0-t:
- property tree Unity-szerializáción, `IValueSource` / `UnitySerializedSource`;
- prioritásos drawer-lánc izolációval, attribútum-processzorok;
- az 1. hullám 12 attribútuma, helyes Undo, prefab override és multi-edit mellett;
- az NFR-04 költségvetései blokkoló L7-tesztekkel.

A tulajdonos **C architektúrát** választott az 1. hullám hatókörével (`D-059`). A `Nexyl.Inspector.Generator` minden Nexyl-attribútumos típushoz saját `CustomEditor`-t és reflection-mentes elrendezést generál; mellette fallback editor és mező szintű drawer működik (`D-058`). A korábbi chatek tartalma nem érhető el; az igazságforrás a repó `docs/` mappája és a `CLAUDE.md`.

## 1. Kötelező olvasási sorrend
1. Ez a fájl.
2. `CLAUDE.md` (a repó gyökerében; a Claude-projektben a `repo-root/CLAUDE.md` útvonalon)
3. `docs/PROJECT_STATE.md`
4. `docs/phases/phase-06-inspector-c1.md` (különösen 3., 4., 6. és 7. fejezet)
5. `docs/ROADMAP.md`: 2. fejezet, P07 és 3. fejezet
6. `docs/DECISIONS.md`: index, `D-001`, `D-010`, `D-013`, `D-031`, `D-032`, `D-041`, `D-052`, `D-057`…`D-060`, 3. fejezet
7. `docs/KNOWN_ISSUES.md`: `R-06`, `R-17`, `R-18`, `U-01`, `K-15`…`K-25`
8. `docs/ARCHITECTURE.md` (5., 7.1, 8.9, 9. fejezet), `docs/CODING_STANDARDS.md`, `docs/REQUIREMENTS.md` (FR-INS-06…08, NFR-04), `docs/DATA_DICTIONARY.md` 3.11–3.12
9. `Packages/com.nexyl.inspector/Documentation~/index.md` (a felhasználói nézet) és `Spikes/p06-inspector/README.md` (a mechanizmus mérései)

## 2. Kötelező szabályok (a korábbiak mellett, a P06 tanulságaival)
1. A `CLAUDE.md` 5. fejezete és a `CODING_STANDARDS.md` minden szabálya.
2. **Minden kódváltozás után mindkét Sandbox tesztje lefut:** a 6.6 BCL-je nem annotált (K-16), a 7-é igen (K-24). A dotnet zöldje egyiket sem garantálja.
3. **Írási szabály** (FR-INS-05): Unity-szerializált adatot csak `IValueSource`/`SerializedProperty` ír. Metódushívás előtt `Undo.RecordObjects` fut minden célra. Az `InspectorWriteRuleScanTests` kikényszeríti. **Minden új tagforrásra és attribútumra a három L3-ág kötelező:** Undo/Redo, prefab override, multi-edit (az `AttributeWriteRuleTests` mintája).
4. **Forró út:** a frissítés tétlenül 0 bájtot allokál (L7, blokkoló). Reflection a forró úton tilos (K-25): generált kód vagy lefordított delegált kell. `IReadOnlyList`-en index-ciklus.
5. **Teljesítményteszt:** `tools/run-unity-tests.ps1 -Platform EditMode -Category Performance -Graphics` mindkét Sandboxon (K-22). Az NFR-04 költségvetései a P06-tól blokkolók.
6. **Statikus tag** (a `const` kivételével): típusszintű `[NoAutoStaticsCleanup]`; a teszt `TestCaseSource`-a statikus metódus legyen, ne mező (`D-052`).
7. **A generált kód formátuma** (`DATA_DICTIONARY.md` 3.11) verziózott: változáshoz új formátumverzió, L2-snapshot és az egyezőségi L3-teszt (`LayoutEquivalenceTests`) kell. A generált kódban nincs statikus mező.
8. **A drawer-, processzor- és értékforrás-interfész `internal`** a P12-ig (FR-INS-12); stabil szerződésként bővítendő.
9. **A commit a tesztek sikeréhez kötve** (`… && git commit`). Push csak a tulajdonos kérésére. A globális git-konfigurációt ne módosítsd (K-07).

## 3. Aktuális állapot
- **Csomagok:**
  - `com.nexyl.core` 0.2.0, `com.nexyl.serialization` 0.2.0 (változatlan)
  - `com.nexyl.setup` 0.1.0, `com.nexyl.workflow` 0.1.0 (változatlan)
  - `com.nexyl.inspector` **0.1.0** (új)
- **Tagek:** a P05 négy tagje fent van az originen. Új, helyben: `com.nexyl.inspector/v0.1.0`. A P06 commitjai nincsenek pusholva (a tulajdonos kéri).
- **Tesztek:** dotnet 224 + 17; Unity EditMode 106 és PlayMode 6 a 6.6-on és a 7-en; teljesítmény 7. Bizonyítékok: `docs/phases/phase-06-inspector-c1.md` 3. fejezet.
- **Gép:** Windows 11, Unity 6000.6.11f1 és 7000.0.0a22 (a Unity 7 Preview még nem jelent meg, S-42), .NET 10.0.404, Windows PowerShell 5.1. A batchmode-hoz a Unity Hubnak futnia kell (R-23).

## 4. PHASE 07 feladatlista (javaslat; a `ROADMAP.md` P07 alapján)
| # | Feladat | Elfogadás |
|---|---|---|
| P07-T00 | **Indítás:** a 6. fejezet kérdései egy üzenetben; forrásfrissítés (Unity 7 Preview, S-42); a P06 nyitott 4. feltételének és a P05-T09-nek az átvétele | Kérdések feltéve, alapértelmezések a `DECISIONS.md`-ben (`D-061`-től) |
| P07-T01 | **Kifejezésnyelv terve (T4):** nyelvtan, biztonsági korlátok (nincs tetszőleges metódushívás, nincs reflection a felhasználói inputból, `D-012`), hibaüzenetek | Döntés (`D-061`-től); L1 parser-tesztek ≥ 90% lefedettséggel (ROADMAP P07) |
| P07-T02 | **FR-INS-07 kifejezések:** parser és kiértékelő `Pure/`-ban; a `"@..."` feltételek a processzorokban (most NXL2003); generált gyors út, ahol lehet | L1 ≥ 90%; L3 a feltételes attribútumokra; az NXL2003 megszűnik |
| P07-T03 | **FR-INS-06 `MemberSource`:** property-k és nem szerializált tagok olvasása és írása Undóval (`Undo.RecordObjects` → setter, csak editorban), paraméteres metódusok, statikus inspector | Három L3-ág minden új taghoz (ROADMAP P07: „Undo-képes”) |
| P07-T04 | **Beágyazott szerializált osztályok** tagjain a Nexyl-attribútumok (`D-060` 4.) | L3: feltételek a beágyazott objektum tagjain, Undo, prefab, multi-edit |
| P07-T05 | **FR-INS-08, 2. hullám:** TabGroup, ValueDropdown, polimorf típusválasztó, InlineEditor, AssetsOnly/SceneObjectsOnly, MinMaxSlider, PreviewField, ValidateInput | Attribútumonként a három L3-ág |
| P07-T06 | **NFR-04 újramérés** a bővült pipeline-nal (a 200 mezős teszt marad, plusz kifejezéses feltételek) | L7 zöld mindkét verzión |
| P07-T07 | **Saját játék:** a P06 4. és a P05 4. feltételének zárása (telepítés, éles komponens, 2 hét napló, újramérés) | ROADMAP P06 4. és P05 4. feltétel |
| P07-T08 | **Zárás:** dokumentumok, CHANGELOG, verzió (`com.nexyl.inspector` 0.2.0), tag, `phase-07` leírás és handoff | ROADMAP 2. fejezet, „Zárás” |

## 5. A PHASE 07 befejezési feltételei
A `ROADMAP.md` P07 feltételei:
- a kifejezés-parser az L1-ben legalább 90%-ban lefedve;
- a nem szerializált tagok szerkesztése Undo-képes;
- a 2. hullám attribútumai teszteltek.

Ezekhez jön a két nyitott feltétel: **a P06 4.** (a saját játék egy éles komponense Nexyl-attribútumokkal) és **a P05 4.** (legalább 2 hét használat a saját játékban, a fájdalomnapló újramérése a `docs/phases/phase-05-setup-workflow.md` T06 sablonjával).

## 6. A fázis elején egy üzenetben feltenni (egyik sem blokkoló)
| # | Kérdés | Alapértelmezés, ha nincs válasz |
|---|---|---|
| 1 | Mi a saját játékod projektjének útvonala? Telepíthetem-e bele a csomagokat (`file:` hivatkozással vagy push után git URL-lel)? Vezetsz-e fájdalomnaplót? | A P06 4. és a P05 4. feltétele nyitva marad; a Sandbox-demó a helyettesítő |
| 2 | Pusholható-e a P06 (`main` és a `com.nexyl.inspector/v0.1.0` tag)? | A tulajdonos dönt; addig `file:` hivatkozás |
| 3 | A multi-edit szabálya („a feltétel csak akkor igaz, ha minden objektumon igaz”, `D-060` 1.) megfelel-e? | Marad |
| 4 | A kifejezésnyelv mélysége: csak tagok, logikai és összehasonlító operátorok (A), vagy aritmetika és metódushívás is (B)? | A (biztonságosabb, `D-012`) |
| 5 | A 2. hullám nyolc attribútumából melyik kell elsőként a saját játékhoz? | A ROADMAP sorrendje (FR-INS-08) |
| 6 | Megjelent-e a Unity 7 Preview? | A `Sandbox/Unity7` a 7000.0.0a22-n marad |

## 7. A tulajdonos teendői (a P06 4. és a P05 4. feltételéhez)
1. Push a kérésedre: `git push origin main --tags`.
2. A játék `Packages/manifest.json`-jába (push után):
   ```json
   "com.nexyl.core": "https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.core#com.nexyl.core/v0.2.0",
   "com.nexyl.inspector": "https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.inspector#com.nexyl.inspector/v0.1.0",
   "com.nexyl.workflow": "https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.workflow#com.nexyl.workflow/v0.1.0",
   "com.nexyl.setup": "https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.setup#com.nexyl.setup/v0.1.0"
   ```
   Push nélkül a helyi útvonal is működik: `"file:C:/…/Nexyl/Packages/com.nexyl.inspector"`.
3. Egy éles komponensre tegyél Nexyl-attribútumokat (minta: `Sandbox/UnityLatest/Assets/Nexyl.Sandbox/Gameplay/EnemySpawner.cs`, leírás: `Packages/com.nexyl.inspector/Documentation~/index.md`). Ha a típus `partial`, a privát feltételek reflection nélkül futnak.
4. Két hétig vezesd a naplót (`docs/phases/phase-05-setup-workflow.md`, T06 sablon).

## 8. Amit NE csinálj a P07-ben
- Ne kezdj saját szerializálót (C3, P10), publikus drawer API-t (P12), Graph- (P08) vagy Hierarchy-kódot (P11).
- Ne érj el belső Unity API-t reflectionnel, és ne másold az Odin kódját vagy UI-ját (`D-010`, `D-001`).
- A kifejezésnyelv ne adjon tetszőleges kódfuttatást; `Type.GetType` adatból kapott stringgel tilos (`D-012`).
- Ne adj ki nyilvános csomagot (`D-049`), és ne adj hozzá harmadik féltől származó függőséget.
- Ne kapcsold vissza a domain reloadot, és ne némítsd el a UAL-t.
- Ne zárd le a fázist handoff nélkül.

## 9. Ellenőrizendő a P07-ben
`D-060` 1. (a multi-edit szabálya a saját játékban); a NFR-04 a kifejezésekkel (`A-11`); a Unity 7 Preview-n a `Sandbox/Unity7`, a P03 spike-jai és a `Spikes/p06-inspector` (`A-06`, `A-10`, K-23), ha megjelent. Az eredmények a `DECISIONS.md` 3. fejezetébe kerülnek, dátummal.

## 10. A fázis végén kötelező
1. Frissíteni: `PROJECT_STATE.md`, `DECISIONS.md` (új döntések `D-061`-től), `KNOWN_ISSUES.md` (új csapdák `K-26`-tól); a `ROADMAP.md`-t, ha a sorrend változik; a `CLAUDE.md` parancstáblázatát, ha új parancs jön.
2. Létrehozni: `docs/phases/phase-07-inspector-c2.md` (kezdőbarát) és `docs/handoffs/phase-07-handoff.md` (a következő fázis indító promptjával).
3. CHANGELOG, verzióemelés és tag.
4. A módosult dokumentumok listáját átadni a tulajdonosnak a Claude-projektbe való feltöltéshez.

## 11. Bemásolandó indító prompt a PHASE 07 chathez

```text
PHASE 07 – Inspector C2 és 2. hullám (Nexyl) – helyi mód, VS Code

A Nexyl projekt PHASE 07-ét kezdjük. Claude Code-ként a gépemen futsz, a repó gyökerében (monolithdragon/nexyl-unity, main ág). Itt van a CLAUDE.md és a docs/ mappa: ezek az igazságforrások, a korábbi chatek tartalmát nem látod.

1. Olvasd el ebben a sorrendben: docs/handoffs/phase-06-handoff.md, CLAUDE.md, docs/PROJECT_STATE.md, docs/phases/phase-06-inspector-c1.md, docs/ROADMAP.md (2. fejezet, P07 és 3. fejezet), docs/DECISIONS.md (index, D-001, D-010, D-012, D-031, D-032, D-052, D-057…D-060, 3. fejezet), docs/KNOWN_ISSUES.md. A CLAUDE.md és a docs/CODING_STANDARDS.md szabályai kötelezőek.
2. Nézd meg a repó és a környezet tényleges állapotát, csak olvasó parancsokkal: git status, git log és git tag; a telepített Unity-editorok (megjelent-e a Unity 7 Preview); a .NET SDK; fut-e a Unity Hub. Futtasd le a meglévő ellenőrzéseket (dotnet test src/Nexyl.sln; tools/run-unity-tests.ps1 -Platform All a Sandbox/UnityLatest és a Sandbox/Unity7 projekten; a teljesítménytesztek -Category Performance -Graphics kapcsolóval), hogy lásd, a kiindulás zöld-e. Rendszerszintű szoftvert ne telepíts az engedélyem nélkül.
3. Egy üzenetben tedd fel a handoff 6. fejezetének azon kérdéseit, amelyekre a felmérés nem adott választ. Amire nem válaszolok, arra a dokumentált alapértelmezés érvényes; ezt jelöld a DECISIONS.md-ben.
4. Plan mode-ban vagyunk: készíts tervet a P07-T00…T08 feladatokra (sorrend, időkeret, érintett csomagok és assemblyk, futtatandó parancsok, kockázatok, és melyik lépés melyik befejezési feltételt bizonyítja). A T01 a kifejezésnyelv terve legyen, a biztonsági korlátokkal. Várj a jóváhagyásomra.
5. Jóváhagyás után hajtsd végre a feladatokat, szigorúan a P07 hatókörén belül (handoff 8. fejezet). Helyi módban a Unity batchmode-ot te futtatod a tools/ szkriptekkel. Szólj előtte, ha be kell zárnom a Unity Editort.
6. Minden lezárt feladat után készíts egy commitot (Conventional Commits, angolul), csak sikeres tesztek után. Pusholni csak a kérésemre szabad.
7. A fázis akkor kész, ha a ROADMAP.md P07 befejezési feltételei és a handoff 5. fejezete teljesülnek. Mindegyikhez adj bizonyítékot: a parancsot, a kimenetet és az artefakt útvonalát.
8. Zárásként frissítsd a PROJECT_STATE.md, DECISIONS.md és KNOWN_ISSUES.md fájlt, szükség esetén a ROADMAP.md-t és a CLAUDE.md parancstáblázatát; CHANGELOG, verzióemelés és tag. Hozd létre a docs/phases/phase-07-inspector-c2.md és a docs/handoffs/phase-07-handoff.md fájlt, benne a következő fázis indító promptjával. Listázd a módosult dokumentumokat, hogy feltölthessem őket a Claude-projektbe.
9. Végül foglald össze: mi készült el, a befejezési feltételek állapota bizonyítékkal, az új döntések, a nyitott kérdések, és a következő fázis pontos indítása.
```
