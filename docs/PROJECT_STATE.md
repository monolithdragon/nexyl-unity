# Nexyl – Projektállapot

| | |
|---|---|
| **Utolsó frissítés** | 2026-11-29 |
| **Aktuális fázis** | PHASE 07 – Inspector C2 és 2. hullám (**kész**, 2026-11-29; `D-061`…`D-065`). Bizonyítékok: `docs/phases/phase-07-inspector-c2.md`. Nyitott, a P08-ba átvíve: a P06 4. és a P05 4. feltétele (még nincs játékprojekt, `D-061` 1.) |
| **Előző fázis** | PHASE 06 – Inspector C1 (kész, 2026-11-29) |
| **Következő fázis** | PHASE 08 – Graph Runtime MVP (indítás: `docs/handoffs/phase-07-handoff.md`) |
| **Repó** | `https://github.com/monolithdragon/nexyl-unity` (nyilvános, de nem nyílt forrású: minden jog fenntartva, `D-043`), ág: `main` |
| **Kódbázis** | `com.nexyl.core` 0.2.0, `com.nexyl.serialization` 0.2.0, `com.nexyl.setup` 0.1.0, `com.nexyl.workflow` 0.1.0 (pusholva), `com.nexyl.inspector` 0.2.0 (a `v0.1.0` és a `v0.2.0` tag helyben; push a tulajdonos kérésére); `Sandbox/UnityLatest`, `Sandbox/Unity7`, `src/` (dotnet, két generátor), `tools/`, `Spikes/p03-*`, `Spikes/p06-inspector` (eldobható) |
| **Felelős** | a projekt tulajdonosa (1 fő, AI-támogatással) |

## Jelölések (minden dokumentumban azonos)

| Jelölés | Jelentés |
|---|---|
| **[FELTÉTELEZÉS]** | Dokumentált alapértelmezés. Érvényes, amíg a tulajdonos felül nem bírálja. |
| **[SZOLGÁLTATÓFÜGGŐ]** | Unity, Asset Store, GitHub vagy más külső fél döntésétől függ, előzetes értesítés nélkül változhat. |
| **[ELLENŐRIZENDŐ: Pxx]** | A megadott fázisban gyakorlati próbával vagy friss forrással igazolni kell. |
| `D-xxx`, `A-xx`, `R-xx`, `U-xx`, `B-xx`, `K-xx` | Döntés, feltételezés, kockázat, ismeretlen, blokkoló, ismert csapda (lásd `DECISIONS.md`, `KNOWN_ISSUES.md`). |
| `FR-…`, `NFR-…` | Funkcionális és nem funkcionális követelmény (lásd `REQUIREMENTS.md`). |
| `P01…P12` | Roadmap-fázisok (lásd `ROADMAP.md`). |

## 1. A termék egy mondatban

A Nexyl egy saját, harmadik féltől független Unity fejlesztői framework (editor-eszközök és vékony runtime-alap). Elsősorban a tulajdonos saját játékfejlesztését gyorsítja, másodsorban fizetős Asset Store-termékek (Graph Runtime és vertikális modul) alapja.

## 2. Vízió és a siker definíciója

**Vízió:** egy Unity 6.6-tól Unity 7-ig stabil (`D-045`), egymásra épülő eszközkészlet. Az inspector, a projektbeállítás, a munkafolyamat-eszközök és a gráf-runtime egy közös magra és egy közös parancsrétegre épül. Ugyanezek a parancsok emberből (menü, gomb) és AI-ügynökből (CLI, JSON) is hívhatók.

| # | Sikerkritérium | Mérés | Határidő |
|---|---|---|---|
| S1 | A Nexyl a saját játékfejlesztés napi eszköze | A fájdalomnapló (vagy a tulajdonos top 3 listája) legalább 3 időrablója megszűnik vagy legalább felére csökken | P05 vége + 4 hét |
| S2 | Nincs adatvesztés | 0 adatvesztéses incidens a saját szerializálóval; minden formátumváltozásnak van migrációs tesztje | P10-től folyamatosan |
| S3 | Tiszta konzol | 0 hiba és 0 figyelmeztetés Nexyl-tartalomból minden támogatott Unity-verzión, a Unity 7 UAL-analyzereit is beleértve (K-09) | minden kiadásnál |
| S4 | ~~Az első nyilvános termék a Unity 7 teljes kiadása előtt~~ | **Felváltva (`D-046`):** a Reload Doctor no-go; az első nyilvános kiadás az S5 | – |
| S5 | A fizetős zászlóshajó megjelenik (egyben az első nyilvános kiadás, `D-049`) | Graph Runtime és az első vertikális modul (`D-050`) az Asset Store-on | P09 vége |

