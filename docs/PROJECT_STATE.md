# Nexyl – Projektállapot

| | |
|---|---|
| **Utolsó frissítés** | 2026-11-28 |
| **Aktuális fázis** | PHASE 02 – Fejlesztői alapok és toolchain (**kész**, bizonyítékokkal: `docs/phases/phase-02-foundations-toolchain.md`) |
| **Következő fázis** | PHASE 03 – Technikai spike-ok és döntési kapu (indítás: `docs/handoffs/phase-02-handoff.md`) |
| **Repó** | `https://github.com/monolithdragon/nexyl-unity` (nyilvános, de nem nyílt forrású: minden jog fenntartva, `D-043`), ág: `main` |
| **Kódbázis** | `com.nexyl.core` 0.1.0 (tag: `com.nexyl.core/v0.1.0`), `com.nexyl.serialization` 0.1.0 (csak a generátor-váz), `Sandbox/UnityLatest`, `src/` (dotnet), `tools/` |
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

A Nexyl egy saját, harmadik féltől független Unity fejlesztői framework (editor-eszközök és vékony runtime-alap). Elsősorban a tulajdonos saját játékfejlesztését gyorsítja, másodsorban ingyenes és fizetős Asset Store-termékek alapja.

## 2. Vízió és a siker definíciója

**Vízió:** egy Unity 6.3 LTS-től Unity 7-ig stabil, egymásra épülő eszközkészlet, amelyben az inspector, a projektbeállítás, a munkafolyamat-eszközök és a gráf-runtime egy közös magra és egy közös parancsrétegre épül. Ugyanezek a parancsok emberből (menü, gomb) és AI-ügynökből (CLI, JSON) is hívhatók.

| # | Sikerkritérium | Mérés | Határidő |
|---|---|---|---|
| S1 | A Nexyl a saját játékfejlesztés napi eszköze | A fájdalomnapló 5 legnagyobb időrablójából legalább 3 megszűnik vagy legalább felére csökken | P05 vége + 4 hét |
| S2 | Nincs adatvesztés | 0 adatvesztéses incidens a saját szerializálóval; minden formátumváltozásnak van migrációs tesztje | P10-től folyamatosan |
| S3 | Tiszta konzol | 0 hiba és 0 figyelmeztetés Nexyl-tartalomból minden támogatott Unity-verzión | minden kiadásnál |
| S4 | Az első nyilvános termék időben jelenik meg | A Reload Doctor kiadása a Unity 7 teljes kiadása előtt **[SZOLGÁLTATÓFÜGGŐ]** (Unity jelenlegi terve: 2027 Q1) | P04 vége |
| S5 | A fizetős zászlóshajó megjelenik | Graph Runtime és az első vertikális modul az Asset Store-on | P09 vége |

## 3. Készültség

| Terület | Állapot | Készültség |
|---|---|---|
| Tervezés (P01) | Kész (a „Javasolt” döntések ellen nincs kifogás, `D-024`) | 100% |
| Fejlesztői alapok (P02) | Kész, a 8 befejezési feltétel bizonyítékkal teljesül; a 6.3 LTS-pótlás a P03 0. lépése (`D-036`) | 100% |
| Piackutatás | Tervezet (2026-11), validálás a P03-ban | 80% |
| Technikai spike-ok | Nem indult (P03) | 0% |
| Repo, CI, toolchain | Kész: zöld CI a `main` ágon, 6 ellenőrző szkript | 100% |
| `com.nexyl.core` | 0.1.0: FR-CORE-01…05 | MVP-mag kész (a parancsréteg, FR-CORE-06, a P04-ben jön) |
| `com.nexyl.serialization` | 0.1.0: csak a generátor-váz | Toolchain kész, a szerializáló a P10-ben jön |
| Nyilvános kiadás | Nincs | 0% |

## 4. Aktuális állapot (2026-11-28, a P02 végén)

### 4.1 Fejlesztői környezet (felmérés: P02-T01)
| Elem | Érték |
|---|---|
| Gép | Windows 11 Pro 10.0.26300, i7-9750H (6 mag / 12 szál), 15,9 GB RAM, NVMe SSD, GTX 1650 |
| Unity | 6000.6.11f1 (Windows IL2CPP és Android), 7000.0.0a22 (Windows IL2CPP). **6.3 LTS nincs telepítve** (`D-036`; legfrissebb: 6000.3.29f1). Unity Hub 4.0 (MSIX); a licenc Personal |
| Toolchain | .NET SDK 10.0.404, git 2.56.1, gh 2.103.3, Windows PowerShell 5.1 (pwsh 7 nincs, `D-037`), Visual Studio Community 2026 C++-szal, Windows SDK 10.0.28000 |

