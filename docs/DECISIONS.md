# Nexyl – Döntési napló

Formátum: könnyített ADR. Az új döntés a táblázat végére és a részletek közé kerül. Döntést nem törlünk: ha megváltozik, **Felváltva** státuszt kap, és hivatkozik az utódjára.

**Státuszok**
- **Elfogadva:** a tulajdonos kifejezetten jóváhagyta.
- **Javasolt:** alapértelmezés. Érvényes és követendő, amíg a tulajdonos felül nem bírálja (`D-024`).
- **Nyitott:** döntés kell, határidővel. Addig az ott megadott alapértelmezés él.
- **Felváltva:** már nem érvényes.

Jelölések: lásd `PROJECT_STATE.md`.

## 1. Index

| ID | Dátum | Cím | Státusz |
|---|---|---|---|
| D-001 | 2026-11-28 | Nexyl Inspector: C modell (teljes Odin-modell saját szerializációval) | Elfogadva |
| D-002 | 2026-11 | A szállított csomagokban nincs harmadik féltől származó függőség | Elfogadva |
| D-003 | 2026-11-28 | A fejlesztői eszközökben megengedett harmadik féltől származó eszköz | Javasolt |
| D-004 | 2026-11-28 | Dogfooding-szabály és fájdalomnapló | Javasolt |
| D-005 | 2026-11-28 | Minimum Unity 6.3 LTS, CI-mátrix | Felváltva (`D-045`) |
| D-006 | 2026-11-28 | Nyelvi szint: C# 9, .NET Standard 2.1 API | Javasolt |
| D-007 | 2026-11-28 | Monorepo, csomagonkénti SemVer, belső terjesztés git URL-lel | Javasolt |
| D-008 | 2026-11-28 | `com.nexyl.*` csomagnév munkanévként | Lezárva (`D-048`) |
| D-009 | 2026-11-28 | Saját parancsréteg, opcionális Unity Pipeline-adapter | Javasolt |
| D-010 | 2026-11-28 | Csak publikus Unity API | Javasolt |
| D-011 | 2026-11-28 | Domain reload nélkül helyes kód; életciklus-szolgáltatás | Javasolt |
| D-012 | 2026-11-28 | Unity 7-biztos API-tilalmak | Javasolt |
| D-013 | 2026-11-28 | Az inspector-attribútumok a `com.nexyl.inspector` runtime assemblyjében vannak | Javasolt (módosítja a korábbi tervezetet) |
| D-014 | 2026-11-28 | Kétszintű tesztelés (`dotnet test` és UTF), `Pure/` mappakonvenció | Javasolt |
| D-015 | 2026-11-28 | Saját vékony naplózási réteg | Javasolt |
| D-016 | 2026-11-28 | Cache-szabályok | Javasolt |
| D-017 | 2026-11-28 | Adattárolási helyek | Javasolt |
| D-018 | 2026-11-28 | Teljes offline működés, nincs telemetria | Javasolt |
| D-019 | 2026-11-28 | Biztonsági alapszabályok | Javasolt |
| D-020 | 2026-11 | Graph Runtime v1: `[SerializeReference]` | Javasolt (korábbi tervezetből) |
| D-021 | 2026-11 | A szerializáló opt-in, és csak azt kezeli, amit a Unity nem | Javasolt (korábbi tervezetből) |
| D-022 | 2026-11-28 | Editor UI: UI Toolkit | Javasolt |
| D-023 | 2026-11-28 | Dokumentáció nyelve | Javasolt **[FELTÉTELEZÉS]** |
| D-024 | 2026-11-28 | Fázisstruktúra; a javasolt döntések alapértelmezésként élnek | Javasolt |
| D-025 | 2026-11-28 | Terjesztési csatorna az első nyilvános kiadáshoz | Lezárva (`D-049`) |
| D-026 | 2026-11-28 | Unity-licenc stratégia a CI-hoz | Nyitott (alapértelmezés: A opció) |
| D-027 | 2026-11-28 | Az ingyenes csomagok licence | Nyitott (határidő: az első nyilvános kiadás előtt, `D-046`) |
| D-028 | 2026-11-28 | A csomagok a `Packages/` és az `Assets/` alól is működnek | Javasolt |
| D-029 | 2026-11-28 | Setup: projektmódosítás csak opt-in; csomagtelepítés nincs az Asset Store-buildben | Javasolt |
| D-030 | 2026-11-28 | Az AI-közreműködés közzététele az Asset Store-on | Javasolt (megfelelés) |
| D-031 | 2026-11 | Prefab override az 1. verzióban egész mező szintjén | Javasolt (korábbi tervezetből) |
| D-032 | 2026-11 | Source generator a runtime reflection helyett | Javasolt (korábbi tervezetből) |
| D-033 | 2026-11 | Szöveges, verziózott formátum stabil típusazonosítókkal | Javasolt (korábbi tervezetből) |
| D-034 | 2026-11 | Hierarchy: nincs saját ablak, adatvezérelt dekorátorok két backenddel | Javasolt (korábbi tervezetből) |
| D-035 | 2026-11 | Amit nem építünk meg (a Unity már megoldja, vagy telített a piac) | Javasolt (korábbi tervezetből) |
| D-036 | 2026-11-28 | P02 eszközkörnyezet: a telepített Unity 6000.6.11f1 és Windows PowerShell 5.1; a Sandbox a `Sandbox/UnityLatest` | Elfogadva (tulajdonos) |
| D-037 | 2026-11-28 | A `tools/` szkriptek Windows PowerShell 5.1 és PowerShell 7 alatt is futnak | Javasolt |
| D-038 | 2026-11-28 | A repó: privát `monolithdragon/nexyl-unity` | Felváltva (`D-043`) |
| D-039 | 2026-11-28 | Stabil hash: FNV-1a 64 bit UTF-8-on, fagyasztva | Javasolt |
| D-040 | 2026-11-28 | Naplózás: a sinkek a kódtartomány élettartamáig élnek, play mode-belépéskor csak a szintbeállítás resetelődik | Javasolt |
| D-041 | 2026-11-28 | A generátor-DLL helye a `Runtime/Analyzers/` mappa, a generátor maga is ellenőrzi a hivatkozást; a DLL reprodukálható | Javasolt (módosítja az `ARCHITECTURE.md` 11. fejezetét) |
| D-042 | 2026-11-28 | Figyelmeztetés = hiba: assemblynkénti `csc.rsp`, kiegészítve a tiszta import naplóelemzésével | Javasolt |
| D-043 | 2026-11-28 | A `monolithdragon/nexyl-unity` repó nyilvános; a licenc továbbra is „minden jog fenntartva” | Elfogadva (tulajdonos) |
| D-044 | 2026-11-28 | P03 környezet: nincs 6.3 LTS-telepítés, a T00 elhalasztva; a P03 indítókérdéseinek alapértelmezései | Elfogadva (tulajdonos) / Javasolt (alapértelmezések) |
| D-045 | 2026-11-28 | Minimum Unity 6000.6 minden csomagra; CI-mátrix 6.6 és a legújabb, a Unity 7 tájékoztató | Javasolt (P03 kapu; felváltja a `D-005`-öt) |
| D-046 | 2026-11-28 | Reload Doctor: no-go önálló nyilvános termékként; a P04 kimarad | Javasolt (P03 kapu) |
| D-047 | 2026-11-28 | Graph Toolkit: go; a Graph minimuma 6000.6; saját runtime-modell | Javasolt (P03 kapu) |
| D-048 | 2026-11-28 | Csomagnév: a `com.nexyl.*` belső munkanév; az Asset Store-on publisher-namespace; a „Nexyl” nem nyilvános márka | Javasolt (P03 kapu; lezárja a `D-008`-at) |
| D-049 | 2026-11-28 | Első nyilvános kiadás: a P09 fizetős terméke az Asset Store-on (UPM, ha a fizetős UPM elérhető, különben `.unitypackage`) | Javasolt (P03 kapu; lezárja a `D-025`-öt) |
| D-050 | 2026-11-28 | Első vertikális modul: dialógus- és narratívagráf (FR-GR-04), feltételesen | Javasolt (P03 kapu; a P08 elején megerősítendő) |
| D-051 | 2026-11-28 | Fázissorrend a P03 után: P05 → P06 → P07 → P08 → P09 → P10 → P11 → P12 | Elfogadva (tulajdonos, 2026-11-29, `D-057`) |
| D-052 | 2026-11-28 | A Nexyl saját statikus állapota a Unity statikus analyzereivel (UAL) összhangban: `[NoAutoStaticsCleanup]` | Javasolt (P03 kapu; megvalósítva P05-T01, típusszinten) |
| D-053 | 2026-11-28 | P05 indítás: az indítókérdések alapértelmezései, FR-CORE-09 nélkül, batchmode-os parancsfuttatás | Javasolt **[FELTÉTELEZÉS]** (a tulajdonos a tervet jóváhagyta, a kérdésekre nem válaszolt) |
| D-054 | 2026-11-28 | Setup: ScriptableObject-profil és beépített alapprofil; az FR-SET-04 és a `Merge` fájlmód nem készül el a P05-ben | Javasolt |
| D-055 | 2026-11-28 | `Sandbox/Unity7`: az `Assets/` másolata egyezőség-teszttel (nem közös csomag) | Javasolt (eltérés a P05 tervétől) |
| D-056 | 2026-11-28 | `SceneReference`: GUID és tárolt útvonal; frissítés paranccsal, build előtti figyelmeztetés, nincs szerializációs callback | Javasolt |
| D-057 | 2026-11-29 | P06 indítás: az indítókérdések válaszai és alapértelmezései | Elfogadva (tulajdonos: 2., 3.) / Javasolt **[FELTÉTELEZÉS]** (1.) |
| D-058 | 2026-11-29 | Inspector-mechanizmus publikus API-val (U-04): generált típusonkénti editor, fallback editor, `PropertyDrawer`-tartalék; konkrét vezérlők a `PropertyField` helyett | Javasolt (P06-T01 spike, bizonyítékkal) |
| D-059 | 2026-11-29 | Inspector C architektúra az 1. hullám hatókörével: generált típusonkénti editor, generált elrendezés, bővíthető `internal` pipeline | Elfogadva (tulajdonos) |
| D-060 | 2026-11-29 | Inspector C1 részletszabályai: multi-edit feltétel, OnValueChanged és Undo, vezérlőválasztás, beágyazott mezők, a generátor diagnosztikái, az első kirajzolás definíciója | Javasolt **[FELTÉTELEZÉS]** (6.); az 1. pont Elfogadva (`D-061` 3.) |
| D-061 | 2026-11-29 | P07 indítás: az indítókérdések válaszai (`file:` telepítés, multi-edit szabály, kifejezésnyelv A szint, a 2. hullám sorrendje) | Elfogadva (tulajdonos: 1–5.) / Javasolt **[FELTÉTELEZÉS]** (1.: a játék útvonala) |
| D-062 | 2026-11-29 | Inspector-kifejezésnyelv (FR-INS-07): A szintű nyelvtan, biztonsági korlátok, allokációmentes kiértékelés, NXL2008/2009 | Elfogadva (tulajdonos, a P07 tervével) |
| D-063 | 2026-11-29 | FR-INS-06 hatóköre: minimális `[ShowInInspector]` a P07-ben; statikus tagok csak olvashatóan; a statikus ablak és a listakeresés a P12-ben | Elfogadva (tulajdonos, a P07 tervével) |
| D-064 | 2026-11-29 | Nem szerializált tag írása Undo-val: rejtett `ScriptableObject`-proxy és `Undo.undoRedoEvent` | Elfogadva (tulajdonos, a P07 tervével); tartalék: csak olvasható |
| D-065 | 2026-11-29 | Beágyazott szerializált osztályok tagjai (P07-T04): osztály igen, struct, tömb- és listaelem nem; reflection-elrendezés; gomb, `ShowInInspector`, `OnValueChanged` csak a vizsgált típuson | Javasolt (eltérés a P07 tervétől) |

## 2. Részletek

### D-001 – Nexyl Inspector: C modell
- **Státusz:** Elfogadva (tulajdonos, 2026-11-28).
- **Döntés:** az inspector a teljes Odin-modellt követi: property tree, drawer-lánc, attribútum-processzorok, kifejezések, és saját szerializáció arra, amit a Unity nem tud (interfészek, generikusok, polimorf null, property-k).
- **Következmény:** a zászlóshajó kb. 2–3 hónappal később jön, mint egy könnyebb modellel. Ezt a `D-020` ellensúlyozza. Az inspector az `IValueSource` absztrakcióval a szerializáló előtt is használható (C1–C2).