## 3. Készültség

| Terület | Állapot | Készültség |
|---|---|---|
| Tervezés (P01) | Kész | 100% |
| Fejlesztői alapok (P02) | Kész | 100% |
| Technikai spike-ok és kapu (P03) | Kész: 5 kódspike (Unity 7, statikus állapot, Pipeline, GTK, Hierarchy), 3 kutatás, kapu-memó 8 döntéssel (`D-045`…`D-052`) | 100% |
| Setup és Workflow (P05) | A kód kész: Unity 7-megfelelés, parancsréteg, Pipeline-adapter, Setup, Workflow, `SceneReference`; a 2 hetes saját használat nyitott | 90% |
| Inspector C1 (P06) | A kód kész: U-04 spike (`D-058`), property tree, drawer-lánc izolációval, 1. hullám (36/36 L3-ág), NFR-04 (L7, blokkoló), generátor; a saját játékbeli használat nyitott | 90% |
| Inspector C2 (P07) | Kész: kifejezésnyelv (`D-062`, L1-lefedettség 99,7%), `[ShowInInspector]` Undóval (`D-063`, `D-064`), paraméteres gomb, beágyazott osztályok (`D-065`), 2. hullám (9 attribútum, 30 L3-ág), NFR-04 a C2-csővel; a saját játékbeli használat nyitott | 95% |
| Piackutatás | Validálva a P03-ban, kis mintával (`R-29`); a részletek a Claude-projektben (`docs/private/`) | 85% |
| Repo, CI, toolchain | Kész: zöld CI a `main` ágon, 9 ellenőrző szkript; P06: két generátor a `build-generators`-ben, `run-unity-tests -Graphics` | 100% |
| `com.nexyl.core` | 0.2.0: FR-CORE-01…08 (FR-CORE-09 halasztva, `D-053`), FR-AGT-01; a 6.6-on és a 7-en 0/0 | MVP kész |
| `com.nexyl.setup` | 0.1.0: FR-SET-01…03, 05 (FR-SET-04 halasztva, `D-054`) | MVP kész |
| `com.nexyl.workflow` | 0.1.0: FR-WF-01…03 | MVP kész |
| `com.nexyl.inspector` | 0.2.0: FR-INS-01…08, NFR-04 (inspector); a 6.6-on és a 7-en 0/0 | C2 kész |
| `com.nexyl.serialization` | 0.2.0: csak a generátor-váz (minimum 6000.6); a generátor a Unity 7 alpha-n is működik (`A-10`) | Toolchain kész, a szerializáló a P10-ben jön |
| Nyilvános kiadás | Nincs; az első a P09-ben (`D-049`) | 0% |

## 4. Aktuális állapot (2026-11-29, a P07 végén)

### 4.1 Fejlesztői környezet
| Elem | Érték |
|---|---|
| Gép | Windows 11 Pro 10.0.26300, i7-9750H (6 mag / 12 szál), 15,9 GB RAM, NVMe SSD, GTX 1650 |
| Unity | 6000.6.11f1 (Windows IL2CPP és Android), 7000.0.0a22 (Windows IL2CPP és CoreCLR). A Unity 7 Preview (béta) még nem jelent meg (S-44, 2026-11-29). Unity Hub 4.0 (MSIX), batchmode-hoz futnia kell (R-23); a licenc Personal |
| Toolchain | .NET SDK 10.0.404, git 2.56.1, gh 2.103.3, Windows PowerShell 5.1 (pwsh 7 nincs, `D-037`), Visual Studio Community 2026 C++-szal |

### 4.2 Mi van a repóban
```
Packages/com.nexyl.core            0.2.0  FR-CORE-01..08, parancsréteg, Pipeline-adapter, SceneReference
Packages/com.nexyl.serialization   0.2.0  generátor-DLL (Runtime/Analyzers)
Packages/com.nexyl.setup           0.1.0  profilok, terv, alkalmazás mentéssel és rollbackkel
Packages/com.nexyl.workflow        0.1.0  konstansok, bootstrap Play, jelenetváltó
Packages/com.nexyl.inspector       0.2.0  attribútumok (22), kifejezések, MemberSource, property tree, drawer-lánc, generátor-DLL (D-058…D-065)
Sandbox/UnityLatest                6000.6.11f1, domain reload KI, IL2CPP, .NET Standard 2.1
Sandbox/Unity7                     7000.0.0a22, tájékoztató; Assets/ = a UnityLatest másolata (D-055)
Spikes/p03-*, Spikes/p06-inspector eldobható kísérletek (P03, U-04)
src/, tools/, .github/workflows/   két generátor, dotnet-tesztek (L1, L2), 10 ellenőrző szkript (P07: verify-coverage), CI
```