### 4.2 Mi van a repóban
```
Packages/com.nexyl.core            0.1.0  FR-CORE-01..05, 4 asmdef, Documentation~
Packages/com.nexyl.serialization   0.1.0  generátor-DLL (Runtime/Analyzers), 3 asmdef
Sandbox/UnityLatest                6000.6.11f1, domain reload KI, IL2CPP, .NET Standard 2.1
src/                               Nexyl.Pure, Nexyl.Serialization.Generator, 2 tesztprojekt, Nexyl.sln
tools/                             run-unity-tests, build-generators, build-il2cpp-smoke,
                                   verify-clean-import, verify-pure-isolation, verify-warnings-as-errors
.github/workflows/ci-dotnet.yml    L0-L2, Linux, SHA-ra pinelt Actions
```

### 4.3 Tesztek
- **dotnet:** 89 (82 L1 és 7 L2), lokálisan és a CI-ben zöld.
- **Unity:** 22 (17 EditMode és 5 PlayMode), zöld; mellettük 3 teljesítményteszt külön kategóriában.

### 4.4 Rögzített tulajdonosi döntések
- `D-001`: a Nexyl Inspector a teljes Odin-modellt követi, saját szerializációval.
- `D-002`: a szállított csomagokban nincs harmadik féltől származó függőség.
- `D-036`: a P02 a telepített eszközökkel dolgozik.
- `D-043`: a repó nyilvános.

## 5. Az aktuális fázis (P02) szállítandói

| Szállítandó | Hely | Állapot |
|---|---|---|
| Repo-alap (`.gitignore`, `.gitattributes`, `.editorconfig`, `global.json`, README, LICENSE) | gyökér | ✅ |
| Kódolási szabványok | `docs/CODING_STANDARDS.md` | ✅ |
| `com.nexyl.core` váz és FR-CORE-01…05 | `Packages/com.nexyl.core` | ✅ |
| `com.nexyl.serialization` váz és generátor-toolchain | `Packages/com.nexyl.serialization`, `src/Nexyl.Serialization.Generator` | ✅ |
| Sandbox | `Sandbox/UnityLatest` | ✅ (a `Unity63LTS` a P03-ban) |
| dotnet-tesztinfra | `src/` | ✅ |
| Unity-tesztfuttató és ellenőrző szkriptek | `tools/` | ✅ |
| CI | `.github/workflows/ci-dotnet.yml` | ✅ |
| Teljesítmény-referencia | `phase-02` dokumentum, 6. fejezet | ✅ |
| UPM git-próba | `A-14` igazolva | ✅ |
| Fázisleírás és handoff | `docs/phases/phase-02-foundations-toolchain.md`, `docs/handoffs/phase-02-handoff.md` | ✅ |

## 6. Következő 5 lépés

1. **P03 indítása** új chatben, a `docs/handoffs/phase-02-handoff.md` indító promptjával.
2. **P03 0. lépése (6.3 LTS-pótlás, `R-24`):** a tulajdonos engedélyével telepíteni a Unity 6000.3.x LTS-t a Windows IL2CPP modullal. Utána létrehozni a `Sandbox/Unity63LTS`-t, és lefuttatni rajta a `tools/` ellenőrző szkriptjeit.
3. A fájdalomnapló indítása a saját játékon, ha még nem indult el (2 hét, a sablon a `phase-01` dokumentumban van). A kiértékelés a P03 kapuján történik.
4. A Unity 7 Preview megjelenésének figyelése **[SZOLGÁLTATÓFÜGGŐ]** (P03 1., 3. és 5. spike).
5. A P03 kapuján: a `D-005` (a játék a 6.6+-on fut, `A-12`), a `D-008` és a `D-025` lezárása.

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

## 8. Unity-verzióhelyzet (2026-11-28) **[SZOLGÁLTATÓFÜGGŐ]**

| Verzió | Állapot | Jelentőség a Nexylnek |
|---|---|---|
| Unity 6.0 LTS | A támogatás 2026 októberében lejárt (Enterprise/Industry +1 év) | Nem célverzió |
| **Unity 6.3 LTS** | Támogatott 2027 decemberéig; a legfrissebb patch 6000.3.29f1 (2026-11-19, S-31) | **Minimum verzió** (`D-005`); a gépen nincs telepítve, igazolás a P03-ban |
| Unity 6.6 | Aktuális Update release (helyben: 6000.6.11f1) | **A P02 Sandbox verziója** (`D-036`); a saját játék is ezen fut (`A-12`) |
| Unity 6.7 LTS | Béta, bejelentett LTS, dátum nélkül | A 6.6-ot váltja a mátrixban, ha megjelenik |
| Unity 7.0 | Alpha 2026-10-05 óta (helyben: 7000.0.0a22); Preview 2026 decemberére, teljes kiadás 2027 Q1-re bejelentve | Tájékoztató CI-elem a Preview-tól (P03) |

Források: `DATA_SOURCES.md` S-02, S-15, S-17, S-31.