### D-002 – Nincs harmadik féltől származó függőség a szállított csomagokban
- **Státusz:** Elfogadva (tulajdonos). **Hatókör:** a felhasználóhoz kerülő csomagok tartalma és `package.json`-függőségei.
- **Megengedett:** Unity Registry-csomagok (pl. Graph Toolkit, opcionálisan Pipeline). Aszinkron kódhoz a beépített `Awaitable` elég.
- **Indoklás:** kontroll, licenctisztaság, az Asset Store 5.2.c függőségi szabályával is összhangban van.

### D-003 – Fejlesztői eszközökben megengedett harmadik féltől származó eszköz
- **Státusz:** Javasolt. **Döntés:** csak fejlesztési időben, a csomagokba nem kerülve: .NET SDK, NuGet tesztkönyvtárak (NUnit, Roslyn-tesztkönyvtárak, MIT-licencűek), GitHub Actions, és opcionálisan közösségi Unity-aktiváló Action.
- **Indoklás:** saját tesztkeretet és CI-t írni nem ad üzleti értéket. A `D-002` célja a felhasználói függőségek kizárása, nem a fejlesztői eszközöké.
- **Feltétel:** permisszív licenc (MIT, BSD, Apache-2.0), rögzített verzió, és a csomagba semmi nem kerül belőle.

### D-004 – Dogfooding-szabály és fájdalomnapló
- **Döntés:** egy funkció akkor kerül be, ha a saját munkában legalább háromszor szükség volt rá, vagy szerepel a validált terméklistán. A Workflow-eszközök sorrendjét egy kéthetes fájdalomnapló dönti el (P02–P03 alatt, párhuzamosan).
- **Indoklás:** a legnagyobb kockázat a hatókör elszabadulása (`R-01`).

### D-005 – Minimum Unity 6.3 LTS, CI-mátrix
- **Státusz:** Felváltva (`D-045`, 2026-11-28, P03 kapu).
- **Döntés:** minden csomag minimuma 6.3 LTS (`"unity": "6000.3"`). A Graph magasabbat is kérhet, ha a GTK-spike ezt indokolja. CI-mátrix: 6.3 LTS és a legújabb támogatott verzió (most 6.6, majd 6.7 LTS), mindkettő blokkoló. A Unity 7 Preview tájékoztató.
- **Indoklás:** a 6.3 LTS 2027 decemberéig támogatott (S-02). A 6.0 LTS támogatása lejárt. A GTK 6.2+-t igényel (S-20). Az Asset Store 2022.3+-t vár (S-22).
- **Opciók:**
  | | A: csak 6.3 LTS | **B: 6.3 LTS és a legújabb (ajánlott)** | C: 6.3, 6.6, 6.7 és 7 |
  |---|---|---|---|
  | Előny | Leggyorsabb CI | Lefedi az LTS-t és a jövőt; elkapja az obsolete-figyelmeztetéseket (2.5.i) | Teljes lefedettség |
  | Hátrány | A legújabb verzió hibái későn derülnek ki | Kétszeres CI-idő | 3–4-szeres CI-idő, nagy karbantartási teher |
  | Kockázat | Asset Store-elutasítás (obsolete-figyelmeztetés) | Alacsony | Egy főnek fenntarthatatlan |

### D-006 – Nyelvi szint: C# 9, .NET Standard 2.1 API
- **Döntés:** C# 9, a 6.3-ban nem támogatott elemek nélkül (S-03). Csak .NET Standard 2.1 API-k. A dotnet-projektek `LangVersion` beállítása 9.
- **Következmény:** a Unity 7 .NET 10 / C# 14 támogatása után új döntés kell; addig nincs nyelvi elágazás.

### D-007 – Monorepo, csomagonkénti SemVer
- **Döntés:** egy repó, a `Packages/com.nexyl.*` mappákkal. Minden csomagnak saját verziója és CHANGELOG-ja van. Belső fogyasztás: git URL, `path` és tag (`A-14`).
- **Megerősítve (2026-11-28, P02-T13):** a git URL `?path=` és `#<csomag>/v<semver>` formában működik (`A-14`).
- **Indoklás:** egy főnek egy repó a legolcsóbb. Az atomikus, csomagokon átívelő változások így egyszerűek.

### D-008 – `com.nexyl.*` munkanév
- **Státusz:** Lezárva (`D-048`, 2026-11-28). Eredetileg: Nyitott, határidő a P03 kapu.
- **Kontextus:** az Asset Store UPM-ben a technikai név `com.publisher.product[.package]` alakú. A publisher-namespace a publisher domainjének fordított DNS-alakja, és a mappanévnek meg kell egyeznie a `package.json` `name` mezőjével (S-24). A `com.nexyl` a `nexyl.com` domainre utal. Ennek elérhetősége és birtoklása nem ismert (`U-12`).
- **Opciók:**
  | | A: marad a `com.nexyl.*` | **B: termék-namespace a publisher alatt (ajánlott, ha UPM-en publikálunk)** | C: két név (belső és Asset Store) |
  |---|---|---|---|
  | Előny | Nincs munka | Megfelel az Asset Store-szabálynak | Rugalmas |
  | Hátrány | Csak a `nexyl.com` birtoklásával érvényes az Asset Store-on | Átnevezés a P03-ban (olcsó, mert még nincs külső fogyasztó) | Kettős karbantartás, zavaros |
- **Alapértelmezés addig:** `com.nexyl.*`.

### D-009 – Saját parancsréteg, opcionális Pipeline-adapter
- **Döntés:** a Core saját parancsabsztrakciót ad (azonosító, argumentumok, dry-run, eredmény, JSON). A `[CliCommand]`-integráció külön levél-assemblyben van, és csak akkor fordul, ha a `com.unity.pipeline` telepítve van (S-07, S-18).
- **Indoklás:** a Pipeline kísérleti csomag, és a parancsnév-konvenciója a 0.9.0-exp.1-ben már változott. Kemény függőség ezért törékeny lenne, és a `D-002` szellemével is ütközne.

### D-010 – Csak publikus Unity API
- **Döntés:** belső editor API-t reflectionnel nem érünk el. Kivétel csak külön ADR-rel lehet, elszigetelve, tartalék úttal, és Asset Store-terjesztésben soha.
- **Indoklás:** az Asset Store 2.5.g ezt tiltja (S-22), és a belső API a verziók között a leggyakoribb törési pont.
- **Következmény:** az Odin-szintű inspector egyes trükkjei nem érhetők el. A mechanizmust a P06 spike-ja rögzíti (`U-04`, `R-06`).

### D-011 – Domain reload nélkül helyes kód
- **Döntés:** a Nexyl-kód code reload és Fast Enter Play Mode mellett is helyes. Statikus állapot csak regisztrált resettel létezhet (FR-CORE-03, `ARCHITECTURE.md` 8.7). A Sandbox mindig domain reload nélkül fut.
- **Indoklás:** a Unity 7-ben nincs domain reload, és a statikus változók nem nullázódnak (S-14). Az Asset Store a 6.6-tól megköveteli (2.5.h).

### D-012 – Unity 7-biztos API-tilalmak
- **Döntés:** az `ARCHITECTURE.md` 6. fejezetének táblázata kötelező. Később saját analyzer kényszeríti ki.

### D-013 – Az inspector-attribútumok helye
- **Döntés:** az attribútumok a `com.nexyl.inspector` csomag `Nexyl.Inspector` runtime assemblyjében vannak, `[Conditional("UNITY_EDITOR")]` jelöléssel. **Ez módosítja** a korábbi tervezetet, amely a `com.nexyl.core`-ba tette őket.
- **Indoklás:** így a Core vékony marad, és az attribútumok az őket értelmező inspectorral együtt verziózódnak.

### D-014 – Kétszintű tesztelés, `Pure/` mappakonvenció
- **Döntés:** a Unity-független logika a `Runtime/Pure/` és `Editor/Pure/` mappákba kerül. Ezeket a `dotnet test` Unity-licenc nélkül futtatja a CI-ban. A Unity-függő részeket a UTF teszteli. Részletek: `ARCHITECTURE.md` 9.
- **Indoklás:** a CI így a Unity-licenc kérdésének (`D-026`) eldőlése előtt is valódi védelmet ad, és a tiszta logika gyorsan tesztelhető.

### D-015 – Saját vékony naplózási réteg
- **Döntés:** `NexylLog` szintekkel, kategóriákkal, valamint Console-, fájl- és memória-sinkkel (`ARCHITECTURE.md` 8.1). A Console alapból csak Warning és Error szintet kap.

### D-016 – Cache-szabályok
- **Döntés:** `ARCHITECTURE.md` 8.3. A lényeg: a cache újraszámolható és bármikor törölhető, a kulcsa stabil hash, és a memória-cache-t kódkiürítés előtt üríteni kell.

### D-017 – Adattárolási helyek
- **Döntés:** `ARCHITECTURE.md` 8.4. Az `EditorPrefs`-et projekt-specifikus adatra nem használjuk.

### D-018 – Teljes offline működés, nincs telemetria
- **Döntés:** egyetlen csomag sem kezdeményez hálózati kapcsolatot. Jövőbeli hálózati funkció csak opt-in lehet, külön assemblyben.

### D-019 – Biztonsági alapszabályok
- **Döntés:** `ARCHITECTURE.md` 8.6: allowlist-alapú típusfeloldás, útvonal-validáció, deklaratív profilok, korlátozott kifejezésnyelv, dry-run alapértelmezés destruktív parancsoknál, titkok kezelése.

### D-020 – Graph Runtime v1: `[SerializeReference]`
- **Döntés:** a fizetős termék első verziója Unity-szerializációt használ. Saját szerializálóra csak akkor váltunk, ha az már hónapok óta stabilan fut a saját játékban.
- **Indoklás:** a fizetős ügyfél adatai nem lehetnek kísérleti formátumban.

### D-021 – A szerializáló opt-in
- **Döntés:** a `NexylBehaviour` és a `NexylScriptableObject` alaposztályon keresztül működik. Minden, amit a Unity tud, Unity-szerializációban marad, így a prefab, az Undo és a merge működik.

### D-022 – Editor UI: UI Toolkit
- **Döntés:** az új editor UI UI Toolkitben készül. IMGUI csak ott, ahol a Unity API megköveteli. A logika tiszta C# osztályokban van.

### D-023 – Dokumentáció nyelve **[FELTÉTELEZÉS]** `A-13`
- **Döntés:** a belső tervezési dokumentumok (`docs/`) magyarok. A kód, az azonosítók, a kommentek, az editor UI és a publikus dokumentáció (`Documentation~`) angol.

### D-024 – Fázisstruktúra és a javasolt döntések érvénye
- **Döntés:** a `ROADMAP.md` 12 fázisa érvényes. Minden fázis handoff-dokumentummal zárul. A „Javasolt” döntések jóváhagyás nélkül is alapértelmezésként érvényesek. Eltérést a tulajdonos jelez, és az új döntés felváltja a régit.

### D-025 – Terjesztési csatorna az első nyilvános kiadáshoz
- **Státusz:** Lezárva (`D-049`, 2026-11-28). Eredetileg: Nyitott, határidő a P03 kapu. **[SZOLGÁLTATÓFÜGGŐ]**
- **Kontextus:** az Asset Store UPM-publikálás regisztrációhoz és ID-ellenőrzéshez kötött. A namespace-szabály és az 5.2.c függőségi szabály a monorepo csomagtopológiáját is érinti. A fizetős UPM elérhetősége a források alapján nem egyértelmű (S-24, `A-08`).
- **Opciók:**
  | | A: GitHub (nyilvános repó + git URL) | **B: Asset Store UPM (ingyenes) és GitHub (ajánlott)** | C: Asset Store, OpenUPM és saját weboldal |
  |---|---|---|---|
  | Előny | Azonnal mehet, nulla adminisztráció | Felfedezhetőség, aláírt csomag, frissítés a Package Managerből | Maximális elérés |
  | Hátrány | Kicsi a felfedezhetőség | Regisztráció, review-idő, namespace-igazítás (`D-008`) | Három csatorna karbantartása; az OpenUPM harmadik fél |
  | Költség | 0 | Néhány nap adminisztráció | Folyamatos teher |
  | Kockázat | Alacsony | Review-elutasítás; szabályváltozás | Szétaprózódás |

