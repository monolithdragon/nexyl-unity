# Átadás: PHASE 02 → PHASE 03

**Kinek szól:** a következő, külön chatben dolgozó AI-nak (és a tulajdonosnak).
**Dátum:** 2026-11-28 · **Előző fázis:** P02 – Fejlesztői alapok és toolchain (kész) · **Következő:** P03 – Technikai spike-ok és döntési kapu

---

## 0. Kontextus egy bekezdésben
A Nexyl egy egyszemélyes, AI-támogatással fejlesztett, harmadik féltől független Unity-framework. A P02 felállította a fejlesztői gerincet:
- a `monolithdragon/nexyl-unity` repót (nyilvános, de minden jog fenntartva)
- a `com.nexyl.core` 0.1.0 csomagot: naplózás, diagnosztika, életciklus, stabil hash, útvonal-feloldás
- a `com.nexyl.serialization` 0.1.0 csomagot (generátor-toolchain, hello world)
- a `Sandbox/UnityLatest` projektet (6000.6.11f1)
- a dotnet- és Unity-teszteket, 6 ellenőrző szkriptet és a zöld CI-t

**A P03 a legnagyobb ismeretleneket számolja fel spike-okkal, mielőtt termékkód készül, és döntési kapuval zárul.** A korábbi chatek tartalma nem érhető el; az igazságforrás a repó `docs/` mappája és a `CLAUDE.md`.

## 1. Kötelező olvasási sorrend
1. Ez a fájl.
2. `CLAUDE.md` (a repó gyökerében; a Claude-projektben a `repo-root/CLAUDE.md` útvonalon)
3. `docs/PROJECT_STATE.md`
4. `docs/phases/phase-02-foundations-toolchain.md` (különösen 4., 5., 7. és 8. fejezet)
5. `docs/ROADMAP.md`: 2. fejezet és P03
6. `docs/DECISIONS.md`: index, `D-036`…`D-043`, 3. fejezet
7. `docs/KNOWN_ISSUES.md`: `R-23`…`R-27`, `K-01`…`K-08`, `U-06`…`U-14`
8. `docs/ARCHITECTURE.md` (3., 5., 8.7, 9., 11. fejezet) és `docs/CODING_STANDARDS.md`
9. Szükség szerint: `REQUIREMENTS.md`, `DATA_SOURCES.md` (90 napos frissítési szabály, 8. fejezet), `DATA_DICTIONARY.md`

## 2. Kötelező szabályok (a P01 szabályai mellett, a P02 tanulságaival)
1. A `CLAUDE.md` 5. fejezete, valamint a `CODING_STANDARDS.md` minden szabálya.
2. **Minden új asmdef mellé `csc.rsp`** kerül (`-warnaserror+`, `-nullable:enable`) (`D-042`).
3. **A Unity 6.5+ lifecycle-attribútumai csak `partial` típusban használhatók** (UAC0031, K-06), és a `Compat/` mappába kerülnek.
4. **PowerShell-szkriptek:** az 5.1 és a 7 közös részhalmaza, ASCII-forrás, UTF-8 BOM nélküli kimenet (`D-037`, `CODING_STANDARDS.md` 13.).
5. **Batchmode:** a Unity Hubnak futnia kell (licenckliens, `R-23`), és ugyanazt a projektet nem tarthatja nyitva Editor (a `tools/` szkriptek ezt ellenőrzik).
6. **Spike-kód csak a `Spikes/` mappába** kerülhet, eldobható. Csomag soha nem hivatkozik rá, és a csomagokba nem kerül át spike-kód.
7. **A generátor-DLL-t csak a `tools/build-generators.ps1` írhatja.** A CI `-Verify` lépése blokkoló; DLL-változásnál commitold az új DLL-t.
8. Push csak a tulajdonos kérésére vagy jóváhagyásával. A globális git-konfigurációt ne módosítsd: a privát repóhoz parancsonkénti `-c` beállítás vagy a `GIT_CONFIG_*` környezeti változók kellenek (K-07).

