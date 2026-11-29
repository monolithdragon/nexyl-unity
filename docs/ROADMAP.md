# Nexyl – Roadmap

Állapot: P06 zárás, 2026-11-29 (bizonyítékok: `docs/phases/phase-06-inspector-c1.md`; a P06 4. és a P05 4. befejezési feltétele nyitott, a saját játék útvonala nem ismert). A becslések 1 FTE-re vonatkoznak **[FELTÉTELEZÉS]** `A-01`; részmunkaidőnél arányosan nőnek. Jelölések: lásd `PROJECT_STATE.md`.

## 1. Áttekintés

| Fázis | Név | Cél röviden | Becslés | Függ | Kimenet |
|---|---|---|---|---|---|
| P01 | Követelmények és architektúra | Tartós terv, amelyből bármelyik chat folytatni tudja | – | – | `docs/` ✅ |
| P02 | Fejlesztői alapok és toolchain | Repo, Sandbox, Core-primitívek, generátor-toolchain, tesztek, CI | 1–2 hét | P01 | Zöld CI, működő generátor-váz ✅ |
| P03 | Technikai spike-ok és döntési kapu | A legnagyobb ismeretlenek felszámolása | 1–2 hét munka (+ várakozás a Unity 7 Preview-ra) | P02 | Kapu-memó, döntések ✅ |
| P04 | ~~Reload Doctor MVP és első nyilvános kiadás~~ | **Kimarad** (P03 kapu: no-go, `D-046`) | – | – | – |
| P05 | Setup és Workflow alapcsomag | A saját játékfejlesztés első mérhető gyorsítása; előtte a Unity 7-megfelelés (`D-052`) és a minimum 6000.6 (`D-045`) | 3–4 hét (a parancsréteggel együtt) | P02, P03 | Belső 0.x kiadás ✅ (a 2 hetes saját használat nyitott) |
| P06 | Inspector C1 | Property tree, Unity-forrás, drawer-lánc, 1. hullám (C architektúra, `D-059`) | 3–5 hét | P02 | Belső 0.x kiadás ✅ (a saját játékbeli használat nyitott) |
| P07 | Inspector C2 és 2. hullám | Property-k, metódusok, kifejezések, 2. hullám attribútumai | 3–4 hét | P06 | Belső 0.x kiadás |
| P08 | Graph Runtime MVP | GTK-gráf → runtime executor → debug | 5–8 hét | P03 (GTK go), P02 | Előzetes kiadás |
| P09 | Első vertikális modul és kereskedelmi kiadás | Fizetős termék az Asset Store-on; **az első nyilvános kiadás** (`D-049`) | 4–6 hét | P08 | Kereskedelmi 1.0 |
| P10 | Nexyl Serialization (C3) | Saját szerializáló generátorral, migrációkkal | 6–10 hét | P07 | Belső 0.x kiadás |
| P11 | Hierarchy modul | Adatvezérelt dekorátorok két backenddel | 2–3 hét | P02, P03 | Belső vagy nyilvános kiadás |
| P12 | Inspector C4, publikus drawer API, Projekt-validátor | Az inspector teljessé tétele és nyilvános API-ja | 4–6 hét | P10 | 1.0-s inspector |

```mermaid
flowchart LR
  P01 --> P02 --> P03
  P03 --> P05
  P02 --> P06 --> P07 --> P10 --> P12
  P03 -->|GTK: go| P08 --> P09
  P03 --> P11
  P05 -.kapacitás.-> P06
  P07 -.kapacitás.-> P08
  P09 -.kapacitás.-> P10
  P10 -.kapacitás.-> P11
```
A folytonos nyíl technikai függőség, a szaggatott csak a kapacitás miatti sorrend. A P03 kapu (`D-051`) a sorrendet megtartotta, a P04 kimaradt (`D-046`). Alternatíva: bevétel-elsőbbségnél a P08–P09 a P05 után jön.