### D-026 – Unity-licenc stratégia a CI-hoz
- **Státusz:** Nyitott. **Alapértelmezés: A.** **[SZOLGÁLTATÓFÜGGŐ]**
- **Kontextus:** Personal licencnél a kézi (.ulf) aktiválás nem támogatott. Online aktiválás közösségi Actionökkel lehetséges, de ez törékeny (S-27). A licenc típusa nem ismert (`U-03`).
- **Opciók:**
  | | **A: CI-ban csak dotnet-tesztek, a Unity-tesztek lokálisan, kiadási kapuként (alapértelmezés)** | B: Unity-tesztek CI-ban online aktiválással (Personal) | C: Pro licenc vagy Unity Build Automation |
  |---|---|---|---|
  | Előny | Nincs licencgond, gyors | Automatikus L3–L6 minden PR-en | Stabil, támogatott |
  | Hátrány | Az L3–L6 a fejlesztő gépén fut | Az aktiválás törhet; 2FA-kezelés kell | Költség |
  | Kockázat | Elfelejtett lokális futtatás (a tagelési szkript kikényszeríti) | Közepes | Alacsony |

### D-027 – Az ingyenes csomagok licence
- **Státusz:** Nyitott. **Határidő:** P04 előtt. **Javaslat:** MIT a `core`-ra és a `reload-doctor`-ra (a lehető legkisebb súrlódás, Asset Store-kompatibilis). A fizetős csomagokra az Asset Store standard EULA vonatkozik. **Addig:** minden jog fenntartva, privát repó.

### D-028 – Működés a `Packages/` és az `Assets/` alól is
- **Döntés:** beégetett csomagútvonal nincs; a feloldás GUID vagy `PackageInfo` alapján történik (FR-CORE-05).
- **Indoklás:** a `.unitypackage`-terjesztés az `Assets/` alá importál (`D-025` C opció, fizetős tartalék).

### D-029 – Setup: projektmódosítás csak opt-in
- **Döntés:** minden projektmódosítás dry-run után, megerősítéssel történik. A csomag hozzáadása és eltávolítása (FR-SET-04) csak belső terjesztésben érhető el, és feltételes fordítással kimarad az Asset Store-buildből.
- **Indoklás:** a Package Guidelines opt-int ír elő, az Asset Store 2.5.1.e pedig tiltja a csomagmódosítást (S-22, S-23).

### D-030 – Az AI-közreműködés közzététele
- **Döntés:** minden Asset Store-beküldéskor kitöltjük az „AI description” mezőt. Mivel a fejlesztés AI-támogatással folyik, ez kötelező (1.6.a–c), és nem használunk olyan megfogalmazást, amely kizárólag emberi munkát sugall.

### D-031…D-035 – A korábbi tervezetből átvett döntések
| ID | Döntés |
|---|---|
| D-031 | Prefab override az 1. verzióban egész mező szintjén; elemenkénti override a C4-ben |
| D-032 | Source generator a runtime reflection helyett (AOT/IL2CPP-biztos, gyorsabb, fordításkori hibák) |
| D-033 | Szöveges, verziózott formátum: Unity-szerializált stringben, git-diffelhető, stabil `[NexylTypeId]` típusazonosítókkal, formátumverzióval, migrációs hookkal és külön Unity-objektumreferencia-listával |
| D-034 | Hierarchy: nincs saját ablak; a dekorációk adatok; két backend (régi callback és új `Unity.Hierarchy`); az elválasztók `EditorOnly` taget kapnak |
| D-035 | Nem építjük: referenciakereső, natív Dictionary-szerializáció (6.6+ Unity; a 6.3-hoz a P10 kezeli), Input Action wrapper, saját CLI vagy MCP-szerver |

### D-036 – P02 eszközkörnyezet: a telepített eszközök
- **Státusz:** Elfogadva (tulajdonos, 2026-11-28, a P02 indításakor).
- **Kontextus:** a felmérés szerint a gépen nincs Unity 6.3 LTS (csak 6000.6.11f1 és 7000.0.0a22) és nincs PowerShell 7. A tulajdonos úgy döntött, hogy a telepített eszközöket használjuk, és nem telepítünk újat.
- **Döntés:**
  - A P02 Sandbox a `Sandbox/UnityLatest` (6000.6.11f1). Ez az `ARCHITECTURE.md` 11. fejezetében már szerepel („most 6.6”).
  - A `Sandbox/Unity63LTS` és minden 6.3-as ellenőrzés (megnyitás, tesztek, a 6.3–6.4-es életciklus-ág) a P03-ba kerül **[ELLENŐRIZENDŐ: P03]**.
  - A csomagok minimuma (`"unity": "6000.3"`, `D-005`) nem változik.
  - A szkriptek a Windows PowerShell 5.1-en futnak (`D-037`).
- **Következmények:**
  - A ROADMAP P02 1. befejezési feltétele 6000.6.11f1-re vonatkozik.
  - A Unity 6.5+ életciklus-ágat valóban teszteljük; a 6.3-as ágat csak a P03-ban.
  - A 6.3-ban nem támogatott C# 9 elemeket a Unity nem fogja meg a 6.6-on. Ezért egy szöveges tiltólista-teszt fut a dotnet-tesztek között (`R-24`).
- **Elvetett opciók:** a 6000.3.29f1 telepítése (a tulajdonos nem kérte), illetve a 6.6-os Sandbox `Unity63LTS` néven (félrevezető lenne).

### D-037 – PowerShell 5.1 és 7 kompatibilis szkriptek
- **Státusz:** Javasolt.
- **Döntés:**
  - A `tools/` szkriptjei a Windows PowerShell 5.1 és a PowerShell 7 közös részhalmazát használják. Tilos: `??`, `?.`, `?:`, `&&`/`||` a pipeline-ban, `ConvertFrom-Json -AsHashtable`, `-Parallel`.
  - A forrásfájlok ASCII-k, mert az 5.1 a BOM nélküli UTF-8 szkriptet ANSI-ként olvassa.
  - Kimenet: UTF-8 BOM nélkül, .NET API-val (`[IO.File]::WriteAllText` és `UTF8Encoding($false)`).
  - Futtatás Windowson: `powershell -NoProfile -ExecutionPolicy Bypass -File tools/<szkript>.ps1`. Linuxon és macOS-en: `pwsh -File …`.
- **Indoklás:** a tulajdonos gépén nincs pwsh 7 (`D-036`). A CI Linux-runnerén viszont csak a pwsh 7 van, ezért mindkettőn futnia kell. A CI a `verify-pure-isolation.ps1`-et pwsh 7-tel futtatja, így a kompatibilitást folyamatosan ellenőrzi.
- **Felülvizsgálat:** ha a pwsh 7 felkerül a gépre, a szabály egyszerűsíthető.

### D-038 – A repó helye
- **Státusz:** Felváltva (`D-043`, 2026-11-28): a repó helye és neve marad, a láthatósága nyilvános lett. Az eredeti döntés: Elfogadva (tulajdonos, 2026-11-28).
- **Döntés:** privát GitHub-repó: `monolithdragon/nexyl-unity`, alapág: `main`. Push csak a tulajdonos kérésére történik.
- **Indoklás:** a `monolithdragon/nexyl` egy másik, nyilvános projekt. A névütközés kizárja az `A-03` szerinti alapértelmezett nevet.
- **Következmény:** a UPM git URL-je `https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/<csomag>#<tag>` (`A-14`).

### D-043 – Nyilvános repó a CI miatt
- **Státusz:** Elfogadva (tulajdonos, 2026-11-28, P02-T10). Felváltja a `D-038` láthatósági részét.
- **Kontextus:** a privát repóban a GitHub Actions nem indította el a jobot. Az annotáció szerint a fiók fizetése sikertelen volt, vagy a költségkeretet emelni kell. A kód nem volt hibás: minden lépés lokálisan zöld volt.
- **Opciók:**
  | | A: számlázás rendezése, a repó privát marad | B: nyilvános repó (a tulajdonos döntése) | C: self-hosted runner |
  |---|---|---|---|
  | Előny | Megmarad a `D-027` szerinti titkosság | Azonnal működik, ingyenes Actions-percek | Nincs perckorlát |
  | Hátrány | A tulajdonos teendője, várakozás | A kód és a `docs/` (stratégia, roadmap) nyilvános | Karbantartás, biztonsági kockázat a gépen |
- **Döntés:** a `monolithdragon/nexyl-unity` nyilvános. A `LICENSE` és a csomagok `LICENSE.md`-je továbbra is „minden jog fenntartva”: a láthatóság nem nyílt forrású licenc. A `D-027` (licencdöntés P04 előtt) változatlan.
- **Ellenőrzés a váltás előtt:**
  - A követett fájlokban nincs személyes adat és gépi útvonal (`git grep`).
  - A commitok szerzői e-mail-címe megegyezik a már nyilvános `monolithdragon/nexyl` repóéval, ezért nem keletkezik új kitettség.
- **Következmények:**
  - A CI zöld a `main` ágon (run 46157770243).
  - A tervezési dokumentumok bárki számára olvashatók (`R-27`).
  - A nyilvánosság visszavonható (privát láthatóság), de az addig letöltött vagy indexelt tartalom nem.

### D-039 – Stabil hash: FNV-1a 64 bit, fagyasztva
- **Státusz:** Javasolt (P02-T06).
- **Döntés:**
  - A `StableHash.Fnv1a64` a string UTF-8 bájtjain számol: offset basis `0xcbf29ce484222325`, prime `0x100000001b3`. A párosítatlan surrogate U+FFFD-ként számít, ahogy az `Encoding.UTF8`-nál.
  - A perzisztált forma 16 kisbetűs hexadecimális karakter (DATA_DICTIONARY 5.).
  - **Az algoritmus fagyasztva van:** golden-értékes tesztek őrzik (`StableHashTests`). Változtatni csak új algoritmusnévvel és migrációval szabad, mert a perzisztált adatok és a cache-kulcsok függnek tőle.
- **Indoklás:** determinisztikus, platformfüggetlen és allokációmentes, implementálása triviális (nincs függőség). Kriptográfiai erősség nem cél; ütközésállóság kell cache-kulcsokra és azonosítókra, amire a 64 bit elég.
- **Elvetett opció:** az xxHash64 gyorsabb, de bonyolultabb, és a Nexyl bemenetei (rövid stringek) mellett a különbség elhanyagolható.

### D-040 – Naplózás: sink-élettartam és reset
- **Státusz:** Javasolt (P02-T06).
- **Döntés:**
  - A `NexylLog` sinkjei a kódtartomány élettartamáig élnek, és túlélik a play mode-váltást. Stabil azonosítóval, idempotensen kell őket hozzáadni (`AddSink(id, sink)`).
  - Play mode-belépéskor csak a szintbeállítás resetelődik (`ResetConfiguration`, a lifecycle-ban regisztrálva). Kódkiürítés előtt minden sink ürül (`Flush`).
  - A kivételes Error-túlterhelés aláírása `Error(category, exception, message)`, mert a `(category, message, exception)` sorrendet a generikus `Error<T0>` formázó túlterhelés elnyelte volna (L1-teszt fogta meg).
  - A Console-sink Warning, a fájlsink és a memória-sink Info alapszinten fut.
- **Indoklás:** a sinkek eltávolítása minden play mode-belépéskor elveszítené az editor-időben telepített fájl- és memória-sinket, és bonyolult újratelepítési sorrendet igényelne.
- **Halasztva (P04, a beállítás-szkópokkal és a parancsréteggel):** a kategóriánkénti szintek mentése a `UserSettings/` mappába, és az ambiens `runId` beállítása.

