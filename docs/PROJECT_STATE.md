# Nexyl – Projektállapot

| | |
|---|---|
| **Utolsó frissítés** | 2026-11-29 |
| **Aktuális fázis** | PHASE 06 – Inspector C1 (**a kód kész**, 2026-11-29; C architektúra az 1. hullám hatókörével, `D-059`). Nyitott: a P06 4. feltétele (a saját játék egy éles komponense) és a P05 4. feltétele (2 hét saját használat); bizonyítékok: `docs/phases/phase-06-inspector-c1.md` |
| **Következő fázis** | PHASE 07 – Inspector C2 és 2. hullám (indítás: `docs/handoffs/phase-06-handoff.md`) |
| **Repó** | `https://github.com/monolithdragon/nexyl-unity` (nyilvános, de nem nyílt forrású: minden jog fenntartva, `D-043`), ág: `main` |
| **Kódbázis** | `com.nexyl.core` 0.2.0, `com.nexyl.serialization` 0.2.0, `com.nexyl.setup` 0.1.0, `com.nexyl.workflow` 0.1.0 (pusholva), `com.nexyl.inspector` 0.1.0 (tag helyben, push a tulajdonos kérésére); `Sandbox/UnityLatest`, `Sandbox/Unity7`, `src/` (dotnet, két generátor), `tools/`, `Spikes/p03-*`, `Spikes/p06-inspector` (eldobható) |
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
| Piackutatás | Validálva a P03-ban, kis mintával (`R-29`); a részletek a Claude-projektben (`docs/private/`) | 85% |
| Repo, CI, toolchain | Kész: zöld CI a `main` ágon, 9 ellenőrző szkript; P06: két generátor a `build-generators`-ben, `run-unity-tests -Graphics` | 100% |
| `com.nexyl.core` | 0.2.0: FR-CORE-01…08 (FR-CORE-09 halasztva, `D-053`), FR-AGT-01; a 6.6-on és a 7-en 0/0 | MVP kész |
| `com.nexyl.setup` | 0.1.0: FR-SET-01…03, 05 (FR-SET-04 halasztva, `D-054`) | MVP kész |
| `com.nexyl.workflow` | 0.1.0: FR-WF-01…03 | MVP kész |
| `com.nexyl.inspector` | 0.1.0: FR-INS-01…05, NFR-04 (inspector); a 6.6-on és a 7-en 0/0 | C1 kész |
| `com.nexyl.serialization` | 0.2.0: csak a generátor-váz (minimum 6000.6); a generátor a Unity 7 alpha-n is működik (`A-10`) | Toolchain kész, a szerializáló a P10-ben jön |
| Nyilvános kiadás | Nincs; az első a P09-ben (`D-049`) | 0% |

## 4. Aktuális állapot (2026-11-29, a P06 végén)

### 4.1 Fejlesztői környezet
| Elem | Érték |
|---|---|
| Gép | Windows 11 Pro 10.0.26300, i7-9750H (6 mag / 12 szál), 15,9 GB RAM, NVMe SSD, GTX 1650 |
| Unity | 6000.6.11f1 (Windows IL2CPP és Android), 7000.0.0a22 (Windows IL2CPP és CoreCLR). A Unity 7 Preview még nem jelent meg (S-42, 2026-11-29). Unity Hub 4.0 (MSIX), batchmode-hoz futnia kell (R-23); a licenc Personal |
| Toolchain | .NET SDK 10.0.404, git 2.56.1, gh 2.103.3, Windows PowerShell 5.1 (pwsh 7 nincs, `D-037`), Visual Studio Community 2026 C++-szal |

### 4.2 Mi van a repóban
```
Packages/com.nexyl.core            0.2.0  FR-CORE-01..08, parancsréteg, Pipeline-adapter, SceneReference
Packages/com.nexyl.serialization   0.2.0  generátor-DLL (Runtime/Analyzers)
Packages/com.nexyl.setup           0.1.0  profilok, terv, alkalmazás mentéssel és rollbackkel
Packages/com.nexyl.workflow        0.1.0  konstansok, bootstrap Play, jelenetváltó
Packages/com.nexyl.inspector       0.1.0  attribútumok, property tree, drawer-lánc, generátor-DLL (D-058, D-059)
Sandbox/UnityLatest                6000.6.11f1, domain reload KI, IL2CPP, .NET Standard 2.1
Sandbox/Unity7                     7000.0.0a22, tájékoztató; Assets/ = a UnityLatest másolata (D-055)
Spikes/p03-*, Spikes/p06-inspector eldobható kísérletek (P03, U-04)
src/, tools/, .github/workflows/   két generátor, dotnet-tesztek (L1, L2), 9 ellenőrző szkript, CI
```