### 4.3 Tesztek
- **dotnet:** 391 (371 L1 és 20 L2), zöld. A kifejezés-parser sorlefedettsége 99,7% (`tools/verify-coverage.ps1`, kapu: 90%).
- **Unity:** 209 (203 EditMode és 6 PlayMode), zöld a 6.6-on és a 7-en is. A Pipeline-adapter 4 tesztje csak a `com.unity.pipeline` mellett fut (`tools/verify-pipeline-adapter.ps1`).
- **Teljesítmény:** 11 teszt (3 P02-es referencia, 4 C1- és 4 C2-inspector-L7, blokkoló); az inspector-tesztek `-Graphics`-szel futnak (K-22). 200 tag 50 kifejezéssel és 20 `[ShowInInspector]` taggal: első kirajzolás kb. 12 ms, újrarajzolás 0,03–0,06 ms, tétlenül 0 bájt (`A-11`).

### 4.4 Rögzített tulajdonosi döntések
- `D-001`: a Nexyl Inspector a teljes Odin-modellt követi, saját szerializációval.
- `D-002`: a szállított csomagokban nincs harmadik féltől származó függőség.
- `D-036`, `D-044`: a telepített eszközökkel dolgozunk; nincs 6.3 LTS-telepítés.
- `D-043`: a repó nyilvános.
- `D-051`: a fázissorrend (a P06 Inspector a Graph előtt; elfogadva 2026-11-29).
- `D-059`: Inspector C architektúra az 1. hullám hatókörével (2026-11-29).
- `D-061`…`D-064`: a P07 indítókérdései (A szintű kifejezésnyelv, multi-edit szabály, a 2. hullám sorrendje) és a terv döntései (2026-11-29).

### 4.5 A P07 döntései
`D-061` az indítókérdések (`file:` telepítés; játékprojekt még nincs) · `D-062` a kifejezésnyelv és biztonsági korlátai · `D-063` az FR-INS-06 hatóköre (`[ShowInInspector]`, statikus tagok csak olvashatóan) · `D-064` a nem szerializált tagok Undo-proxyja · `D-065` a beágyazott osztályok határai (struct, tömb- és listaelem nélkül).

### 4.6 A P06 döntései
`D-057` az indítókérdések (a `D-051` elfogadva; a játék útvonala később) · `D-058` kirajzolási szintek publikus API-val (generált editor, fallback, `PropertyDrawer`; konkrét vezérlők) · `D-059` C architektúra az 1. hullám hatókörével (**Elfogadva, tulajdonos**) · `D-060` a C1 részletszabályai (multi-edit, OnValueChanged és Undo, vezérlőválasztás, az első kirajzolás definíciója).

### 4.7 A P05 döntései (Javasolt, `D-024`)
`D-053` a P05 indítókérdéseinek alapértelmezései (FR-CORE-09 nélkül, batchmode-os parancsfuttatás) · `D-054` Setup: ScriptableObject-profil, `builtin:default`, az FR-SET-04 halasztva · `D-055` `Sandbox/Unity7` az `Assets/` másolatával · `D-056` `SceneReference`: GUID és tárolt útvonal. A P03 kapu döntései (`D-045`…`D-052`) érvényesek; a `D-052` megvalósult.

## 5. Az aktuális fázis (P07) szállítandói

| Szállítandó | Hely | Állapot |
|---|---|---|
| T00 indítás | `D-061`, S-44 | ✅ |
| T01 kifejezésnyelv terve | `D-062` (nyelvtan, biztonsági korlátok, hibák) | ✅ |
| T02 FR-INS-07 kifejezések | `Editor/Pure/Expressions/`, generátor formátum 2, `tools/verify-coverage.ps1` | ✅ (ROADMAP P07 1. feltétel: 99,7%) |
| T03 FR-INS-06 `MemberSource` | `[ShowInInspector]`, `MemberSource`, `MemberUndoState`, paraméteres gomb | ✅ (ROADMAP P07 2. feltétel) |
| T04 beágyazott osztályok | `FieldPath`, csomópontonkénti `ProcessorContext` | ✅ (`D-065`) |
| T05 FR-INS-08, 2. hullám | 9 attribútum, 4 drawer, 3 processzor, TabGroup | ✅ (ROADMAP P07 3. feltétel, 30/30) |
| T06 NFR-04 újramérés | `InspectorC2PerformanceTests` | ✅ |
| T07 saját játék | még nincs játékprojekt (`D-061` 1.) | ⏳ Nyitott (P06 4., P05 4. feltétel → P08) |
| T08 zárás | dokumentumok, CHANGELOG, `com.nexyl.inspector/v0.2.0`, handoff | ✅ |