### D-041 – A generátor-DLL helye és hatóköre
- **Státusz:** Javasolt (P02-T07). Módosítja az `ARCHITECTURE.md` 11. fejezetének fáját: az `Analyzers/` a csomaggyökér helyett a `Runtime/` alatt van.
- **Döntés:**
  1. **Hely:** a `Nexyl.Serialization.Generator.dll` a `Packages/com.nexyl.serialization/Runtime/Analyzers/` mappában van, a `Nexyl.Serialization.asmdef` mappáján belül. A Unity csak akkor korlátozza az analyzert az assemblyre és a rá hivatkozókra, ha a DLL az asmdef mappájában vagy annak almappájában van (S-06). A csomaggyökérben (asmdef nélkül) a hatókör nem lenne korlátozva.
  2. **Önellenőrzés:** a generátor csak akkor generál kódot, ha a fordítás hivatkozik a `Nexyl.Serialization`-re, és magába a `Nexyl.Serialization`-be sem generál. Ez az `Assets/` alóli telepítésnél (`D-028`) is véd.
  3. **A `.meta` kézzel készül és rögzített:** GUID `c5d4a94873d84ddc887643ef92adf2d7`, `RoslynAnalyzer` label, minden platform kikapcsolva. A DLL-t csak a `tools/build-generators.ps1` írja felül.
  4. **Reprodukálhatóság:** Deterministic, `PathMap`, `DebugType=none` és `IncludeSourceRevisionInInformationalVersion=false` (K-08) mellett a DLL tiszta buildből, commitfüggetlenül is bájtra azonos. A `-Verify` ezt a CI-ben is ellenőrzi, blokkolóan. A build-szkript elutasítja, ha gépi útvonal került a DLL-be.
- **Kiegészítés (2026-11-29, P06-T02, `D-059`):** a második generátor, a `Nexyl.Inspector.Generator` ugyanezt a mintát követi. Helye: `Packages/com.nexyl.inspector/Runtime/Analyzers/`. Rögzített GUID: `4a49bfaab0714d8893a6bf4baaf62b0d`, `RoslynAnalyzer` label. Önellenőrzés: csak a `Nexyl.Inspector`-ra hivatkozó assemblykben fut, magában a `Nexyl.Inspector`-ban nem. A `tools/build-generators.ps1` mindkét DLL-t építi és `-Verify`-jal ellenőrzi.
- **Bizonyíték (2026-11-28, 6000.6.11f1):**
  - A Bee-fordítási paraméterek szerint csak a `Nexyl.Serialization`, a `Nexyl.Serialization.Editor.Tests` és a `Nexyl.Sandbox.GeneratorSmoke` kapja meg az analyzert.
  - A pozitív és negatív L3-teszt zöld, és az IL2CPP playerben fut a generált kód.



### D-042 – Figyelmeztetés = hiba a Unity-assemblykben (P02-T11, `A-17`)
- **Státusz:** Javasolt.
- **Döntés:**
  1. Minden Nexyl-asmdef mellett `csc.rsp` áll (`-warnaserror+` és `-nullable:enable`). Ez a csomagokra, a tesztekre és a Sandbox-assemblykre is vonatkozik. Új asmdef nem kerülhet be `csc.rsp` nélkül.
  2. Kiegészítő kapu: a `tools/verify-clean-import.ps1` friss klónban megnyitja a Sandboxot, és a naplóból keres fordítói és Console-hibát és -figyelmeztetést. Ez a Unity-eredetű (nem fordítói) figyelmeztetéseket is megfogja, ha van managed stack trace-ük.
  3. A `tools/verify-warnings-as-errors.ps1` megismételhető próba. A P03-ban a 6.3 LTS-en is le kell futtatni.
- **Bizonyíték (2026-11-28, 6000.6.11f1):**
  - A csomag-assemblyben (`Nexyl.Core`) a CS0219 és a CS8600 is hibaként jelent meg, a próba után pedig tiszta lett a fordítás.
  - A Bee-fordítási paraméterekben megjelenik a `-warnaserror+` és a `-nullable:enable`.
- **Elvetett opció:** csak naplóelemzés. Ez lassabb visszajelzést ad, és a hiba nem állítja meg a fordítást.

### D-044 – P03 környezet és az indítókérdések
- **Státusz:** az 1. pont Elfogadva (tulajdonos, 2026-11-28: „Ne telepítsd a Unity 6.3-at, használd a telepítettet”). A 2–7. pont Javasolt: a tulajdonos nem válaszolt, ezért a dokumentált alapértelmezés érvényes **[FELTÉTELEZÉS]**.
- **Döntés:**
  1. **Nincs 6.3 LTS-telepítés.** A P03-T00 (`Sandbox/Unity63LTS` és a 6.3-as ellenőrzések) elhalasztva. Az `R-24` nyitva marad, és az `A-17` csak a 6.6-on igazolt. A spike-ok a 6000.6.11f1-en és a 7000.0.0a22-n futnak. A 6.3-at érintő következtetések forrásból vagy fordítási bizonyíték nélkül születnek, és **[ELLENŐRIZENDŐ]** jelölést kapnak.
  2. Fájdalomnapló nincs: a T10 kimarad, a P05 Workflow-sorrendje a P05 elején dől el.
  3. Unity 7 Preview még nincs (S-34): a T06 a 7000.0.0a22-n fut, tájékoztató jelleggel.
  4. Nincs publisher-fiók és nincs saját domain: a T07 és a T08 kutatásként fut, javaslattal.
  5. A repó nyilvános marad (`D-043`).
  6. A statikus-állapot scan (T03) szintetikus referenciakorpuszon fut a `Spikes/` alatt; a saját játék projektje nem érintett.
  7. Az üzletileg érzékeny piaci részletek (T07–T09) a gitignore-olt `docs/private/` mappába kerülnek, és onnan a Claude-projektbe. A repóban csak a döntések és egy semleges összefoglaló marad (`R-27`).
- **Következmény:** a 6.3-as minimum (`D-005`) a P03 kapuján csak feltételesen erősíthető meg. A 6.3-as bizonyítékok legkésőbb a P04 kiadási kapujáig pótlandók, mert a P04 2. befejezési feltétele 6.3-on is fordítást kér.

### D-045 – Minimum Unity 6000.6
- **Státusz:** Javasolt (P03 kapu, 2026-11-28). Felváltja a `D-005`-öt.
- **Kontextus:**
  - A saját játék a 6.6-on vagy újabbon fut (`A-12`), és a tulajdonos nem telepítette a 6.3-at (`D-044`).
  - A GTK a 6000.4-től modul, a 6.3-on még kísérleti csomag (S-35, K-02).
  - A Unity 6.5+ adja az `[AutoStaticsCleanup]`-ot és az `[OnCodeUnloading]`-ot.
  - A 6.6-on már hibaszintű obsolete az `Object.GetInstanceID()` és az `int`-es `hierarchyWindowItemOnGUI` (K-12). A 6.3 támogatása így két kódágat jelentene.
  - A 6.3-at a terv főleg a Reload Doctor piaca miatt tartotta, de az no-go lett (`D-046`).
- **Opciók:**
  | | A: marad a 6.3 LTS | **B: 6000.6 (ajánlott)** | C: 6.7 LTS, amint megjelenik |
  |---|---|---|---|
  | Előny | A legszélesebb közönség | Tesztelt verzió (P02, P03); egy kódág; a Lifecycle-, GTK-modul- és EntityId-API mindenhol elérhető | LTS-alap |
  | Hátrány | 6.3-telepítés, `Compat/`-ágak, GTK-csomag és -modul kettősség, hosszabb CI | A 6.3 LTS-felhasználók kiesnek (az ő támogatásuk 2027 decemberében amúgy is lejár, S-02) | A 6.7 dátuma bizonytalan (`U-14`); addig nincs LTS-alap |
  | Kockázat | Az `R-24` nyitva marad | Szűkebb Asset Store-közönség: alacsony kockázat, mert az első nyilvános termék a P09-ben jön (`D-049`), amikor a 6.7 LTS már várhatóan elérhető | Csúszás |
- **Döntés:**
  - Minden csomag `package.json`-ja `"unity": "6000.6"`.
  - CI-mátrix: 6.6 (blokkoló), a legújabb támogatott verzió (a 6.7 LTS, ha megjelenik; blokkoló) és a Unity 7 (tájékoztató, a P05-től `Sandbox/Unity7`).
  - A `Sandbox/Unity63LTS` nem készül el. A 6.3–6.4-es életciklus-ág (`AssemblyReloadEvents`) a következő core-változásnál eltávolítható.
- **Következmény:** az `R-24` lezárul. A P03-T00 a `D-044` szerint elhalasztva marad, és a `D-045`-tel tárgytalanná válik. A minimumot a P08 elején, a 6.7 LTS megjelenése után felül kell vizsgálni.

### D-046 – Reload Doctor: no-go
- **Státusz:** Javasolt (P03 kapu, 2026-11-28).
- **Bizonyíték (P03-T03, T06, T09):**
  - A Unity 6.5+ maga adja a funkciót. Statikus mezőt detektál pontos sorral (UAL0010–0021), automatikusan resetel (`[AutoStaticsCleanup]`), és IDE-gyorsjavítást kínál (CodeFixProvider a `Unity.Analyzers.LongLiving`-ben).
  - A Unity 7-en a UAL0010/0013 alapból figyelmeztetés. A Project Auditor is tartalmazza.
  - A saját scan mérhetően jobb, de csak keskeny sávban: 16/16 beavatkozást igénylő találat 0 téves riasztással, szemben a UAL 15/16-os találatával és 7 téves jelzésével. Plusz érték az IL-alapú reset-ellenőrzés és a futásidejű pillanatkép-diff.
  - Dedikált versenytárs-eszköz nincs, de a fórumokon a Unity beépített megoldása a válasz.
- **Opciók:**
  | | **A: no-go, a P05 lép előre (ajánlott)** | B: szűkített „Unity 7 statics migration” eszköz (kb. 2 hét) | C: az eredeti P04 |
  |---|---|---|---|
  | Előny | Az idő a saját játékra megy (elsődleges cél, S1) | Időzített fájdalom: a Unity 7 UAL-áradata | A kiadási lánc korai próbája |
  | Hátrány | Az S4 (első nyilvános termék a Unity 7 előtt) elmarad; a kiadási lánc első próbája a P09-be csúszik | A Unity minden kiadással szűkíti a rést (`R-11`) | A legnagyobb ráfordítás a legkisebb különbségért |
  | Kockázat | Alacsony | Közepes | Magas |
- **Döntés:**
  - A P04 kimarad.
  - A spike-tudás két helyen hasznosul: (1) a Nexyl saját UAL-megfelelése (`D-052`, K-09); (2) a pillanatkép-diff tesztmintaként a `CODING_STANDARDS.md`-be kerülhet (P05).
  - Az S4 sikerkritérium felváltva (`PROJECT_STATE.md` 2.).
- **Felülvizsgálat:** ha a tulajdonos a B opciót választja, az új döntés felváltja ezt.

### D-047 – Graph Toolkit: go, a Graph minimuma 6000.6
- **Státusz:** Javasolt (P03 kapu, 2026-11-28).
- **Bizonyíték (P03-T02):**
  - Programozott gráfépítés, ScriptedImporter (`GraphDatabase.LoadGraphForImporter`), majd GTK-független `[SerializeReference]` runtime-modell (`D-020`) és executor.
  - Ugyanaz a forrás fordul és fut a 6000.6.11f1-en és a 7000.0.0a22-n. Egy 1 000 csomópontos lánc egy tickje 0,0077 ms (6.6) és 0,0044 ms (7), 0 bájt allokációval; a P08 célja ≤ 0,5 ms és 0 alloc.
  - Az API 6.6 → 7 csak bővült. A licenc nem akadály (`A-18`).
- **Döntés:**
  - GTK go.
  - A Graph minimuma 6000.6 (`D-045`), mert a GTK a 6.4-től modul, a 6.3-as csomag pedig más terjesztés és más API.
  - A GTK csak a Graph Editor assemblyjében szerepelhet; a runtime-modell GTK-független (`R-02`).
  - A debug-kiemelés nem épülhet a vizualizációs API-ra, amíg az instabil (K-03).
- **Kockázat:** a Unity a GTK-hoz saját runtime-ot adhat (`R-28`). Ezt a P08 elején újra kell ellenőrizni.

### D-048 – Csomagnév és márka
- **Státusz:** Javasolt (P03 kapu, 2026-11-28). Lezárja a `D-008`-at.
- **Bizonyíték (P03-T07, T08):**
  - A `nexyl.com` foglalt, ezért a `com.nexyl` namespace az Asset Store-on nem igazolható (S-39).
  - Magánszemély a jogi nevével vagy egy saját domainnel kaphat namespace-t (S-38).
  - A „Nexyl” más termékeken is fut, egyiknél jogi vitával.