### 1.1 Indikatív naptár (1 FTE, indulás 2026-12-01) **[FELTÉTELEZÉS]**
| Fázis | Időszak |
|---|---|
| P02 | 2026-12-01 – 12-12 |
| P03 | ✅ 2026-11-28 (a vártnál korábban zárult) |
| P04 | kimarad (`D-046`) |
| P05 | ✅ kód: 2026-11-28; a 2 hetes saját használat a P06 alatt |
| P06 | ✅ kód: 2026-11-29; a saját játékbeli használat a P07 alatt |
| P07 | 2027-02-15 – 03-12 |
| P08 | 2027-03-15 – 05-07 |
| P09 | 2027-05-10 – 06-18 |
| P10 | 2027-06-21 – 08-27 |
| P11 | 2027-08-30 – 09-17 |
| P12 | 2027-09-20 – 10-29 |

A minimum a P03 kapu óta 6000.6 (`D-045`, felváltja a `D-005`-öt). A 6.7 LTS megjelenése után, legkésőbb a P08 elején a minimumot felül kell vizsgálni.

## 2. Minden fázisra érvényes szabályok

**Indítás:**
1. A `docs/handoffs/` legutóbbi átadásának elolvasása, utána a `PROJECT_STATE.md`.
2. A gyorsan változó források (Unity 7, GTK, Pipeline, Asset Store) újraellenőrzése, ha 90 napnál régebbiek (`DATA_SOURCES.md` 8. fejezet).
3. A nem blokkoló kérdések feltétele; ha nincs válasz, az alapértelmezések érvényesek.

**Zárás (Definition of Done a fázisra):**
1. Minden elfogadási feltétel teljesül, és bizonyítékkal alá van támasztva (tesztkimenet, mérés, képernyőkép vagy fájl).
2. Frissítve: `PROJECT_STATE.md`, `DECISIONS.md` (új vagy módosított döntések), `KNOWN_ISSUES.md`, `ROADMAP.md` (ha a terv változott).
3. Létrejön a `docs/phases/phase-NN-<név>.md` (kezdőbarát leírás) és a `docs/handoffs/phase-NN-handoff.md`.
4. Ha a fázis kódot szállít: CHANGELOG, verzióemelés és tag.

---

## P01 – Követelmények és architektúra ✅
- **Cél:** olyan tartós tervezési alap, amelyből egy új chat a korábbi beszélgetés ismerete nélkül folytatni tudja a munkát.
- **Határ:** nincs kód.
- **Befejezési feltétel:** a 10 dokumentum elkészült (`PROJECT_STATE.md` 5. fejezet), minden bizonytalanság jelölve van, és a tulajdonos átnézte a javasolt döntéseket (ennek hiányában `D-024` érvényes).

## P02 – Fejlesztői alapok és toolchain ✅
> **Lezárva 2026-11-28.** Bizonyítékok: `docs/phases/phase-02-foundations-toolchain.md`. A tulajdonos döntése szerint (`D-036`) a Sandbox a `Sandbox/UnityLatest` (6000.6.11f1). A 6.3 LTS-re vonatkozó ellenőrzések (1., 3., 5., 6. feltétel a 6.3-on) a P03 0. lépésébe kerültek.

- **Cél:** működő, tesztelt fejlesztői gerinc, amelyre minden további csomag ráépülhet.
- **Benne:**
  - Git-repo: `.gitignore` (Unity és dotnet), `.gitattributes`, `.editorconfig`, `global.json`, README, ideiglenes LICENSE (minden jog fenntartva, `D-027`).
  - A `Packages/com.nexyl.core` teljes váza és a `Packages/com.nexyl.serialization` váza (csak a generátor-próbához).
  - `Sandbox/Unity63LTS` projekt: helyi `file:` hivatkozások, Enter Play Mode Options domain reload nélkül, .NET Standard 2.1.
  - Core-primitívek: FR-CORE-01 (naplózás), FR-CORE-02 (diagnosztika), FR-CORE-03 (életciklus), FR-CORE-04 (stabil hash), FR-CORE-05 (útvonal-feloldás).
  - Generátor-toolchain: „hello world” source generator (netstandard2.0, Roslyn 4.3), build-szkript, DLL és `.meta` a csomagban, hatókör-teszt, IL2CPP build.
  - Tesztinfra: `src/Nexyl.Pure` és `src/tests` (L1, L2), UTF EditMode- és PlayMode-assemblyk (L3, L4), `tools/run-unity-tests`.
  - CI: `ci-dotnet` (L0–L2).
  - `docs/CODING_STANDARDS.md` (elnevezés, láthatóság, nullable, allokációs szabályok, tiltott API-k).
  - Teljesítmény-referenciamérés (`A-11`): a gép specifikációja és egy üres Sandbox alapideje.