## 3. Aktuális állapot
- **Kód:** `Packages/com.nexyl.core` 0.1.0 (tag: `com.nexyl.core/v0.1.0` → `e6973e3`; azóta csak teszt- és belső változás); `Packages/com.nexyl.serialization` 0.1.0 (tag nélkül).
- **Tesztek:** 89 dotnet (L1/L2), 22 Unity (L3/L4) és 3 teljesítményteszt, mind zöld. CI: `ci-dotnet` zöld a `main` ágon.
- **Gép:**
  - Windows 11, Unity 6000.6.11f1 és 7000.0.0a22 (**6.3 LTS nincs**)
  - .NET 10.0.404, Windows PowerShell 5.1 (pwsh 7 nincs)
  - VS 2026 C++-szal; Unity Personal licenc (MSIX Hub)
- **Nyitott a P02-ből:** a 6.3 LTS-pótlás (`D-036`, `R-24`); az `Assets/` alóli kézi ellenőrzés (`Documentation~/paths.md`); a serialization tag.

### 3.1 Végrehajtási mód
- **Helyi mód (Claude Code a tulajdonos gépén):** az AI maga futtatja a dotnetet, a gitet és a Unity batchmode-ot a `tools/` szkriptekkel (`CLAUDE.md` 8. fejezet). Rendszerszintű szoftvert csak a tulajdonos engedélyével telepíthet; a tulajdonos a telepített eszközöket preferálja.
- **Felhő mód:** a Unity-függő lépésekhez az AI bemásolható parancsokat ad, és a visszakapott `artifacts/` JSON- és XML-kimenetet értékeli ki (`R-22`).

## 4. PHASE 03 feladatlista (`ROADMAP.md` P03)
Spike-onként legfeljebb 1–3 nap. Az eredmény spike-onként 1 oldal a `docs/phases/phase-03-…md`-ben.

| # | Feladat | Elfogadás |
|---|---|---|
| P03-T00 | **6.3 LTS-pótlás:** a tulajdonos engedélyével a Unity 6000.3.x LTS (Windows IL2CPP) telepítése; a `Sandbox/Unity63LTS` (ugyanaz a manifest-minta és `SandboxSetup`); a `verify-clean-import`, a `run-unity-tests -Platform All`, a `build-il2cpp-smoke -Clean` és a `verify-warnings-as-errors` a 6.3-on | Mind zöld a 6.3-on; az életciklus 6.3–6.4-es ága (`AssemblyReloadEvents`) bizonyítottan fut (a `LifecycleCodeReloadTests` a 6.3-on); az `R-24` lezárva, az `A-17` a 6.3-on is igazolva |
| P03-T01 | **Indítás:** a `DATA_SOURCES.md` 90 napnál régebbi gyors forrásainak újraellenőrzése (Unity 7, GTK, Pipeline, Asset Store); a 6. fejezet kérdései egy üzenetben | Frissített források, dátummal |
| P03-T02 | **GTK-spike:** minimális importer és executor a 6.3-on, a 6.6-on (és a Unity 7 Preview-n, ha elérhető); az API-változás mérése; a licenc (`A-07`, `A-18`, `U-09`, `U-13`) | 1 oldal; GTK go/no-go javaslat; a Graph minimum Unity-verziója |
| P03-T03 | **Statikus-állapot spike:** scan egy valós projekten; forráshely (`U-06`); play mode-pillanatkép-diff; `[AutoStaticsCleanup]` és a `partial` csapda (K-01, K-06) | 1 oldal; Reload Doctor go/no-go javaslat |
| P03-T04 | **Hierarchy API spike** (`U-07`) | 1 oldal; backend-javaslat és verzióhatár |
| P03-T05 | **Pipeline-adapter spike:** Version Defines és Define Constraints; `[CliCommand]` (`A-16`, `U-08`) | 1 oldal; az `A-16` igazolva vagy cáfolva |
| P03-T06 | **Unity 7 kompatibilitás:** a P02 Sandbox és a generátor a 7000.x-en (a gépen 7000.0.0a22 van; ha megjelent, a Preview-n) (`A-10`, `U-10`) | 1 oldal; a talált törések listája |
| P03-T07 | **Asset Store-kutatás** (nem kód): UPM-publisher, namespace, fizetős UPM, AI-közzététel (`A-08`, `A-09`, `U-11`) | A `D-008` és a `D-025` lezárási javaslata |
| P03-T08 | **Név- és domainellenőrzés** („Nexyl”, `A-20`, `U-12`) | Eredmény; névváltás szükségessége |
| P03-T09 | **Piaci validáció:** fórumszálak, 20 felhasználási eset, a versenytársak 1–2 csillagos értékelései | 1 oldal |
| P03-T10 | **Fájdalomnapló kiértékelése** (ha a tulajdonos vezette) | Workflow-sorrend javaslat (P05 hatóköre) |
| P03-T11 | **Kapu-memó** a `docs/phases/phase-03-…md`-ben | A ROADMAP P03 mind a 7 befejezési feltétele döntéssel |