- **Opciók:** a `D-008` A, B és C opciója. **A B-t választjuk**, időzítve.
- **Döntés:**
  1. A `com.nexyl.*` belső munkanév marad, amíg nincs külső fogyasztó (git URL, `D-007`).
  2. Az első Asset Store-beküldés (P09) előtt a fizetős termék csomagjai a publisher-namespace alá kerülnek (`com.<publisher>.<termék>[.<csomag>]`). A mappanév egyezik a `name` mezővel.
  3. A „Nexyl” nem nyilvános márka- és publisher-név; csak belső kódnév (assembly- és namespace-előtag). A nyilvános terméknév a P09 előtt dől el.
  4. A termékek között megosztott core külön termék vagy beágyazott másolat lesz; ez a P09 tervezésekor dől el (`R-04`).
- **Teendő a tulajdonosnak:** kézi védjegy-ellenőrzés (TMview, WIPO), ha a „Nexyl” mégis nyilvános lenne.

### D-049 – Első nyilvános kiadás és csatorna
- **Státusz:** Javasolt (P03 kapu, 2026-11-28). Lezárja a `D-025`-öt.
- **Döntés:**
  - A `D-046` miatt az első nyilvános kiadás a P09 fizetős terméke (Graph Runtime és az első vertikális modul), az Asset Store-on.
  - Formátum: UPM, ha a publisher-regisztrációkor a fizetős UPM elérhető (`A-08`); különben `.unitypackage` (`D-028`).
  - Ingyenes nyilvános csatorna (GitHub, Asset Store free) addig nem indul.
  - A `D-027` (licenc) határideje az első nyilvános kiadás.
- **Teendő:** a publisher-regisztráció (Persona, 5–7 munkanap) a P08 közben induljon, hogy a P09 ne várjon rá.

### D-050 – Első vertikális modul: dialógus- és narratívagráf
- **Státusz:** Javasolt (P03 kapu, 2026-11-28), feltételes. A P08 elején kell megerősíteni.
- **Indoklás:**
  - A spike lineáris executora éppen ezt a mintát igazolta. A Unity saját GTK-mintája is ez (Visual Novel Director).
  - A GTK editor-only korlátja itt a legfájdalmasabb (T09).
  - Az átfedés kicsi: a Unity Behavior a viselkedésfára fókuszál; a Unity 7 GTK State Machine API-ja editor-oldali állapotgépet ad. Az állapotgép-modul ezért második jelölt, mert ott a Unity közelebb van egy saját megoldáshoz.
- **Korlát:** a piaci minta kicsi; a 20 felhasználási eset hipotézis (`docs/private/`). A P08 előtt 5–10 fórumszál és 3 interjú szükséges.

### D-051 – Fázissorrend a P03 után
- **Státusz:** Elfogadva (tulajdonos, 2026-11-29, a P06 indításakor: „a P06 Inspector marad”, `D-057` 2.). Korábban: Javasolt (P03 kapu, 2026-11-28).
- **Döntés:** P05 → P06 → P07 → P08 → P09 → P10 → P11 → P12; a P04 kimarad (`D-046`).
- **Alternatíva (a tulajdonos döntése):** ha a bevétel elsőbbséget kap, a P08–P09 a P05 után, a P06 elé jön. Ezt a P05 végén, a fájdalomnapló alapján érdemes eldönteni.
- **Indoklás:** az elsődleges cél a saját játék gyorsítása (S1). A Graph go döntése nem sürgős; a `D-049` szerint úgyis a P09 az első kiadás.

### D-052 – A Nexyl saját statikus állapota és a UAL
- **Státusz:** Javasolt (P03 kapu, 2026-11-28). Megvalósítás: a P05 első feladata, bukó teszttel.
- **Kontextus (K-09):** a Unity 7-en a UAL0010/0013 alapból figyelmeztetés, a `csc.rsp` (`D-042`) miatt hiba. A `Nexyl.Core` nem fordul: `NexylLog`, `NexylLifecycle`, `RotatingFileLogSink`.
- **Opciók:**
  | | A: `-nowarn:UAL0010,UAL0013` a `csc.rsp`-ben | **B: `[NoAutoStaticsCleanup]` a lifecycle-kezelt statikus tagokon (ajánlott)** | C: a statikus tagok áttervezése |
  |---|---|---|---|
  | Előny | Egy sor | Kifejezi a valóságot: a resetet a `NexylLifecycle` végzi; a Unity eszközei is értik | Nincs statikus állapot |
  | Hátrány | Elfedi a valódi hibákat | A `Pure/` kód dotnet alatt is fordul, ezért feltételes fordítás kell | Nagy munka, kevés haszon |
- **Döntés:** B. A `Pure/` fájlokban az attribútum `#if UNITY_6000_5_OR_NEWER` mögé kerül, mert ezt a dotnet nem definiálja. Hogy a típusra vagy az egyes tagokra kell-e tenni, azt a P05-ben fordítással kell eldönteni: a `Unity.Analyzers.LongLiving` egyik üzenete a tagszintű elhelyezést kéri **[ELLENŐRIZENDŐ: P05]**. Új statikus tagnál ez kötelező minta lesz (a `CODING_STANDARDS.md` a P05-ben frissül).
- **Megvalósítva és igazolva (2026-11-28, P05-T01):**
  - **Típusszintű elhelyezés.** A UAL0010 üzenete a típust nevezi meg („A type … must have … attribute”), a 6000.6.11f1 és a 7000.0.0a22 is elfogadja a típusra tett `[NoAutoStaticsCleanup]`-ot. Tagszintű elhelyezés nem kell. Az **[ELLENŐRIZENDŐ: P05]** lezárva.
  - **Piros:** `Spikes/p03-unity7/run-spike.ps1 -Name p05-t01-red` → `importExit=1`, 15 egyedi UAL0010/0013 hiba a `Nexyl.Core`-ban; a dotnet `StaticsCleanupAttributeScanTests` 5 típust jelzett.
  - **Zöld:** `… -Name p05-t01-green -SkipIl2Cpp` → 0 UAL, 0 Nexyl-diagnosztika, mind a 10 Nexyl-assembly fordul; a megmaradt hiba csak a `com.unity.ide.rider` 3.1.0 (K-10, P05-T02). A 6.6-on EditMode 17/17, PlayMode 5/5; dotnet 96 + 7.
  - A szabály a `CODING_STANDARDS.md` 7. fejezetében van, és a dotnet-teszt kikényszeríti.

### D-053 – P05 indítás és az indítókérdések
- **Státusz:** Javasolt **[FELTÉTELEZÉS]**. A tulajdonos 2026-11-28-án jóváhagyta a P05 tervét, a handoff 6. fejezetének kérdéseire nem válaszolt, ezért a dokumentált alapértelmezések érvényesek.
- **Döntés:**
  1. A P03 kapu döntései (`D-045`…`D-052`) „Javasolt” státuszban érvényesek (`D-024`).
  2. Nincs fájdalomnapló és nincs top 3 lista (U-01). A Workflow sorrendje a ROADMAP-é: FR-WF-01 → 02 → 03. A P05-T06 naplósablont ad, és két hét naplózást indít.
  3. A Setup-profil formátuma ScriptableObject (U-05): Unity-natív, Undo és Inspector jár hozzá. A végleges lezárás a P05-T07-ben, bizonyítékkal.
  4. A Unity 7 Preview még nem jelent meg (S-34 újraellenőrizve, S-41). A `Sandbox/Unity7` a 7000.0.0a22-n fut, tájékoztató jelleggel.
  5. A `com.nexyl.serialization` tagje a P05 végén készül, a core-ral együtt.
  6. A saját játék projektjének útvonala nem ismert: a P05-T09 bemásolható telepítési utasítás, és a 4. befejezési feltétel nyitva marad.
  7. Az FR-CORE-09 (beállítás-szkópok) nem része a P05-nek. A Setup-profil és a konstans-konfiguráció ScriptableObject-asset, így nem kell hozzá szkóp-szolgáltatás. Ha később kell, külön döntés jön.
  8. A Pipeline nélküli gépi parancsfuttatás (FR-SET-05, FR-AGT-01) a Unity batchmode `-executeMethod` belépési pontján és egy `tools/` szkripten át történik. Ez nem önálló CLI-termék, ezért nem ütközik a `D-035`-tel.
- **Felülvizsgálat:** ha a tulajdonos bármelyik pontra válaszol, az új döntés felváltja az adott pontot.

### D-054 – Setup: profilformátum és hatókör
- **Státusz:** Javasolt (P05-T07, 2026-11-28). Lezárja az U-05-öt.
- **Kontextus:** a profil formátuma nyitott volt (U-05; alapértelmezés: ScriptableObject, `D-053` 3.). A ROADMAP P05 1. feltétele szerint egy új, üres projektnek profillal beállíthatónak kell lennie, akkor is, ha még nincs benne profil-asset. Az FR-SET-04 (csomag hozzáadása) opcionális, és csak belső buildben engedett (`D-029`).
- **Opciók:**
  | | A: csak JSON-fájl | **B: ScriptableObject + beépített alapprofil (ajánlott)** | C: SO és JSON import/export |
  |---|---|---|---|
  | Előny | Diffelhető, gépi szerkesztés | Unity-natív (Inspector, Undo, GUID); a `builtin:default` profil-asset nélkül is fut | Mindkét világ |
  | Hátrány | Saját JSON-olvasó kell (`D-002`, a `JsonUtility` nem kezel szótárt) | Az SO YAML-ja nehezebben szerkeszthető kézzel | Két formátum karbantartása |
  | Kockázat | Közepes | Alacsony | Közepes (formátum-eltérés) |
- **Döntés:**
  1. A profil `SetupProfile` ScriptableObject. A tervező csak a Unity-független `ProfileData`-t látja, így egy későbbi JSON-forrás a tervező módosítása nélkül hozzáadható.
  2. A `builtin:default` profil kódban van definiálva. Ez az alapértelmezett `profile` argumentum.
  3. **Az FR-SET-04 nem készül el a P05-ben.** A profil `packages[]` mezője megmarad, de NXL4007 figyelmeztetést ad. A Package Manager `Client.Add` aszinkron, a blokkoló várakozás editorban kockázatos, és a dogfooding-szabály (`D-004`) szerint még nincs rá igazolt igény.
  4. A `Merge` fájlmód sem készül el (`CreateIfMissing` és `Overwrite` van). A script templatek egyszerű fájlbejegyzések.
  5. Minden létrehozott asmdef mellé `AssemblyInfo.cs` horgony kerül. A Unity különben figyelmeztet („will not be compiled, because it has no scripts”), és a konzol nem lenne tiszta (`D-015`).
- **Következmény:** az FR-SET-04 és a `Merge` a ROADMAP 3. fejezetébe kerül opcionális tételként.

### D-055 – `Sandbox/Unity7`: az `Assets/` másolata
- **Státusz:** Javasolt (P05-T02, 2026-11-28). Eltér a jóváhagyott tervtől, amely közös `file:` csomagot írt.
- **Kontextus:** a két Sandboxnak ugyanazt a kódot kell tesztelnie. A `SandboxSetup.MainScenePath` és a `Main.unity` az `Assets/` alatt van; egy csomagba tett jelenet csak olvasható, és a build-beállítás csomagútvonallal törékeny.
- **Döntés:** a `Sandbox/Unity7` a `UnityLatest` követett fájljainak másolata, saját `ProjectSettings`-szel és manifesttel (Rider nélkül, K-10). A `SandboxParityTests` (dotnet) bájtra azonosnak várja a két `Assets/` mappát. A verzióeltérés a közös fájlokban `#if UNITY_7000_0_OR_NEWER` mögött van (`SandboxSetup.ExpectedApiCompatibility`, K-11). Új Sandbox-fájlhoz kézzel írt, mindkét helyen azonos `.meta` kell (rögzített GUID).
- **Következmény:** két manifest karbantartása (új csomagnál mindkettő). Ha a Unity 7 kiadása után a 7 lesz a fő Sandbox, a döntést felül kell vizsgálni.

### D-056 – `SceneReference`: GUID és tárolt útvonal
- **Státusz:** Javasolt (P05-T08, 2026-11-28).
- **Kontextus:** FR-CORE-08: az átnevezett jelenetre is működjön, és build-biztos legyen. A szerializációs callbackben nem hívunk Unity API-t (`ARCHITECTURE.md` 7.2, K-05). Az `IProcessSceneWithReport` a Unity 7-en elavult, az utódja a 6.6-ban nincs meg (K-15).
- **Opciók:**
  | | A: csak útvonal | **B: GUID + tárolt útvonal, frissítő parancs (ajánlott)** | C: GUID + build-idejű GUID→útvonal tábla |
  |---|---|---|---|
  | Előny | Egyszerű | Az editorban a GUID-ból old fel (átnevezés-biztos); a player a tárolt útvonalat használja; nincs új runtime-asset | A player is GUID-alapú |
  | Hátrány | Átnevezéskor eltörik | A tárolt útvonalat frissíteni kell (parancs, build-figyelmeztetés) | Generált asset vagy preloaded asset kell, projektbeállítás-módosítás |
  | Kockázat | Magas | Alacsony | Közepes |