- **Nincs benne:** parancsréteg (P04), bármely termék vagy modul funkciója, Unity-tesztek a CI-ban (`D-026` A opció), a 6.6 és Unity 7 Sandbox (P03).
- **Függőség:** P01.
- **Befejezési feltételek:**
  1. Friss klón → a Sandbox megnyitása → 0 hiba és 0 figyelmeztetés a konzolon. Eredetileg a `Sandbox/Unity63LTS` a 6.3 LTS-ben; a P02-ben a `Sandbox/UnityLatest` a 6000.6.11f1-en (`D-036`), a 6.3 a P03-ban.
  2. A `dotnet test` zöld lokálisan és a CI-ban (L1, L2).
  3. Az UTF EditMode- és PlayMode-tesztek zöldek lokálisan, egy paranccsal futtathatók; az eredmény XML-ben az `artifacts/` mappában.
  4. A generátor egyetlen paranccsal épül. A generált kód **csak** a `Nexyl.Serialization`-re hivatkozó assemblyben jelenik meg (pozitív és negatív teszt).
  5. A Sandbox IL2CPP buildje lefut, és a buildben a generált kód működik (smoke teszt).
  6. FR-CORE-03: két egymást követő play mode-belépés után nincs maradék állapot (teszt).
  7. Egy `Pure/` fájlba szándékosan tett Unity-hivatkozás elbuktatja a dotnet buildet (negatív próba, utána visszaállítva).
  8. Az `A-14`, `A-15`, `A-17` igazolva vagy cáfolva, és a `DECISIONS.md` frissítve.
- **Kockázatok:** `R-15` (generátor-debug), `R-10` (licenc), `R-14` (AI-konzisztencia).
- **Becslés:** 1–2 hét.

## P03 – Technikai spike-ok és döntési kapu ✅
> **Lezárva 2026-11-28.** Kapu-memó és bizonyítékok: `docs/phases/phase-03-spikes-gate.md`. A T00 (6.3 LTS) a tulajdonos döntése szerint elmaradt (`D-044`), és a `D-045`-tel tárgytalan. Döntések: `D-045`…`D-052`.

- **Cél:** a legnagyobb ismeretlenek felszámolása, mielőtt termékkódba fektetünk.
- **Benne (spike-onként legfeljebb 1–3 nap, eldobható kód a `Spikes/` mappában):**
  0. **6.3 LTS-pótlás (`D-036`, `R-24`):**
     - a Unity 6000.3.x LTS (Windows IL2CPP modullal) telepítése a tulajdonos engedélyével
     - a `Sandbox/Unity63LTS` létrehozása; a `tools/verify-clean-import.ps1`, a `run-unity-tests.ps1`, a `build-il2cpp-smoke.ps1` és a `verify-warnings-as-errors.ps1` futtatása a 6.3-on
     - a 6.3–6.4-es életciklus-ág (`AssemblyReloadEvents`) igazolása
  1. **GTK-spike:** minimális importer és executor 6.3 LTS-en, 6.6-on (vagy 6.7-en) és a Unity 7 Preview-n; az API-változás mérése; licenc ellenőrzése (`A-07`, `A-18`, `U-09`).
  2. **Statikus-állapot spike:** scan egy valós projekten; forráshely-meghatározás (`U-06`); a play mode pillanatkép-diff ötlet kipróbálása; az `[AutoStaticsCleanup]` csapda (K-01).
  3. **Hierarchy API spike:** melyik verziótól stabil az új API; működik-e a régi callback a Unity 7 Preview-n (`U-07`).
  4. **Pipeline-adapter spike:** feltételes fordítás Version Defines-szal; a `[CliCommand]` regisztráció (`A-16`, `U-08`).
  5. **Unity 7 Preview kompatibilitás:** a P02 Sandbox és generátor a Preview-n (`A-10`).
  6. **Asset Store-kutatás (nem kód):** UPM-publisher regisztráció feltételei, namespace, fizetős UPM, AI-közzététel (`A-08`, `A-09`, `D-008`, `D-025`).
  7. **Név- és domainellenőrzés:** „Nexyl” védjegy- és domain-elérhetőség (`A-20`).
  8. **Piaci validáció:** a GTK- és static-cleanup fórumszálak végigolvasása; 20 konkrét felhasználási eset; a versenytársak 1–2 csillagos értékeléseinek elemzése.
  9. **Fájdalomnapló kiértékelése** (a P02 alatt gyűjtve).
