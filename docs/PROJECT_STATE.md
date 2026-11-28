# Nexyl – Projektállapot

| | |
|---|---|
| **Utolsó frissítés** | 2026-11-28 |
| **Aktuális fázis** | PHASE 03 – Technikai spike-ok és döntési kapu (**kész**; kapu-memó és bizonyítékok: `docs/phases/phase-03-spikes-gate.md`) |
| **Következő fázis** | PHASE 05 – Setup és Workflow alapcsomag (a P04 kimarad, `D-046`; indítás: `docs/handoffs/phase-03-handoff.md`) |
| **Repó** | `https://github.com/monolithdragon/nexyl-unity` (nyilvános, de nem nyílt forrású: minden jog fenntartva, `D-043`), ág: `main` |
| **Kódbázis** | `com.nexyl.core` 0.1.0 (tag: `com.nexyl.core/v0.1.0`), `com.nexyl.serialization` 0.1.0 (csak a generátor-váz), `Sandbox/UnityLatest`, `src/` (dotnet), `tools/`, `Spikes/p03-*` (eldobható) |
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
| Piackutatás | Validálva a P03-ban, kis mintával (`R-29`); a részletek a Claude-projektben (`docs/private/`) | 85% |
| Repo, CI, toolchain | Kész: zöld CI a `main` ágon, 6 ellenőrző szkript | 100% |
| `com.nexyl.core` | 0.1.0: FR-CORE-01…05. **Unity 7-en nem fordul** (K-09, javítás a P05 0. lépésében) | MVP-mag kész (a parancsréteg, FR-CORE-06/07, a P05-ben jön) |
| `com.nexyl.serialization` | 0.1.0: csak a generátor-váz; a generátor a Unity 7 alpha-n is működik (`A-10`) | Toolchain kész, a szerializáló a P10-ben jön |
| Nyilvános kiadás | Nincs; az első a P09-ben (`D-049`) | 0% |

## 4. Aktuális állapot (2026-11-28, a P03 végén)

### 4.1 Fejlesztői környezet
| Elem | Érték |
|---|---|
| Gép | Windows 11 Pro 10.0.26300, i7-9750H (6 mag / 12 szál), 15,9 GB RAM, NVMe SSD, GTX 1650 |
| Unity | 6000.6.11f1 (Windows IL2CPP és Android), 7000.0.0a22 (Windows IL2CPP és CoreCLR). 6.3 LTS nincs, és a `D-045` óta nem is kell. Unity Hub 4.0 (MSIX); a licenc Personal |
| Toolchain | .NET SDK 10.0.404, git 2.56.1, gh 2.103.3, Windows PowerShell 5.1 (pwsh 7 nincs, `D-037`), Visual Studio Community 2026 C++-szal |

### 4.2 Mi van a repóban
```
Packages/com.nexyl.core            0.1.0  FR-CORE-01..05, 4 asmdef, Documentation~
Packages/com.nexyl.serialization   0.1.0  generátor-DLL (Runtime/Analyzers), 3 asmdef
Sandbox/UnityLatest                6000.6.11f1, domain reload KI, IL2CPP, .NET Standard 2.1
Spikes/p03-unity7                  Unity 7 kompatibilitás (a Sandbox másolatán)
Spikes/p03-statics                 statikus scan, forráshely, pillanatkép-diff, UAL-összevetés
Spikes/p03-pipeline                opcionális Pipeline-adapter (Version Defines)
Spikes/p03-gtk                     GTK-importer és allokációmentes executor (6.6 és 7)
Spikes/p03-hierarchy               Hierarchy API-próba (6.6 és 7)
src/, tools/, .github/workflows/   változatlan a P02 óta
```

### 4.3 Tesztek
- **dotnet:** 89 (82 L1 és 7 L2), zöld (P03 eleje).
- **Unity:** 22 (17 EditMode és 5 PlayMode), zöld a 6.6-on (P03 eleje). A Unity 7-en a megkerülések után PlayMode 5/5 és EditMode 16/17 (K-11).

### 4.4 Rögzített tulajdonosi döntések
- `D-001`: a Nexyl Inspector a teljes Odin-modellt követi, saját szerializációval.
- `D-002`: a szállított csomagokban nincs harmadik féltől származó függőség.
- `D-036`, `D-044`: a telepített eszközökkel dolgozunk; nincs 6.3 LTS-telepítés.
- `D-043`: a repó nyilvános.