## 5. A PHASE 03 befejezési feltételei
Pontosan a `ROADMAP.md` P03 hét feltétele, a T00-val kiegészítve. Ha a Unity 7 Preview késik **[SZOLGÁLTATÓFÜGGŐ]**, a T02, T04 és T06 Unity 7-es része a P04 közben pótolható, és nem blokkolja a kaput (`ROADMAP.md` P03, Függőség).

## 6. A fázis elején egy üzenetben feltenni (egyik sem blokkoló)
| # | Kérdés | Alapértelmezés, ha nincs válasz |
|---|---|---|
| 1 | Telepíthető-e a Unity 6000.3.x LTS a Windows IL2CPP modullal (a Hub felületén vagy a Unity CLI-vel)? | Nem: a T00 elhalasztva, az `R-24` nyitva marad, és a kapu-memó jelzi |
| 2 | Vezetted-e a fájdalomnaplót a saját játékon? Ha igen, hol van? | Nem: a T10 kimarad, a P05 sorrendje a P05 elején dől el |
| 3 | Megjelent-e, illetve telepíthető-e a Unity 7 Preview? | A meglévő 7000.0.0a22-n fut a T06, tájékoztató jelleggel |
| 4 | Van-e Asset Store publisher-fiókod és saját domainod? | Nincs: a T07 és a T08 kutatásként fut, javaslattal |
| 5 | Maradjon-e nyilvános a repó, vagy a számlázás rendezése után legyen újra privát? | Nyilvános marad (`D-043`) |

## 7. Amit NE csinálj a P03-ban
- Ne írj termékkódot a `Packages/` alá. A spike a `Spikes/` alá kerül; csomagváltozás csak hibajavítás lehet, bukó teszttel.
- Ne adj ki nyilvános csomagot, és ne változtass licencet (`D-027` a P04 előtt).
- Ne adj hozzá harmadik féltől származó függőséget egyetlen `package.json`-hoz sem (a GTK Unity Registry-csomag, csak a spike-ban).
- Ne kapcsold vissza a domain reloadot egyik Sandboxban sem.
- Ne telepíts rendszerszintű szoftvert engedély nélkül, és ne módosítsd a globális git-konfigurációt.
- Ne zárd le a fázist handoff nélkül.

## 8. Ellenőrizendő a P03-ban
`A-07`, `A-08`, `A-09`, `A-10`, `A-16`, `A-18`, `A-20`; a 6.3-on az `A-17` és a K-06 (ott a `partial` nem kötelező, mert az attribútum nem fordul); az `R-24`. Az eredmények a `DECISIONS.md` 3. fejezetébe kerülnek, dátummal.