- **Nincs benne:** termékkód, nyilvános kiadás.
- **Függőség:** P02. A Unity 7 Preview megjelenése **[SZOLGÁLTATÓFÜGGŐ]**: ha késik, az 1., 3. és 5. spike Unity 7 része később pótolható, és nem blokkolja a kaput. (P03: az alpha-n futott, a Preview-n a P05 közben megismétlendő.)
- **Befejezési feltétel (kapu-memó a `docs/phases/phase-03-…md`-ben, döntésekkel):**
  1. A Reload Doctor go/no-go döntése indoklással. No-go esetén a P04 kimarad, és a P05 lép előre.
  2. A GTK go/no-go döntése, és a Graph minimum Unity-verziója.
  3. A `D-005` megerősítése (a saját játék a 6.6+-on fut, `A-12`), illetve a `D-008` és a `D-025` lezárása.
  4. A Workflow-funkciók sorrendje a fájdalomnapló alapján (P05 hatóköre).
  5. Az első vertikális modul kiválasztása (FR-GR-04).
  6. A fázissorrend felülvizsgálata. **Alternatíva:** ha a bevétel elsőbbséget kap, a P08–P09 a P06 elé hozható.
  7. Minden spike eredménye 1 oldalban dokumentálva, a `KNOWN_ISSUES.md` frissítve.
- **Becslés:** 1–2 hét munka.

## P04 – Reload Doctor MVP és első nyilvános kiadás (KIMARAD)
> **P03 kapu (2026-11-28): no-go** (`D-046`). A Unity 6.5+ UAL-analyzerei, kódjavításai és `[AutoStaticsCleanup]`-ja lefedik a fő funkciót. Az alábbi terv csak történeti referencia. Ha a tulajdonos a `D-046` B opcióját választja, új döntés és szűkített hatókör kell.

- **Cél:** ingyenes, „Unity 7-ready” belépő termék, amely egyben az egész kiadási láncot is kipróbálja.
- **Benne:** FR-CORE-06 (parancsréteg), FR-CORE-07 (Pipeline-adapter, ha a P03 igazolta), FR-CORE-09, FR-AGT-01, FR-RD-01…04; a kiadási pipeline (`ARCHITECTURE.md` 10); a `D-027` lezárása; a nyilvános dokumentáció.
- **Nincs benne:** FR-RD-05 és FR-RD-06 (stretch, ha marad idő), fizetős funkció.
- **Függőség:** a P03 „go” döntése, a `D-008`, `D-025`, `D-027`.
- **Befejezési feltételek:**
  1. Egy referenciaprojekten a scan eredménye egyezik a kézi listával; a besorolási szabályok tesztelve.
  2. Az alkalmazott javítás után a projekt fordul 6.3-on és 6.5+-on is (a CS0260 csapda kezelve).
  3. A scan és az export CLI-ből is fut, JSON kimenettel.
  4. A kiadási checklist (`ARCHITECTURE.md` 10.4) minden pontja teljesül.
  5. A csomag elérhető a választott nyilvános csatornán.
  6. Teljesítmény: 5 000 típusos scan legfeljebb 5 másodperc (NFR-04).
- **Kockázatok:** `R-11` (időablak), `R-04`, `R-05`.
- **Becslés:** 3–4 hét. **Időkritikus:** a Unity 7 teljes kiadása előtt **[SZOLGÁLTATÓFÜGGŐ]**.

## P05 – Setup és Workflow alapcsomag ✅ (a 4. feltétel nyitott)
> **Kódja lezárva 2026-11-28.** Bizonyítékok: `docs/phases/phase-05-setup-workflow.md`. Az 1–3. befejezési feltétel teljesül. A 4. (2 hét saját használat) naptári idő: a P06 alatt fut, és a P06 handoffjában zárul. Döntések: `D-053`…`D-056`. Az FR-SET-04 és a `Merge` fájlmód nem készült el (`D-054`).

