# Nexyl – Projektállapot

| | |
|---|---|
| **Utolsó frissítés** | 2026-11-28 |
| **Aktuális fázis** | PHASE 01 – Követelmények és architektúra (**lezárásra kész, jóváhagyásra vár**) |
| **Következő fázis** | PHASE 02 – Fejlesztői alapok és toolchain |
| **Kódbázis** | nem létezik (0 sor alkalmazáskód; ez szándékos) |
| **Felelős** | a projekt tulajdonosa (1 fő, AI-támogatással) |

## Jelölések (minden dokumentumban azonos)

| Jelölés | Jelentés |
|---|---|
| **[FELTÉTELEZÉS]** | Dokumentált alapértelmezés. Érvényes, amíg a tulajdonos felül nem bírálja. |
| **[SZOLGÁLTATÓFÜGGŐ]** | Unity, Asset Store, GitHub vagy más külső fél döntésétől függ, előzetes értesítés nélkül változhat. |
| **[ELLENŐRIZENDŐ: Pxx]** | A megadott fázisban gyakorlati próbával vagy friss forrással igazolni kell. |
| `D-xxx`, `A-xx`, `R-xx`, `U-xx`, `B-xx` | Döntés, feltételezés, kockázat, ismeretlen, blokkoló (lásd `DECISIONS.md`, `KNOWN_ISSUES.md`). |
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
| Tervezés (P01) | Kész, jóváhagyásra vár | 100% |
| Piackutatás | Tervezet (2026-11), validálás a P03-ban | 80% |
| Technikai spike-ok | Nem indult (P03) | 0% |
| Repo, CI, toolchain | Nem létezik (P02) | 0% |
| Csomagok (core … graph) | Nem létezik | 0% |
| Nyilvános kiadás | Nincs | 0% |

## 4. Kiinduló állapot (felmérés: 2026-11-28)

- **Munkakönyvtár:** üres. Nincs git-repo, nincs Unity-projekt, nincs kód.
- **Projektdokumentumok, amelyek ezt a fázist megelőzték:**
  - `claude/nexyl-piackutatas-2026-11.md`: piaci rések, versenytársak, javasolt termékstratégia. Továbbra is érvényes forrás.
  - `claude/nexyl-architektura.md`: korábbi architektúra-tervezet. **Ezt a `docs/ARCHITECTURE.md` váltja fel.** A tervezet minden érvényes eleme átkerült, ellentmondás esetén a `docs/` mappa az irányadó.
- **Rögzített tulajdonosi döntések (korábbi beszélgetésből):** a Nexyl Inspector a teljes Odin-modellt követi saját szerializációval (`D-001`). A szállított csomagokban nincs harmadik féltől származó függőség (`D-002`). A cél egy teljes ökoszisztéma: inspector, hierarchy, játékprogramozási segédek, projektbeállító eszközök.
- **Korábbi chat-tartalom:** nem elérhető. Ezek a dokumentumok az egyetlen igazságforrások.

## 5. Az aktuális fázis (P01) szállítandói

| Szállítandó | Fájl | Állapot |
|---|---|---|
| Projektállapot | `docs/PROJECT_STATE.md` | ✅ |
| Termékcél, felhasználói folyamatok, követelmények (MVP / később / opcionális) | `docs/REQUIREMENTS.md` | ✅ (kiegészítő dokumentum) |
| Architektúra, technológiai terv, keresztmetszeti szempontok, teszt- és kiadási stratégia | `docs/ARCHITECTURE.md` | ✅ |
| Döntési napló és feltételezések | `docs/DECISIONS.md` | ✅ |
| Roadmap elfogadási feltételekkel | `docs/ROADMAP.md` | ✅ |
| Adatforrások és licencek | `docs/DATA_SOURCES.md` | ✅ |
| Fogalomtár és adatdefiníciók | `docs/DATA_DICTIONARY.md` | ✅ |
| Kockázatok, ismeretlenek, blokkolók | `docs/KNOWN_ISSUES.md` | ✅ |
| Kezdőbarát fázisleírás | `docs/phases/phase-01-requirements-architecture.md` | ✅ |
| Átadás a következő chatnek | `docs/handoffs/phase-01-handoff.md` | ✅ |