## 9. A fázis végén kötelező
1. Frissíteni: `PROJECT_STATE.md`, `DECISIONS.md` (a kapu döntései, `D-044`-től), `KNOWN_ISSUES.md`; a `ROADMAP.md`-t, ha a fázissorrend változik; a `CLAUDE.md` parancstáblázatát, ha új parancs jön.
2. Létrehozni: `docs/phases/phase-03-spikes-gate.md` (a kapu-memó, kezdőbarát) és `docs/handoffs/phase-03-handoff.md` (a következő fázis indító promptjával).
3. A módosult dokumentumok listáját átadni a tulajdonosnak a Claude-projektbe való feltöltéshez.

## 10. Bemásolandó indító prompt a PHASE 03 chathez

```text
PHASE 03 – Technikai spike-ok és döntési kapu (Nexyl) – helyi mód, VS Code

A Nexyl projekt PHASE 03-át kezdjük. Claude Code-ként a gépemen futsz, a repó gyökerében (monolithdragon/nexyl-unity, main ág). Itt van a CLAUDE.md és a docs/ mappa: ezek az igazságforrások, a korábbi chatek tartalmát nem látod.

1. Olvasd el ebben a sorrendben: docs/handoffs/phase-02-handoff.md, CLAUDE.md, docs/PROJECT_STATE.md, docs/phases/phase-02-foundations-toolchain.md, docs/ROADMAP.md (2. fejezet és P03), docs/DECISIONS.md (index, D-036…D-043, 3. fejezet), docs/KNOWN_ISSUES.md. A CLAUDE.md és a docs/CODING_STANDARDS.md szabályai kötelezőek.
2. Nézd meg a repó és a környezet tényleges állapotát, csak olvasó parancsokkal: git status és git log; a telepített Unity-editorok és modulok; a .NET SDK; fut-e a Unity Hub. Futtasd le a meglévő ellenőrzéseket (dotnet test src/Nexyl.sln, tools/run-unity-tests.ps1 -Platform All), hogy lásd, a kiindulás zöld-e. Rendszerszintű szoftvert ne telepíts az engedélyem nélkül.
3. Egy üzenetben tedd fel a handoff 6. fejezetének azon kérdéseit, amelyekre a felmérés nem adott választ. Amire nem válaszolok, arra a dokumentált alapértelmezés érvényes; ezt jelöld a DECISIONS.md-ben.
4. Plan mode-ban vagyunk: készíts tervet a P03-T00…T11 feladatokra (sorrend, spike-onként időkeret, létrehozandó Spikes/ mappák, futtatandó parancsok, kockázatok, és melyik lépés melyik befejezési feltételt bizonyítja). Várj a jóváhagyásomra.
5. Jóváhagyás után hajtsd végre a feladatokat, szigorúan a P03 hatókörén belül (handoff 7. fejezet). A spike-kód csak a Spikes/ mappába kerülhet. Helyi módban a Unity batchmode-ot te futtatod a tools/ szkriptekkel. Szólj előtte, ha be kell zárnom a Unity Editort.
6. Minden lezárt feladat után készíts egy commitot (Conventional Commits, angolul). Pusholni csak a kérésemre szabad.
7. A fázis akkor kész, ha a ROADMAP.md P03 befejezési feltételei teljesülnek (kapu-memó döntésekkel), és a T00 lefutott vagy indokoltan el van halasztva. Mindegyikhez adj bizonyítékot: a parancsot, a kimenetet és az artefakt útvonalát.
8. Zárásként frissítsd a PROJECT_STATE.md, DECISIONS.md és KNOWN_ISSUES.md fájlt, szükség esetén a ROADMAP.md-t és a CLAUDE.md parancstáblázatát. Hozd létre a docs/phases/phase-03-spikes-gate.md és a docs/handoffs/phase-03-handoff.md fájlt, benne a következő fázis indító promptjával. Listázd a módosult dokumentumokat, hogy feltölthessem őket a Claude-projektbe.
9. Végül foglald össze: a kapu döntései, a spike-ok eredménye, a befejezési feltételek állapota bizonyítékkal, az új döntések, a nyitott kérdések, és a következő fázis pontos indítása.
```