### 4.3 Tesztek
- **dotnet:** 241 (224 L1 és 17 L2), zöld.
- **Unity:** 112 (106 EditMode és 6 PlayMode), zöld a 6.6-on és a 7-en is. A Pipeline-adapter 4 tesztje csak a `com.unity.pipeline` mellett fut (`tools/verify-pipeline-adapter.ps1`).
- **Teljesítmény:** 7 teszt (3 P02-es referencia és 4 inspector-L7, blokkoló); az inspector-tesztek `-Graphics`-szel futnak (K-22). 200 mező első kirajzolása kb. 12 ms, újrarajzolás 0,02 ms, tétlenül 0 bájt (`D-060` 6.).

### 4.4 Rögzített tulajdonosi döntések
- `D-001`: a Nexyl Inspector a teljes Odin-modellt követi, saját szerializációval.
- `D-002`: a szállított csomagokban nincs harmadik féltől származó függőség.
- `D-036`, `D-044`: a telepített eszközökkel dolgozunk; nincs 6.3 LTS-telepítés.
- `D-043`: a repó nyilvános.
- `D-051`: a fázissorrend (a P06 Inspector a Graph előtt; elfogadva 2026-11-29).
- `D-059`: Inspector C architektúra az 1. hullám hatókörével (2026-11-29).

### 4.5 A P06 döntései
`D-057` az indítókérdések (a `D-051` elfogadva; a játék útvonala később) · `D-058` kirajzolási szintek publikus API-val (generált editor, fallback, `PropertyDrawer`; konkrét vezérlők) · `D-059` C architektúra az 1. hullám hatókörével (**Elfogadva, tulajdonos**) · `D-060` a C1 részletszabályai (multi-edit, OnValueChanged és Undo, vezérlőválasztás, az első kirajzolás definíciója).

### 4.6 A P05 döntései (Javasolt, `D-024`)
`D-053` a P05 indítókérdéseinek alapértelmezései (FR-CORE-09 nélkül, batchmode-os parancsfuttatás) · `D-054` Setup: ScriptableObject-profil, `builtin:default`, az FR-SET-04 halasztva · `D-055` `Sandbox/Unity7` az `Assets/` másolatával · `D-056` `SceneReference`: GUID és tárolt útvonal. A P03 kapu döntései (`D-045`…`D-052`) érvényesek; a `D-052` megvalósult.

## 5. Az aktuális fázis (P06) szállítandói

| Szállítandó | Hely | Állapot |
|---|---|---|
| T00 indítás | `D-057`, `D-059`, S-42 | ✅ |
| T01 U-04 spike | `Spikes/p06-inspector`, `D-058` | ✅ (1 nap, A-19 igazolva) |
| T02 csomagváz és generátor | `com.nexyl.inspector`, `src/Nexyl.Inspector.Generator` | ✅ |
| T03 property tree, értékforrás, elrendezés | `Nexyl.Inspector.Editor` (`Tree/`, `Values/`, `Layout/`, `Pure/`) | ✅ |
| T04 drawer-lánc, processzorok, izoláció | `Drawing/`, `Processors/`, `Ui/`, `Editors/` | ✅ (ROADMAP P06 2. feltétel) |
| T05 az 1. hullám | 12 attribútum, mező szintű drawer, parancsok | ✅ (ROADMAP P06 1. feltétel, 36/36) |
| T06 írási szabály és NFR-04 | `InspectorWriteRuleScanTests`, `InspectorPerformanceTests` | ✅ (ROADMAP P06 3. feltétel) |
| T07 saját játék | Sandbox-demó (`EnemySpawner`); a saját játék útvonala nem ismert | ⏳ Nyitott (P06 4., P05 4. feltétel) |
| T08 zárás | dokumentumok, CHANGELOG, `com.nexyl.inspector/v0.1.0`, handoff | ✅ |

## 6. Következő 5 lépés

1. **Push a tulajdonos kérésére:** `git push origin main --tags` (a P06 commitjai és a `com.nexyl.inspector/v0.1.0`).
2. **A saját játék** (P06 4. és P05 4. feltétel): útvonal, telepítés, egy éles komponens Nexyl-attribútumokkal, 2 hét fájdalomnapló (`docs/handoffs/phase-06-handoff.md` 7. fejezet).
3. **P07 indítása** új chatben a `docs/handoffs/phase-06-handoff.md` indító promptjával; elsőként a kifejezésnyelv terve.
4. **A `D-060` 1. pontjának** (multi-edit szabály) megerősítése a saját játékban.
5. **A Unity 7 Preview figyelése** **[SZOLGÁLTATÓFÜGGŐ]** (S-42: még nem jelent meg): megjelenéskor a `Sandbox/Unity7` átállítása, a P03 spike-jai és a `Spikes/p06-inspector` újrafuttatása.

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