- **Cél:** az első mérhető gyorsítás a saját játékfejlesztésben (S1).
- **Benne:**
  - **0. lépés (P03 kapu):** a `Nexyl.Core` UAL-megfelelése (`D-052`, K-09), bukó teszttel a Unity 7-en; `Sandbox/Unity7` tájékoztató sandboxként (K-10, K-11); a `package.json`-ok `"unity": "6000.6"` értékre állítása (`D-045`); FR-CORE-06 (parancsréteg) és FR-CORE-07 (Pipeline-adapter, `A-16` igazolva), mert a P04 kimaradt.
  - FR-SET-01…03 és 05; FR-SET-04 csak belső buildben (`D-029`); FR-CORE-08 (`SceneReference`); FR-WF-01…03, a fájdalomnapló vagy a tulajdonos top 3 időrablója szerinti sorrendben; a `U-05` lezárása.
- **Nincs benne:** opcionális Workflow-funkciók (FR-WF-04…06), hacsak a fájdalomnapló nem emeli be őket.
- **Befejezési feltételek:**
  1. Egy új üres projekt egy profillal, dry-run után, megerősítéssel beállítható. A második futtatás 0 műveletet tervez.
  2. A dry-run után a fájlrendszer változatlan (teszt). Hibánál a rollback visszaállít (teszt).
  3. A konstansgenerálás determinisztikus, és csak változáskor ír.
  4. A saját játékban legalább 2 hétig használva; a fájdalomnapló-tételek újramérve.
- **Becslés:** 3–4 hét. A 0. lépés (UAL-megfelelés, minimum, Unity 7-sandbox) kb. 2–3 nap; a parancsréteg kb. 1 hét (a P04-ből átvéve, `D-046`).

## P06 – Inspector C1 ✅ (a 4. feltétel nyitott)
> **Kódja lezárva 2026-11-29.** Bizonyítékok: `docs/phases/phase-06-inspector-c1.md`. Az 1–3. befejezési feltétel teljesül, a 6.6-on és a 7-en is. A 4. (a saját játék egy éles komponense) nyitott: a játék útvonala nem ismert (`D-057` 1.); a helyettesítő Sandbox-demó (`EnemySpawner`) kész. Döntések: `D-057`…`D-060`. Architektúra: C, az 1. hullám hatókörével (`D-059`).

- **Cél:** az inspector alapja Unity-szerializációra, helyes Undo, prefab és multi-edit kezeléssel.
- **Benne:** spike az `U-04`-ről (első 2–3 nap), FR-INS-01…05, teljesítménytesztek (L7 innentől blokkoló).
- **Nincs benne:** property-k és metódusok (C2), saját szerializáció (C3).
- **Befejezési feltételek:**
  1. Az 1. hullám minden attribútuma EditMode-teszttel lefedve: Undo/Redo, prefab override, többobjektumos szerkesztés.
  2. Egy hibás drawer nem dönti le az inspectort (izolációs teszt).
  3. NFR-04 inspector-költségvetések teljesülnek.
  4. A saját játék egy éles komponense Nexyl-attribútumokkal működik.
- **Becslés:** 3–5 hét.

## P07 – Inspector C2 és 2. hullám ✅ (a P06 4. és a P05 4. feltétele nyitott)
> **Kódja lezárva 2026-11-29.** Bizonyítékok: `docs/phases/phase-07-inspector-c2.md`. A három befejezési feltétel teljesül a 6.6-on és a 7-en is. A saját játék még nem létezik (`D-061` 1.), ezért a P06 4. és a P05 4. feltétele a P08-ba kerül át. Döntések: `D-061`…`D-065`. Hatókör-pontosítás: a `[ShowInInspector]` a P07-ben került be (`D-063`); a beágyazott structok, tömb- és listaelemek a P12-ig a Unity rajzolására maradnak (`D-065`).

- **Benne:** FR-INS-06…08; a kifejezésnyelv nyelvtana és biztonsági korlátai (T4). A P06-ból átvéve (`D-060`): Nexyl-attribútumok beágyazott szerializált osztályok tagjain (4.); a P06 4. és a P05 4. feltételének zárása a saját játékban.
- **Építkezik:** a P06 fájára, processzorláncára, drawer-láncára és `IValueSource`-ára (`D-059`); az új tagforrásra a három L3-ág (Undo, prefab, multi-edit) kötelező (R-18).
- **Befejezési feltételek:** a kifejezés-parser az L1-ben ≥ 90%-ban lefedve; a nem szerializált tagok szerkesztése Undo-képes; a 2. hullám attribútumai teszteltek.
- **Becslés:** 3–4 hét.