### 4.5 A P03 kapu döntései (Javasolt, `D-024`)
`D-045` minimum 6000.6 · `D-046` Reload Doctor no-go, a P04 kimarad · `D-047` GTK go, a Graph minimuma 6000.6 · `D-048` `com.nexyl.*` belső név, a „Nexyl” nem nyilvános márka · `D-049` első kiadás a P09-ben, Asset Store · `D-050` első vertikális modul: dialógusgráf (feltételes) · `D-051` sorrend P05 → P06 → … · `D-052` UAL-megfelelés `[NoAutoStaticsCleanup]`-pal.

## 5. Az aktuális fázis (P03) szállítandói

| Szállítandó | Hely | Állapot |
|---|---|---|
| T00 6.3 LTS-pótlás | – | ⏸ Elhalasztva (`D-044`), majd tárgytalan (`D-045`) |
| T01 források és indítás | `DATA_SOURCES.md` S-34…S-40, `D-044` | ✅ |
| T02 GTK-spike | `Spikes/p03-gtk` | ✅ |
| T03 statikus-állapot spike | `Spikes/p03-statics` | ✅ |
| T04 Hierarchy API spike | `Spikes/p03-hierarchy` | ✅ |
| T05 Pipeline-adapter spike | `Spikes/p03-pipeline` | ✅ |
| T06 Unity 7 kompatibilitás | `Spikes/p03-unity7` | ✅ (alpha, tájékoztató) |
| T07 Asset Store-kutatás | `D-048`, `D-049`; részletek: `docs/private/` | ✅ |
| T08 név és domain | `A-20`, `D-048` | ✅ |
| T09 piaci validáció | kapu-memó 5.9; részletek: `docs/private/` | ✅ (kis minta, `R-29`) |
| T10 fájdalomnapló | – | ⏸ Kimaradt (nincs napló), a P05 elején |
| T11 kapu-memó | `docs/phases/phase-03-spikes-gate.md` | ✅ |
| Handoff | `docs/handoffs/phase-03-handoff.md` | ✅ |

## 6. Következő 5 lépés

1. **A tulajdonos átnézi a kapu döntéseit** (`D-045`…`D-052`), különösen a `D-045` (minimum 6000.6), a `D-046` (Reload Doctor no-go) és a `D-051` (sorrend) pontot. Eltérés esetén új döntés váltja fel őket.
2. **P05 indítása** új chatben, a `docs/handoffs/phase-03-handoff.md` indító promptjával.
3. **P05 0. lépése:** K-09 javítása (`D-052`) bukó teszttel a Unity 7-en, `Sandbox/Unity7`, `"unity": "6000.6"`.
4. **A fájdalomnapló vagy a top 3 időrabló** a saját játékból (U-01), mert ez dönti el a P05 Workflow-sorrendjét.
5. **A Unity 7 Preview figyelése** **[SZOLGÁLTATÓFÜGGŐ]**: megjelenéskor a P03 Unity 7-es spike-jainak megismétlése.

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

## 8. Unity-verzióhelyzet (2026-11-28) **[SZOLGÁLTATÓFÜGGŐ]**

| Verzió | Állapot | Jelentőség a Nexylnek |
|---|---|---|
| Unity 6.3 LTS | Támogatott 2027 decemberéig; a legfrissebb 6000.3.29f1 | **Nem célverzió** (`D-045`) |
| **Unity 6.6** | Aktuális Update release (helyben: 6000.6.11f1, a legfrissebb, S-34) | **Minimum verzió** (`D-045`) és a Sandbox verziója |
| Unity 6.7 LTS | Béta (6000.7.0b11), bejelentett LTS, dátum nélkül | A megjelenése után a CI-mátrix „legújabb” eleme; a minimum felülvizsgálata a P08 elején |
| Unity 7.0 | Alpha (helyben és a legfrissebb: 7000.0.0a22); Preview 2026 decemberére, teljes kiadás 2027 Q1-re bejelentve | Tájékoztató; a P03 mérése szerint a K-09…K-11 javítása kell (P05) |

Források: `DATA_SOURCES.md` S-02, S-15, S-17, S-31, S-34.
