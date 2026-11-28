# PHASE 01 – Követelmények és architektúra
### Kezdőbarát útmutató, lépésről lépésre

Dátum: 2026-11-28 · Állapot: lezárásra kész · Következő: PHASE 02

---

## 1. Mi ez a fázis, és miért nincs még kód?

Házat sem kezdünk falazással: előbb tervrajz készül. A tervrajz megmondja, hány szoba lesz, hol mennek a vezetékek, és mit **nem** építünk meg. A PHASE 01 a Nexyl tervrajza.

Ebben a fázisban azért nem írunk kódot, mert:
- a rossz alapra írt kódot később drága kidobni;
- a Unity éppen nagy átalakításon megy át (Unity 7, új .NET-futtatókörnyezet), és ezt az alapnál kell figyelembe venni;
- a munka több külön AI-chatben fog folyni, és egy új chat nem látja a korábbiakat. Csak a dokumentumokra támaszkodhat.

## 2. Mit csináltunk, lépésről lépésre

| # | Lépés | Miért fontos |
|---|---|---|
| 1 | **Felmértük, mi van már meg.** A munkakönyvtár üres volt; két korábbi tervezet létezett (piackutatás, architektúra). | Nem kezdünk elölről, de ellenőrizzük, mi érvényes még. |
| 2 | **Megfogalmaztuk a valódi célt.** A framework a játékfejlesztést szolgálja, nem fordítva. | Ez a legnagyobb kockázat ellen véd: hogy a framework elveszi az időt a játéktól. |
| 3 | **Leírtuk, kik és hogyan fogják használni** (9 felhasználói folyamat). | A funkciók valódi munkafolyamatokból jönnek, nem ötletlistából. |
| 4 | **Szétválogattuk a követelményeket:** MVP, később, opcionális. | Így tudjuk, mi az a legkisebb csomag, ami már értéket ad. |
| 5 | **Ellenőriztük a Unity hivatalos dokumentációját** (rendszerkövetelmények, C#-szint, source generator, csomagformátum, Unity 7, Asset Store-szabályok). | Egy friss szabály már most kihat a tervre: az Asset Store tiltja a belső Unity API-k reflection-használatát, és a Unity 6.6-tól megköveteli a domain reload nélküli működést. |
| 6 | **Megterveztük az architektúrát:** rétegek, csomagok, függőségi szabályok, adatfolyam. | Ez dönti el, hogy a rendszer bővíthető marad-e. |
| 7 | **Rögzítettük a keresztmetszeti szabályokat:** naplózás, cache, offline működés, biztonság, tesztelés, kiadás. | Ezeket utólag beépíteni a legdrágább. |
| 8 | **Döntési naplót és kockázatlistát készítettünk.** Minden bizonytalanság jelölve van. | Később is látszik, miért döntöttünk így, és mi változhat. |
| 9 | **Roadmapet készítettünk 12 fázissal**, mindegyiknek céllal, határral és befejezési feltétellel. | Minden fázis végén egyértelmű, hogy kész-e. |
| 10 | **Átadó dokumentumot írtunk a következő chatnek.** | A PHASE 02 a beszélgetés ismerete nélkül is indulhat. |

## 3. A legfontosabb fogalmak egyszerűen

| Fogalom | Egyszerűen |
|---|---|
| **UPM-csomag** | A Unity „bővítménycsomagja”. A Nexyl több ilyenből áll (pl. `com.nexyl.core`). |
| **asmdef** | Egy fájl, amely megmondja, melyik kód egy egységet alkot, és mire hivatkozhat. Ezzel zárjuk ki például, hogy a játék kódja editor-kódra hivatkozzon. |
| **Runtime és Editor kód** | A runtime kód a kész játékba kerül; az editor kód csak a Unity szerkesztőben fut. |
| **LTS** | Long Term Support: két évig javított Unity-verzió. A Nexyl minimuma a 6.3 LTS. |
| **Domain reload → code reload** | Eddig a Unity minden play mode-indításkor mindent újratöltött, és a statikus változók maguktól kinullázódtak. A Unity 7-ben ez megszűnik, ezért a statikus változókat nekünk kell rendben tartani. Ezt a problémát célozza a Reload Doctor termék. |
| **Source generator** | Fordításkor kódot író program. A Nexyl saját szerializálója ezzel lesz gyors és IL2CPP-biztos. |
| **IL2CPP** | A Unity C++-ra fordító backendje (mobil, konzol). Itt a reflection korlátozott, ezért kell a kódgenerálás. |
| **EditMode- és PlayMode-teszt** | Automatikus tesztek a Unity szerkesztőben, illetve játék közben. |
| **CI** | Automatikus ellenőrzés minden feltöltés után (GitHub Actions). |
| **Dry-run** | Próbafuttatás: megmutatja, mit tenne a parancs, de nem változtat semmin. |

## 4. Hogyan olvasd a dokumentumokat (kb. 45 perc)

1. `PROJECT_STATE.md` (5 perc): hol tartunk.
2. `REQUIREMENTS.md` 1–4. fejezet (10 perc): mit és kinek építünk.
3. `DECISIONS.md` 1. fejezet, az index (10 perc): **itt kell jóváhagynod vagy módosítanod a „Javasolt” döntéseket.**
4. `ROADMAP.md` 1. fejezet és P02 (10 perc): mi jön.
5. `KNOWN_ISSUES.md` 1–2. fejezet (5 perc): mi ronthatja el.
6. `ARCHITECTURE.md` (5 perc átfutás): ezt főleg a fejlesztő AI fogja használni.

## 5. A 10 legfontosabb döntés egyszerű nyelven

1. **Unity 6.3 LTS a minimum**, és mindig a legújabb verzión is tesztelünk (`D-005`).
2. **Nincs külső függőség** a csomagokban; fejlesztői eszközökben megengedett (`D-002`, `D-003`).
3. **Csak a Unity hivatalos, publikus API-ját használjuk.** Ez stabilabb, és az Asset Store is megköveteli (`D-010`).
4. **A kód Unity 7-re kész:** domain reload nélkül is helyesen működik (`D-011`, `D-012`).
5. **Közös parancsréteg:** ugyanaz a parancs fut menüből, gombból, tesztből és AI-ügynökből (`D-009`).
6. **Két szinten tesztelünk:** a Unity-független logikát Unity-licenc nélkül, gyorsan; a többit a Unity tesztkeretével (`D-014`).
7. **Minden offline működik**, nincs telemetria (`D-018`).
8. **Biztonság:** a fájlokból beolvasott adat nem futtathat kódot, és nem írhat a projekten kívülre (`D-019`).
9. **Az első nyilvános termék az ingyenes Reload Doctor**, a Unity 7 teljes kiadása előtt (P04).
10. **A fizetős Graph Runtime** az első verzióban a Unity saját szerializációját használja, hogy az ügyfél adatai biztonságban legyenek (`D-020`).

## 6. Teendőid most

- [ ] Nézd át a `DECISIONS.md` indexét. Ha valamivel nem értesz egyet, jelezd a következő chat elején. Ha nem jelzel semmit, a javasolt döntések érvényesek.
- [ ] Válaszolj, amire tudsz (egyik sem blokkoló): operációs rendszer, heti időkeret, Unity-licenc típusa, GitHub-fiók, a saját játék adatai (műfaj, Unity-verzió, csapatméret).
- [ ] Telepítsd: Unity Hub és **Unity 6.3 LTS** (a legújabb patch), **.NET 10 SDK**, **Git**, **PowerShell 7**, és egy IDE (JetBrains Rider vagy Visual Studio).
- [ ] Hozz létre egy **privát GitHub-repót** `nexyl` néven (még üresen).
- [ ] **Indítsd el a fájdalomnaplót** a saját játékodon (2 hét, lásd lent).
- [ ] Nyiss **új chatet** ebben a projektben, és másold be a `docs/handoffs/phase-01-handoff.md` 10. fejezetének indító promptját.

## 7. Fájdalomnapló-sablon

Minden alkalommal, amikor az editorban ismétlődő vagy idegesítő munkát végzel, írj egy sort:

| Dátum | Mit csináltam | Mennyi idő (perc) | Hányadszor | Mi lenne az ideális? | Kategória |
|---|---|---|---|---|---|
| 2026-12-03 | Kézzel írtam be egy tag nevét stringként, elgépeltem | 15 | 3. | Típusbiztos konstans | Workflow |
| … | … | … | … | … | Inspector / Hierarchy / Setup / Workflow / Egyéb |

Két hét után összesítjük: a legtöbb időt elvivő 5 tétel dönti el a P05 sorrendjét.

## 8. A PHASE 01 elfogadási feltételeinek ellenőrzése

| Feltétel | Teljesül | Bizonyíték |
|---|---|---|
| Nincs kód, csak tervezési fájlok | ✅ | Csak `docs/*.md` fájlok készültek |
| Elég konkrét a PHASE 02 indításához | ✅ | `ROADMAP.md` P02 és `handoffs/phase-01-handoff.md` (feladatlista elfogadási feltételekkel) |
| Minden bizonytalan vagy szolgáltatófüggő feltételezés jelölve | ✅ | `[FELTÉTELEZÉS]`, `[SZOLGÁLTATÓFÜGGŐ]`, `[ELLENŐRIZENDŐ]` jelölések; `DECISIONS.md` 3. fejezet (A-01…A-20) |
| A roadmap minden fázisának van célja, határa és befejezési feltétele | ✅ | `ROADMAP.md` P01–P12 |