- **Döntés:** B. A frissítés: a drawer beállításkor ír; a `nexyl.core.refresh_scene_references` (dry-run, Undo) a ScriptableObject- és prefab-assetekben és a jelenetekben frissít (a jelenetet additívan nyitja meg, a mentetlen nyitott jelenetet kihagyja); a build előtti hook csak figyelmeztet, nem ír.
- **Következmény:** ha a felhasználó átnevezés után nem futtatja a parancsot, a build figyelmeztet (Warning a Console-on). A C opció a P08 előtt újragondolható, ha a Graph runtime-nak GUID-alapú jelenetbetöltés kell.

### D-057 – P06 indítás és az indítókérdések
- **Státusz:** a 2. és a 3. pont Elfogadva (tulajdonos, 2026-11-29). Az 1. pont Javasolt **[FELTÉTELEZÉS]**. A 4. és az 5. pontot a felmérés döntötte el.
- **Döntés (a `docs/handoffs/phase-05-handoff.md` 6. fejezete szerint):**
  1. **A saját játék útvonala:** a tulajdonos „később adja meg”. A P06-T07 a fázis végére kerül. Ha addig nincs útvonal, a demó a `Sandbox/UnityLatest`-ben készül, a ROADMAP P06 4. feltétele és a P05-T09 pedig nyitva marad. Fájdalomnapló nincs (U-01 nyitva).
  2. **Fázissorrend:** a P06 Inspector marad (`D-051` → Elfogadva).
  3. **Más inspector-csomag:** a tulajdonos nem használ Odint vagy más inspectort. Az U-04 spike tiszta projekten fut, egy szimulált konkurens globális editorral.
  4. **Unity 7 Preview:** nem jelent meg (S-42, 2026-11-29). A `Sandbox/Unity7` a 7000.0.0a22-n marad, tájékoztató jelleggel.
  5. **Push:** a P05 (`main` és a négy tag) pusholva van (`git ls-remote --tags origin`, 2026-11-29). A git URL-es telepítés működik.
- **Felülvizsgálat:** ha a tulajdonos megadja a játék útvonalát, a T07 azon fut, és az 1. pont lezárul.

### D-058 – Inspector-mechanizmus publikus API-val (U-04)
- **Státusz:** Javasolt (P06-T01, 2026-11-29). Lezárja az U-04-et, igazolja az A-19-et.
- **Bizonyíték:** `Spikes/p06-inspector/README.md`, `artifacts/spikes/p06-inspector-6000.6.11f1/result.json` és `…-7000.0.0a22/result.json`. A két verzió eredménye azonos.
  - Az idegen, nem fallback `CustomEditor(typeof(Object), true)` editor a Nexyl-fallbacket felülírja. A generált típusonkénti editort nem írja felül.
  - A felhasználó saját editora a generáltat is felülírja.
  - A playerben nincs `UnityEditor`-hivatkozás, nincs generált típus, és nincs attribútum a mezőkön.
  - A generátor csak a hivatkozó assemblykben fut.
  - 200 mező első kirajzolása (meleg medián) konkrét vezérlőkkel: 6,6 ms (6.6) és 8,8 ms (7); `PropertyField`-del: 37,2 ms és 52,3 ms, és a binding a szinkron részen felül még késleltetve fut.
- **Döntés:**
  1. **1. szint – generált, típusonkénti editor.** A `Nexyl.Inspector.Generator` minden Nexyl-attribútumos típushoz `#if UNITY_EDITOR` mögött `[CustomEditor(typeof(T))] [CanEditMultipleObjects]` editort generál a típus saját assemblyjébe.
     - Az editor a UI-t a `Nexyl.Inspector` runtime assemblyben lévő, csak editorban létező hookon át kéri a `Nexyl.Inspector.Editor`-tól.
     - Ha a hook nincs telepítve vagy ki van kapcsolva, `null`-t ad, és a Unity az alap IMGUI-inspectort rajzolja.
  2. **Generált elrendezés.** A tagok sorrendje, az attribútumok és a csoportok fordításkor készülnek. Feltétel-hozzáférő (delegált) csak `partial` típusnál generálódik, mert így a privát tag is elérhető. Nem `partial` típusnál a cache-elt reflection a tartalék. Ez nem hiba és nem figyelmeztetés, csak dokumentált teljesítménytipp.
  3. **2. szint – fallback editor** (`isFallback = true`, `MonoBehaviour` és `ScriptableObject`). Azokat a Nexyl-attribútumos típusokat rajzolja, amelyekhez nincs generált editor (például ha a generátor egy assemblyre nem futott); ezek reflection-alapú elrendezést kapnak. **Nem Nexyl-típusra `null`-t ad**, így a Unity alap inspectora változatlan marad.
  4. **3. szint – `PropertyDrawer`-tartalék.** Minden mező szintű Nexyl-attribútum `PropertyAttribute`, és `CustomPropertyDrawer`-t kap. Így felhasználói vagy idegen editor alatt is működik, amit mező szinten lehet (`ReadOnly`, `ShowIf`, `InfoBox` stb.). A csoportok és a gombok csak az 1. és a 2. szinten működnek.
  5. **Elsőbbség:** a felhasználó saját `CustomEditor`-a mindig nyer (mért viselkedés, K-23). A Nexyl nem írja felül, és nem próbálja kitalálni.
  6. **Kikapcsolás:** a `UserSettings/` alatti beállítás kikapcsolja a hookot. Ilyenkor minden típus a Unity alap inspectorát kapja; csak a 3. szint marad.
  7. **Vezérlők:** a Nexyl-drawerek konkrét UI Toolkit-vezérlőket építenek szinkron `BindProperty`-vel. A `PropertyField` csak tartalék az ismeretlen típusokra és a hibás drawer izolációjára (K-21).
  8. **Tesztelés:** a logikai L3-tesztek (fa, értékforrás, Undo, prefab, multi-edit, izoláció) panel nélkül, `-nographics` mellett futnak. A panelt igénylő L7-tesztek a `Performance` kategóriában vannak, és grafikus batchmode-ban futnak: `tools/run-unity-tests.ps1 -Category Performance -Graphics` (K-22). Grafikus eszköz nélkül `Ignore` eredményt adnak, nem hamis zöldet. **Pontosítva a P06-T06-ban:** külön `Graphics` kategória nem készült, mert a `-testCategory` kizáró listáinak (`!A;!B`) kombinációja a UTF-ben nem egyértelmű.
- **Következmény:** az R-06 kezelve. Egy idegen globális inspector a sima típusokat megkapja, a Nexyl-attribútumos típusokat nem. Ha a felhasználó saját editort ír egy Nexyl-típusra, a 3. szint akkor is működik.

### D-059 – Inspector C architektúra az 1. hullám hatókörével
- **Státusz:** Elfogadva (tulajdonos, 2026-11-29, a P06 tervének jóváhagyásakor: „C architektúra, 1. hullám”).
- **Kontextus:** a P06 hatóköre az 1. hullám 10 attribútuma (FR-INS-04). A tulajdonos olyan alapot kért, amelyre a P07 (C2) és a P12 (publikus drawer API) Odin-szintű, illetve annál jobb funkciói átírás nélkül ráférnek.
- **Opciók:**
  | | A: opt-in (alaposztály vagy attribútum) | B: fallback editor és `PropertyDrawer` | **C: B + generált típusonkénti editor és elrendezés (választott)** |
  |---|---|---|---|
  | Előny | Egyszerű, nincs ütközés | Minden típusra működik, kevés kód | Idegen globális inspector mellett is nyer; nincs reflection a forró úton (`D-032`); a P07 és a P12 bővítési pontjai készen állnak |
  | Hátrány | A felhasználónak módosítania kell a kódját | Egy idegen nem fallback globális editor felülírhatja (R-06) | Második generátor-DLL; generált kód a felhasználói assemblyben (`#if UNITY_EDITOR`) |
  | Költség | – | – | Kb. +1 hét a P06-ban |
  | Kockázat | Alacsony | Közepes (R-06) | Közepes (R-15), a reflection-tartalék csökkenti |
- **Döntés:** C, a funkciók köre nem bővül (a 2. hullám a P07-ben, a publikus API a P12-ben marad). A drawer-, processzor- és értékforrás-interfészek `internal`-ok, de stabil szerződésként épülnek. A generátor-DLL a `D-041` mintáját követi.
- **Következmény:** a `tools/build-generators.ps1` két DLL-t épít és ellenőriz. A konkrét kirajzolási szinteket a `D-058` rögzíti.

### D-060 – Inspector C1 részletszabályai
- **Státusz:** Javasolt (P06-T03…T06, 2026-11-29). Az 1. és a 6. pont **[FELTÉTELEZÉS]**: a tulajdonos felülbírálhatja.
- **Döntés:**
  1. **Multi-edit feltétel:** a `ShowIf`, `HideIf`, `EnableIf`, `DisableIf` és az `InfoBox.VisibleIf` feltétele csak akkor igaz, ha minden kijelölt objektumon igaz. Az ismeretlen vagy hibás feltétel nem rejt el és nem tilt le semmit; jelzése NXL2002 vagy NXL2003, így egy elírás nem tüntet el adatot.
  2. **`OnValueChanged` és Undo:** csak a felhasználó inspectorbeli módosítására fut. Az Undo-lépése egyesül a módosításéval (`Undo.CollapseUndoOperations`). Undo/Redo-ra nem fut, mert ott egy újabb rögzítés elvágná a Redo-láncot. Eltérés az attribútum első tervezetétől; a dokumentáció ennek megfelelően javítva.
  3. **Vezérlőválasztás:** az `int`, `long`, `float`, `double`, `bool` és `string` mező konkrét UI Toolkit-vezérlőt kap (`D-058` 7.). Minden más, továbbá minden olyan mező, amelyen Unity-`PropertyAttribute` van (`Range`, `Tooltip`, `Header`, `TextArea` stb.), `PropertyField`-et kap, így a Unity saját attribútumai és a felhasználói drawerek változatlanul működnek (REQUIREMENTS 5.5).
  4. **Beágyazott szerializált osztályok mezői:** a C1-ben a Unity rajzolja őket. Rajtuk csak a tag nélküli attribútumok (`ReadOnly`, `Required`, `InfoBox` `VisibleIf` nélkül) hatnak, a 3. szinten. A teljes támogatás a P07 része (FR-INS-06).
  5. **A generátor nem ad fordítási diagnosztikát** (eltérés a P06 tervétől, amely L2-diagnosztikát írt). A konfigurációs hibákat (NXL2002…2007) a futás jelzi, típusonként egyszer. Ok: a `-warnaserror+` mellett egy generátor-figyelmeztetés a felhasználó buildjét törné, és a tesztassemblyk szándékosan hibás attribútumai miatt `-nowarn` kellene. Újragondolandó a P12 publikus API-jával.
  6. **Az NFR-04 „első kirajzolás” definíciója:** egy új inspector-példány felépítése és panelre csatolása meleg editorban, 10 minta mediánja. A processz legelső kirajzolását (JIT, stílusbetöltés: 111–127 ms) a teszt jelenti, de nem kapu (A-11).
  7. **Reflection a forró úton:** a reflection-tartalék egyszer lefordított, típusos delegáltakkal olvas (K-25); a frissítés minden úton allokációmentes.
- **Következmény:** a P07 a 4. pontot (beágyazott tagok), a kifejezéseket (FR-INS-07) és a `MemberSource`-t (FR-INS-06) ugyanerre a fára és processzorláncra építi.
- **Megerősítve (2026-11-29, P07-T00, `D-061` 3.):** az 1. pont (multi-edit) a tulajdonos döntésével Elfogadva, és a P07 kifejezéseire is érvényes.