## P08 – Graph Runtime MVP
- **Cél:** a fizetős zászlóshajó technikai magja.
- **Benne:** FR-GR-01…03 és 05; GTK-integráció külön Editor assemblyben; allokációmentes executor. Átvéve a P07-ből: a P06 4. és a P05 4. feltétele (a saját játék), ha a játékprojekt elkészül.
- **Nincs benne:** vertikális modul (P09); saját szerializáció (`D-020`).
- **Befejezési feltételek:** egy minta-gráf szerkeszthető, importálható és futtatható 6.6-on (`D-045`, `D-047`) és a legújabb verzión; a tick 1 000 csomópontnál legfeljebb 0,5 ms és 0 alloc; IL2CPP build zöld; a debug-kiemelés működik.
- **Kockázatok:** `R-02` (GTK-változások).
- **Becslés:** 5–8 hét.

## P09 – Első vertikális modul és kereskedelmi kiadás
- **Benne:** FR-GR-04 (a P03-ban kiválasztott modul); minták; dokumentáció; Asset Store-beküldés (UPM vagy `.unitypackage`, `A-08`); AI-közzététel (`D-030`); saját csatorna (devlog, Discord, a nyílt mag GitHubon).
- **Befejezési feltételek:** az Asset Store elfogadta; a kiadási checklist teljesül; a saját játék a modult használja.
- **Becslés:** 4–6 hét.

## P10 – Nexyl Serialization (C3)
- **Benne:** FR-SER-01…06, FR-INS-09; round-trip, golden, fuzz és migrációs tesztek; IL2CPP build-tesztek a CI-ban.
- **Befejezési feltételek:** az L8 teljes és blokkoló; 0 adatvesztés a fuzz-tesztekben; az ismeretlen adat megmarad; a formátum dokumentált (`DATA_DICTIONARY.md`); a saját játék egy valós rendszere használja.
- **Kockázatok:** `R-07` (adatvesztés).
- **Becslés:** 6–10 hét.

## P11 – Hierarchy modul
- **Benne:** FR-HIE-01…03; backend-választás a P03 spike alapján (`U-07`).
- **Befejezési feltételek:** a régi backenden és, ha stabil, az új API-n is működik; költségvetés legfeljebb 0,05 ms látható soronként; az elválasztók nem kerülnek a buildbe.
- **Becslés:** 2–3 hét. **Előrehozható**, ha a fájdalomnapló a top 3-ba sorolja.

## P12 – Inspector C4, publikus drawer API, Projekt-validátor
- **Benne:** FR-INS-10…13 (az FR-INS-13-ból a `ShowInInspector` a P07-ben elkészült, `D-063`; marad a listakeresés és -lapozás, valamint a lista- és tömbelemek Nexyl-attribútumai, `D-065`), FR-VAL-01; API-jóváhagyási teszt a publikus drawer API-ra; a minimum Unity-verzió felülvizsgálata (`D-045`; a 6.7 LTS és a Unity 7 helyzete szerint).
- **Befejezési feltételek:** elemenkénti prefab override tesztelve; a publikus API dokumentált és stabil (1.0); a validátor CLI-ből is fut.
- **Becslés:** 4–6 hét.

## 3. Ütemezés nélküli, opcionális tételek
FR-WF-04…06, FR-AGT-02, további vertikális modulok, automatizált játékmenet-tesztelés. Csak validált igény esetén kerülnek fázisba (`D-004`).

A P05-ből halasztva (`D-054`, `D-056`):
- FR-SET-04 (csomag hozzáadása profilból, csak belső build) és a `Merge` fájlmód.
- FR-CORE-09 (beállítás-szkópok), amíg egy funkció nem igényli (`D-053` 7.).
- A `SceneReference` automatikus frissítése jelenet-importkor, amikor a minimum eléri az `AssetPostprocessor.OnProcessScene`-t (K-15).
- A pillanatkép-diff tesztminta a `CODING_STANDARDS.md`-ben (`D-046`).