**P01 befejezési feltétele:** a tulajdonos átnézi és jóváhagyja a `DECISIONS.md` „Javasolt” státuszú döntéseit, vagy jelzi az eltéréseket. Jóváhagyás hiányában a javasolt döntések alapértelmezésként érvényesek (lásd `D-024`).

## 6. Következő 5 lépés

1. A tulajdonos átnézi a `DECISIONS.md` fájlt (kb. 20 perc), és megválaszolja a nem blokkoló kérdéseket (`docs/handoffs/phase-01-handoff.md`, 6. fejezet).
2. A fejlesztői gépre felkerül a Unity 6.3 LTS, a .NET 10 SDK, a Git és egy IDE (Rider vagy Visual Studio). **[FELTÉTELEZÉS]** `A-05`
3. A tulajdonos elindítja a fájdalomnaplót a saját játékán (2 hét, a sablon a `phase-01` dokumentumban van). Ezzel párhuzamosan fut a P02.
4. Új chatben indul a PHASE 02, a handoff-dokumentumban szereplő indító prompttal.
5. A P03-ban, a Unity 7 Preview megjelenése után **[SZOLGÁLTATÓFÜGGŐ]**, lefutnak a technikai spike-ok és a döntési kapu.

## 7. Dokumentumtérkép

| Fájl | Mire való | Mikor olvasd |
|---|---|---|
| `CLAUDE.md` (a repó gyökerében; a projektben `repo-root/CLAUDE.md`) | Állandó AI-munkaszabályok, parancsok, „soha” lista | Minden munkamenet elején (a Claude Code automatikusan betölti) |
| `PROJECT_STATE.md` | Hol tartunk, mi következik | Minden chat elején |
| `REQUIREMENTS.md` | Mit építünk és kinek, MVP-határok | Funkció tervezésekor |
| `ARCHITECTURE.md` | Hogyan építjük: rétegek, függőségek, adatfolyam, szabályok | Kódírás előtt, kötelezően |
| `DECISIONS.md` | Miért így döntöttünk; feltételezések | Ha egy szabály indoklása kell, vagy új döntés születik |
| `ROADMAP.md` | Fázisok, határok, befejezési feltételek | Fázis indításakor és zárásakor |
| `DATA_SOURCES.md` | Honnan tudjuk, amit tudunk; licencek | Ha egy tény ellenőrzése kell |
| `DATA_DICTIONARY.md` | Fogalmak, azonosítók, adatszerkezetek | Elnevezéskor és adatmodellezéskor |
| `KNOWN_ISSUES.md` | Mi ronthatja el; mi nem ismert még | Fázis indításakor és tervezéskor |
| `phases/` | Fázisonkénti, kezdőbarát leírás | A fázis során |
| `handoffs/` | Átadás a következő chatnek | Új chat indításakor, elsőként |

## 8. Unity-verzióhelyzet (2026-11-28) **[SZOLGÁLTATÓFÜGGŐ]**

| Verzió | Állapot | Jelentőség a Nexylnek |
|---|---|---|
| Unity 6.0 LTS | A támogatás 2026 októberében lejárt (Enterprise/Industry +1 év) | Nem célverzió |
| **Unity 6.3 LTS** | Támogatott 2027 decemberéig | **Minimum verzió** (`D-005`) |
| Unity 6.6 | Aktuális Update release | A CI-mátrix „legújabb támogatott” eleme |
| Unity 6.7 LTS | Béta, bejelentett LTS, dátum nélkül | A 6.6-ot váltja a mátrixban, ha megjelenik |
| Unity 7.0 | Alpha 2026-10-05 óta (CoreCLR editor, egyelőre C# 9 / .NET Standard 2.1); Preview 2026 decemberére, teljes kiadás 2027 Q1-re bejelentve | Tájékoztató (nem blokkoló) CI-elem a Preview-tól |

Források: `DATA_SOURCES.md` S-02, S-15, S-17.