### D-061 – P07 indítás és az indítókérdések
- **Státusz:** Elfogadva (tulajdonos, 2026-11-29, a `docs/handoffs/phase-06-handoff.md` 6. fejezetének kérdéseire). Az 1. pont útvonal-része Javasolt **[FELTÉTELEZÉS]**: a tulajdonos a telepítés módját megadta, a játék projektjének útvonalát nem.
- **Felmérés (2026-11-29):** a `main` = `origin/main` (`373a21a`, pusholva); a `com.nexyl.inspector/v0.1.0` tag csak helyben van (`git ls-remote --tags origin`). Telepítve: 6000.6.11f1 és 7000.0.0a22; .NET 10.0.404; a Hub fut. A kiindulás zöld: dotnet 224 + 17; 6.6 és 7: EditMode 106/106, PlayMode 6/6; Performance (`-Graphics`) 7/7 mindkettőn (`artifacts/p07-baseline/`).
- **Döntés:**
  1. **Saját játék:** a csomagok `file:` hivatkozással kerülnek a játék manifestjébe; push nem kell hozzá. Amíg az útvonal nincs meg, a P07-T07 blokkolt, és a P06 4. és a P05 4. feltétele nyitva marad (helyettesítő: a Sandbox-demó). Fájdalomnapló nincs (U-01 nyitva).
  2. **Push:** a tulajdonos nem kérte; a `com.nexyl.inspector/v0.1.0` tag helyben marad.
  3. **Multi-edit:** marad a „minden objektumon igaz” szabály (`D-060` 1. → Elfogadva), a kifejezésekre is.
  4. **Kifejezésnyelv:** A szint: tagok, literálok, logikai és összehasonlító operátorok; nincs aritmetika és nincs metódushívás argumentummal (részletek: `D-062`).
  5. **A 2. hullám sorrendje:** ValueDropdown → polimorf típusválasztó → ValidateInput, utána a ROADMAP sorrendje (TabGroup, InlineEditor, AssetsOnly/SceneObjectsOnly, MinMaxSlider, PreviewField).
  6. **Unity 7 Preview:** nem jelent meg (S-44, 2026-11-29). A `Sandbox/Unity7` a 7000.0.0a22-n marad, tájékoztató jelleggel.
- **Felülvizsgálat:** ha a tulajdonos megadja a játék útvonalát, a T07 azon fut, és az 1. pont lezárul.
- **Kiegészítés (2026-11-29, P07-T07):** a tulajdonos szerint játékprojekt még nincs („Nincs még”). A P07-T07 nyitva marad; a P06 4. és a P05 4. feltétele a P08-ba kerül át (helyettesítő: a Sandbox-demó és a P07 L3-tesztjei).

### D-062 – Inspector-kifejezésnyelv (FR-INS-07, T4)
- **Státusz:** Elfogadva (tulajdonos, 2026-11-29, a P07 tervének jóváhagyásakor; a mélység: `D-061` 4.).
- **Kontextus:** a feltételek (`ShowIf`, `EnableIf`, `InfoBox.VisibleIf`, a P07-ben `ValueDropdown`, `ValidateInput`) a `"@..."` alakkal kifejezést is kaphatnak. A kifejezés a felhasználó kódjában lévő string, tehát adat: nem futhat belőle tetszőleges kód (`D-012`, Asset Store 2.5.g).
- **Opciók:**
  | | **A: tagok, literálok, logika, összehasonlítás (választott)** | A + aritmetika | B: metódushívás argumentummal |
  |---|---|---|---|
  | Előny | Kicsi, teljesen tesztelhető; nincs kódfuttatás; allokációmentesen kiértékelhető | Rugalmasabb feltételek | Odin-közeli |
  | Hátrány | Számított feltételhez bool tag kell | Nagyobb parser és több típusszabály | Nagy támadási felület, mellékhatások, boxolás |
- **Döntés:**
  1. **Nyelvtan:**
     ```
     expr       := or
     or         := and ( "||" and )*
     and        := unary ( "&&" unary )*
     unary      := "!" unary | comparison
     comparison := primary ( ("==" | "!=" | "<" | "<=" | ">" | ">=") primary )?
     primary    := literal | path | "(" expr ")"
     path       := ident ( "." ident )*
     literal    := "true" | "false" | "null" | number | 'string' | "string"
     ```
     A `"@"` előtag után áll; a szóközök tetszőlegesek. Az összehasonlítás nem láncolható (`a < b < c` szintaktikai hiba).
  2. **Feloldás:**
     - Az első azonosító a vizsgált objektum mezője, property-je vagy paraméter nélküli metódusa (privát is), ahogy a `MemberAccessor`-nál.
     - A további szegmensek csak **mezők** lehetnek, beágyazott `[Serializable]` osztályon vagy structon át. `UnityEngine.Object` tagjain a lánc nem megy át, csak a `null`-összevetés megengedett. Így idegen getter nem fut.
     - **Enum:** a `_mode == Mode.Fast` jobb oldala a bal oldal statikus enum-típusán belül, név szerint oldódik fel (`Enum.GetNames` a már ismert típuson). Típuskeresés stringből nincs.
     - A beágyazott osztály tagján (T04) a feloldás a tartalmazó objektumra vonatkozik.
  3. **Típusok:**
     - bool;
     - szám (a `double`, `float`, `int`, `long` és a többi egész szám közösen hasonlítható);
     - enum, string (`==`, `!=`, ordinális);
     - objektum-referencia (csak `== null` és `!= null`).
     - A gyökérnek boolnak kell lennie.
     - A típushibák kötéskor derülnek ki.
  4. **Biztonsági korlátok:**
     - nincs:
       - argumentumos hívás, értékadás, indexelő;
       - `typeof`, `new`, cast, aritmetika, lambda;
       - `Type.GetType` és `Assembly.GetType` (a `ForbiddenApiScanTests` is tiltja);
     - reflection csak a kötéskor és csak a vizsgált típus és a mezőlánc típusain;
     - kiértékeléskor csak generált hozzáférő vagy egyszer lefordított, típusos delegált fut (K-25);
     - legfeljebb 256 karakter, 64 AST-csomópont és 16 zárójelmélység.
     - A korlát túllépése szintaktikai hiba, nem kivétel. A parser és a binder soha nem dob kivételt a felhasználói inputra (fuzz-jellegű L1-teszt).
  5. **Kiértékelés:**
     - allokációmentes: a `ExprValue` struct nem boxol, a lefordított csomópont-tömb előre foglalt;
     - multi-edit: objektumonként kiértékelve, a „minden objektumon igaz” szabállyal (`D-060` 1.);
     - a kiértékelés közben dobott kivétel (a felhasználó getterében) NXL2006, egyszer naplózva.
  6. **Diagnosztika:**
     - `NXL2008`: szintaktikai hiba, pozícióval és a várt tokennel („Expected ')' at column 11 in '@(_a && _b'.”);
     - `NXL2009`: kötési hiba (ismeretlen tag, típuseltérés, nem bool gyökér);
     - a `NXL2003` Felváltva: már nem keletkezik, a kód foglalt marad.
     - A hibás kifejezés semmit nem rejt el és nem tilt le (`D-060` 1.).
  7. **Hely:**
     - `Packages/com.nexyl.inspector/Editor/Pure/Expressions/` (Unity-független, L1);
     - a generátor a kifejezésekben hivatkozott tagokra típusos hozzáférőt emel ki (elrendezésformátum 2);
     - nem `partial` típusnál a lefordított delegált a tartalék.
  8. **Lefedettség (ROADMAP P07):** a `Nexyl.Inspector.Editor.Expressions` sorlefedettsége az L1-ben legalább 90%. Mérés: `coverlet.collector` (MIT, rögzített verzió, csak a tesztprojektben, `D-003`) és `tools/verify-coverage.ps1`.
- **Következmény:** a számított feltételhez a felhasználó bool property-t ír. Ha az aritmetikára háromszor szükség lesz (`D-004`), új döntés bővíti a nyelvtant.

### D-063 – FR-INS-06 hatóköre a P07-ben
- **Státusz:** Elfogadva (tulajdonos, 2026-11-29, a P07 tervével).
- **Kontextus:** az FR-INS-06 a property-k és a nem szerializált tagok szerkesztését kéri (`MemberSource`), de a tag megjelenítéséhez jelölő kell. A `ShowInInspector` a REQUIREMENTS-ben az FR-INS-13-ban (P12) szerepel. A „statikus inspector” statikus tagok szerkesztését jelentené, de a statikus érték nem tartozik `UnityEngine.Object`-hez, így a Unity Undo nem tudja rögzíteni.
- **Döntés:**
  1. A P07-ben bekerül a `[ShowInInspector]` (`Nexyl.Inspector`, `[Conditional("UNITY_EDITOR")]`). Hatása: a property, a nem szerializált mező, illetve egy szerializált, de rejtett tag megjelenik az inspectorban.
  2. Az FR-INS-13-ból a P12-ben a listakeresés és a lapozás marad.
  3. A vizsgált típus **statikus** `[ShowInInspector]` tagja csak olvashatóan jelenik meg. A külön statikus inspectorablak az FR-INS-11-gyel (menüfás ablakok) a P12-ben jön.
  4. A paraméteres `[Button]` az FR-INS-06 része; paraméter lehet `int`, `long`, `float`, `double`, `bool`, `string`, enum vagy `UnityEngine.Object`.
- **Következmény:** a `REQUIREMENTS.md` FR-INS-06 és FR-INS-13 sora a P07 zárásakor pontosodik.

### D-064 – Nem szerializált tag írása Undo-val
- **Státusz:** Elfogadva (tulajdonos, 2026-11-29, a P07 tervével). Ha a T03 bukó tesztje után a megoldás nem stabil, a tartalék az A opció, új döntéssel.
- **Kontextus:** az `Undo.RecordObjects` csak a szerializált állapotot menti. Egy szerializált mezőt író setter ezért Undo-képes, egy tisztán nem szerializált mező vagy property nem. A ROADMAP P07 feltétele: „a nem szerializált tagok szerkesztése Undo-képes”.
- **Opciók:**
  | | A: a tisztán nem szerializált tag csak olvasható | **B: rejtett `ScriptableObject`-proxy (választott)** | C: saját Undo-verem |
  |---|---|---|---|
  | Előny | Egyszerű, biztonságos | Valódi Undo/Redo a Unity veremben, publikus API-val | Teljes kontroll |
  | Hátrány | A feltétel csak részben teljesül | Több mozgó rész (`undoRedoEvent`) | Két verem nem szinkronizálható |
- **Döntés:**
  1. Írás előtt `Undo.RecordObjects(célok + proxy)`. A proxy (`MemberUndoState`, `HideFlags.HideAndDontSave`) szerializált mezőjébe kerül a tag azonosítója és az új érték objektumonként. Utána a setter fut minden célon.
  2. Undo és Redo után az `Undo.undoRedoEvent` a proxy visszaállított állapotából a setteren át újra beírja az értéket.
  3. Minden írás után `EditorUtility.SetDirty` és `PrefabUtility.RecordPrefabInstancePropertyModifications` fut a célokon. Így a setter által írt szerializált mező prefab override lesz.
  4. Támogatott értéktípusok: `int`, `long`, `float`, `double`, `bool`, `string`, enum és `UnityEngine.Object`. Minden más tag csak olvasható, és egy Info-szintű tippet kap.
  5. Reflection-írás csak a `MemberSource`-ban lehet, és előtte `Undo.RecordObjects` áll (az `InspectorWriteRuleScanTests` kikényszeríti).
- **Következmény:** a szerializált backing field-del rendelkező property-k a Unity saját Undo-jával is helyesek. A proxy csak a tisztán nem szerializált állapotot pótolja.
- **Megvalósítva (2026-11-29, P07-T03):** `MemberSource`, `MemberUndoState`, `MemberAccess`. A bukó L3 (`UndoRedo_Member…("PureTarget")`) egy csapdát tárt fel: Undo után a null objektumreferencia „fake null” (K-26). Ennek javítása után 6 tagfajta × 3 ág zöld a 6.6-on és a 7-en; a tartalék (A opció) nem kellett.