## 6. Következő 5 lépés

1. **Push a tulajdonos kérésére:** `git push origin main --tags` (a P07 commitjai és a `com.nexyl.inspector/v0.1.0`, `v0.2.0` tag).
2. **P08 indítása** új chatben a `docs/handoffs/phase-07-handoff.md` indító promptjával (Graph Runtime MVP; elsőként a GTK-források újraellenőrzése és a `D-050` megerősítése).
3. **A saját játék** (P06 4. és P05 4. feltétel): amint a projekt létezik, `file:` telepítés, egy éles komponens, 2 hét fájdalomnapló.
4. **A Unity 7 béta figyelése** **[SZOLGÁLTATÓFÜGGŐ]** (S-44: decemberre bejelentve): megjelenéskor a `Sandbox/Unity7` átállítása, a P03 spike-jai és a `Spikes/p06-inspector` újrafuttatása.
5. **A 6.7 LTS megjelenésekor** a minimum és a CI-mátrix felülvizsgálata (`D-045`, P08 eleje).
## 7. Dokumentumtérkép

| Fájl | Mire való | Mikor olvasd |
|---|---|---|
| `CLAUDE.md` (a repó gyökerében; a projektben `repo-root/CLAUDE.md`) | Állandó AI-munkaszabályok, parancsok, „soha” lista | Minden munkamenet elején (a Claude Code automatikusan betölti) |
| `PROJECT_STATE.md` | Hol tartunk, mi következik | Minden chat elején |
| `REQUIREMENTS.md` | Mit építünk és kinek, MVP-határok | Funkció tervezésekor |
| `ARCHITECTURE.md` | Hogyan építjük: rétegek, függőségek, adatfolyam, szabályok | Kódírás előtt, kötelezően |
| `CODING_STANDARDS.md` | Elnevezés, láthatóság, allokáció, tiltott API-k, tesztek, szkriptek | Kódírás előtt, kötelezően |
| `DECISIONS.md` | Miért így döntöttünk; feltételezések | Ha egy szabály indoklása kell, vagy új döntés születik |
| `ROADMAP.md` | Fázisok, határok, befejezési feltételek | Fázis indításakor és zárásakor |
| `DATA_SOURCES.md` | Honnan tudjuk, amit tudunk; licencek | Ha egy tény ellenőrzése kell |
| `DATA_DICTIONARY.md` | Fogalmak, azonosítók, adatszerkezetek | Elnevezéskor és adatmodellezéskor |
| `KNOWN_ISSUES.md` | Mi ronthatja el; mi nem ismert még; ismert csapdák | Fázis indításakor és tervezéskor |
| `phases/` | Fázisonkénti, kezdőbarát leírás | A fázis során |
| `handoffs/` | Átadás a következő chatnek | Új chat indításakor, elsőként |
| `private/` (nem commitolt, a Claude-projektben) | Üzletileg érzékeny piaci jegyzetek (`R-27`) | Termék- és árazási döntésnél |

## 8. Unity-verzióhelyzet (2026-11-29) **[SZOLGÁLTATÓFÜGGŐ]**

| Verzió | Állapot | Jelentőség a Nexylnek |
|---|---|---|
| Unity 6.3 LTS | Támogatott 2027 decemberéig; a legfrissebb 6000.3.29f1 | **Nem célverzió** (`D-045`) |
| **Unity 6.6** | Aktuális Update release (helyben: 6000.6.11f1, a legfrissebb, S-34) | **Minimum verzió** (`D-045`) és a Sandbox verziója |
| Unity 6.7 LTS | Béta (6000.7.0b11), bejelentett LTS, dátum nélkül | A megjelenése után a CI-mátrix „legújabb” eleme; a minimum felülvizsgálata a P08 elején |
| Unity 7.0 | Alpha (helyben és a legfrissebb: 7000.0.0a22); béta 2026 decemberére, teljes kiadás 2027 Q1-re bejelentve (S-41) | Tájékoztató `Sandbox/Unity7`; a K-09…K-11 javítva (P05); új elavulások: `R-30` |

Források: `DATA_SOURCES.md` S-02, S-15, S-17, S-31, S-34, S-41, S-42.