### D-065 – Beágyazott szerializált osztályok tagjai (P07-T04)
- **Státusz:** Javasolt (2026-11-29). Eltér a P07 tervétől, amely a tömb- és listaelemeket és a generált elrendezést is a T04-be tette.
- **Kontextus:** a `D-060` 4. pontja szerint a beágyazott osztály tagjain a C1-ben csak a tag nélküli attribútumok hatnak. A P07-ben a feltételeknek is a beágyazott példányon kell működniük, Undóval, prefabbal, multi-edittel. A tömbelemeknél a listák kirajzolása (újrarendezés, hozzáadás) teljes saját listadrawert kívánna; az FR-INS-13 (listakeresés, lapozás) a P12-ben jön.
- **Döntés:**
  1. Egy `[Serializable]` **osztály** típusú mező csoport lesz (foldout), ha a típusának vannak Nexyl-attribútumai. A tagjai saját `ProcessorContext`-et kapnak; a feltételek és a kifejezések a beágyazott példányon értékelődnek ki (lefordított mezőlánc, `FieldPath`). A mező saját attribútumai (például a `ShowIf`) a vizsgált típuson oldódnak fel, és az egész csoportra hatnak. Legfeljebb 4 szint.
  2. A beágyazott **struct**ot, a tömböt és a listát a Unity rajzolja, mint a C1-ben (a structot olvasni minden frissítéskor boxolás lenne, NFR-04).
  3. A beágyazott típus elrendezése reflectionből jön (lefordított delegáltakkal olvasva); a generátor csak `MonoBehaviour`- és `ScriptableObject`-típusokra fut.
  4. Beágyazott osztályban a `[Button]`, a `[ShowInInspector]` és az `[OnValueChanged]` nem működik (a metódust a vizsgált típuson keresné); a `NotifyValueChanged` ilyenkor nem hív semmit.
- **Következmény:** a tömb- és listaelemek attribútumai a P12-ig a Unity rajzolására maradnak (FR-INS-13 mellett tervezendő). Felülvizsgálat: ha a saját játékban háromszor hiányzik (`D-004`).

## 3. Feltételezések

| ID | Feltételezés | Típus | Mi történik, ha téves | Ellenőrzés |
|---|---|---|---|---|
| A-01 | 1 fejlesztő, kb. 1 FTE | [FELTÉTELEZÉS] | A becslések arányosan nőnek | **2026-11-28 (P02):** nincs eltérő válasz → az alapértelmezés (1 FTE) érvényes **[FELTÉTELEZÉS]** |
| A-02 | A fejlesztői gép OS-e ismeretlen, ezért a szkriptek platformfüggetlenek (PowerShell 7) | Igazolva, módosítva | Ha csak Windows: egyszerűsíthető | **2026-11-28 (P02):** Windows 11 Pro (felmérés). A PowerShell 7 nincs telepítve; a tulajdonos a Windows PowerShell 5.1-et választotta. A szkriptek az 5.1-en és a pwsh 7-en is futnak (a CI Linuxon pwsh-t használ) → `D-037` |
| A-03 | GitHub, privát repó | Igazolva, módosítva | Más szolgáltatónál a CI-t át kell írni | **2026-11-28 (P02):** a `monolithdragon/nexyl` egy másik, nyilvános projekt, ezért a repó neve `monolithdragon/nexyl-unity` (privát) → `D-038` |
| A-04 | Unity Personal licenc | Igazolva | Pro licenccel a `D-026` C opció olcsóbb | **2026-11-28 (P02):** a Hub licencfájlja Personal jogosultságot tartalmaz (felmérés). A `D-026` A opció marad |
| A-05 | .NET 10 SDK (LTS) a fejlesztői gépen | Igazolva | Más SDK-verzióval a `global.json` módosul | **2026-11-28 (P02):** a 10.0.404 telepítve, a `global.json`-ban rögzítve (`rollForward: latestFeature`) |
| A-06 | Unity 7 Preview 2026 decemberében, teljes kiadás 2027 Q1-ben | [SZOLGÁLTATÓFÜGGŐ] | A Reload Doctor időablaka változik | Folyamatos (S-17). **2026-11-28 (P03-T01):** a terv változatlan; a Preview még nem jelent meg, a legfrissebb a 7000.0.0a22 alpha (S-34) |
| A-07 | A GTK API kísérleti és változik | **Részben cáfolva (2026-11-28, P03-T02)** [SZOLGÁLTATÓFÜGGŐ] | A Graph ütemterve csúszik | A GTK a 6000.4-től editor-modul (S-35). A dokumentált API a 6.6 és a 7000.0.0a22 között csak bővült: 193 → 383 tag, 0 eltávolított. A spike ugyanazzal a forrással fordul és fut mindkettőn. A 6.2–6.3-as csomag (0.4.0-exp.2, K-02) más terjesztés, és nem teszteltük. A vizualizációs API instabil marad (K-03) |
| A-08 | A fizetős UPM Asset Store-on való elérhetősége bizonytalan | **Nyitva, ellentmondásos források (2026-11-28, P03-T07)** [SZOLGÁLTATÓFÜGGŐ] | A fizetős termék `.unitypackage`-ként jelenik meg | A 6.4-es kézikönyv szerint nincs fizetős UPM (S-37); a Publisher Portal 2026-os revenue-oldala UPM-vásárlásról ír (S-38). A regisztrációkor a portálon igazolandó, legkésőbb a P09 előtt (`D-049`) |
| A-09 | Asset Store technikai név: `com.publisher.product[.package]` | **Igazolva (2026-11-28, P03-T07)** [SZOLGÁLTATÓFÜGGŐ] | `D-008` | S-38: a namespace fordított DNS (domain) vagy a Persona-ellenőrzött jogi név. A regisztrációkor rögzül, és csak a supporton át módosítható. A termékek között megosztott függőség külön termék → `D-048` |
| A-10 | A Unity 7 source generator-követelménye (Roslyn 4.3, netstandard2.0) változhat | **Igazolva a 7000.0.0a22-n (2026-11-28, P03-T06)** [SZOLGÁLTATÓFÜGGŐ] | A generátor újrafordítása vagy elágaztatása | A P02-es generátor-DLL változatlanul működik: az IL2CPP smoke `NEXYL_SMOKE_OK`. A Unity 7 viszont **C# 14**-gyel fordít (K-10). A Preview-n megismétlendő |
| A-11 | Az NFR-04 teljesítménycéljai kezdeti értékek | Részben igazolva (2026-11-28) | Átkalibrálás | P02-T12 (i7-9750H, 16 GB, NVMe, 6000.6.11f1, batchmode): Nexyl-bootstrap 0,02 ms, lifecycle-reset < 1 ms, play mode-belépés 29,8 ms (medián, domain reload nélkül), domain reload 2,4 s. A „≤ 100 ms Nexyl-init” cél teljesül; az NFR-04 nem változik. A többi célt (inspector, scan, szerializáló, graph) a saját fázisa méri. **P06-T01 (2026-11-29):** az inspector első kirajzolása 200 mezőn, konkrét vezérlőkkel, meleg mediánban 6,6 ms (6.6) és 8,8 ms (7); a processz legelső kirajzolása (JIT, stílusbetöltés) 69 ms (6.6) és 26–38 ms (7); a `PropertyField`-út meleg mediánja 37–52 ms, ezért kizárva (`D-058` 7.); tétlenül 0 bájt. **[FELTÉTELEZÉS]** Az „első kirajzolás ≤ 50 ms” egy új inspector-példány első felépítése meleg editorban; a processz egyszeri bemelegítését a T06 külön méri és jelenti. **P06-T06 (2026-11-29, a termékkód, D3D12 batchmode, `artifacts/perf/`, `artifacts/perf-unity7/`):** 200 mező első kirajzolása (editor + Nexyl-UI + panelre csatolás) meleg mediánban 12,1 ms (6.6) és 11,5 ms (7), max 25 ms és 42 ms; a processz legelső kirajzolása 111 ms és 127 ms (jelentve, nem kapu); újrarajzolás 0,017 ms és 0,019 ms; tétlenül 0 bájt; a generált elrendezés 0,027 ms és 0,008 ms, a reflection-alapú 0,26 ms és 0,33 ms. **P07-T06 (2026-11-29, `InspectorC2PerformanceTests`, `artifacts/p07-t06/`):** 200 tag 50 kifejezéses feltétellel, 20 `[ShowInInspector]` taggal és 2. hullámos mezőkkel: első kirajzolás meleg medián 12,5 ms (6.6) és 12,1 ms (7), max 25 és 32 ms; a processz legelső kirajzolása 174 ms (jelentve, nem kapu); újrarajzolás 0,056 és 0,034 ms; tétlenül 0 bájt; egy négytagú kifejezés kiértékelése 0 bájt, 0,9–1,2 µs (6.6) és 0,14–0,15 µs (7). Az NFR-04 nem változik |
| A-12 | A saját játék Unity 6.3 LTS-en vagy újabbon fut | Igazolva | Régebbi verzióhoz a minimumot újra kell gondolni | **2026-11-28 (P02):** a tulajdonos szerint a játék a 6.6-on vagy újabbon fut. **P03 kapu:** a minimum 6000.6 (`D-045`) |
| A-13 | Az editor UI és a publikus dokumentáció angol | [FELTÉTELEZÉS] | Lokalizációs réteg kell | P04 előtt |
| A-14 | UPM git-függőség `?path=` és `#tag` paraméterrel monorepóból | **Igazolva (2026-11-28, 6000.6.11f1)** | Csomagonkénti repó vagy registry kell | P02-T13: üres próbaprojektben a `https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.core#com.nexyl.core/v0.1.0` feloldódott (`source: git`, hash `e6973e3`), a `Nexyl.Core` lefordult, 0 hiba és 0 figyelmeztetés. A `/` jelet tartalmazó tagnév is működik. Privát repónál a Unity git-hívásának nem interaktív hitelesítés kell (K-07). A `D-007` változatlan |
| A-15 | A `file:` relatív útvonal a manifest mappájához viszonyul | **Igazolva (2026-11-28)** | Útvonal-korrekció | P02-T05: a `Sandbox/UnityLatest/Packages/manifest.json` hivatkozása `file:../../../Packages/com.nexyl.core` (a `Packages/` mappához képest). A `packages-lock.json` szerint `source: local`, a csomag lefordul, és a friss klónban is működik (`verify-clean-import`) |
| A-16 | A Pipeline-adapter Version Defines-szal feltételesen fordítható | **Igazolva (2026-11-28, 6000.6.11f1, P03-T05)** | Reflection-alapú regisztráció kell (de nem belső API!) | Csomag nélkül és 0.10.0-exp.1-gyel az adapter kimarad, 1.0.1-gyel fordul. A `CommandRegistry.DiscoverCommands()` megtalálja a `[CliCommand]`-ot; mindhárom változat 0 hiba és 0 figyelmeztetés. Az attribútumok a `Unity.Pipeline.Attributes` assemblyben vannak (`U-08`). A Pipeline dokumentációja maga is ezt a mintát ajánlja |
| A-17 | Assemblynkénti `csc.rsp` (warnaserror, nullable) működik csomagban | **Igazolva (2026-11-28, 6000.6.11f1 és 7000.0.0a22)**; a 6.3-on nem ellenőrizve (`D-044`), a `D-045` óta nem szükséges | Figyelmeztetés-ellenőrzés CI-szkriptből | P02-T11: a `tools/verify-warnings-as-errors.ps1` szerint a CS0219 és a CS8600 hiba lett a `Nexyl.Core`-ban → `D-042` |
| A-18 | A GTK és a Unity-csomagok licence engedi a függőséget fizetős termékben | **Igazolva (2026-11-28, P03-T02)** | Más gráf-szerkesztő stratégia | A 6.4+-on a GTK az Editor része (modul); a régi csomag licence a Unity Package Distribution License. A Nexyl csak hivatkozik rá, nem terjeszti (`DATA_SOURCES.md` 7.) |
| A-19 | Publikus API-val megoldható a globális Nexyl-inspector | **Igazolva (2026-11-29, P06-T01, 6000.6.11f1 és 7000.0.0a22)** | Opt-in modell (alaposztály vagy attribútum) | `Spikes/p06-inspector`: a fallback editor (`isFallback = true`) minden saját editor nélküli típust lefed, a beépítetteket érintetlenül hagyja; a generált, típusonkénti editor egy idegen, nem fallback globális editorral szemben is nyer; a `PropertyDrawer`-tartalék minden változatban feloldódik; a playerben nincs `UnityEditor`-hivatkozás → `D-058` |
| A-20 | A „Nexyl” név szabadon használható (védjegy, domain) | **Cáfolva nyilvános névként (2026-11-28, P03-T08)** | Névváltás | A `nexyl.com`, `.net` és `.app` foglalt; a név más termékeken is fut, egyiknél jogi vitával (S-39). Belső kódnévként marad; nyilvános termék- és publisher-név a P09 előtt (`D-048`). Kézi védjegy-ellenőrzés (TMview, WIPO) a tulajdonos teendője |
