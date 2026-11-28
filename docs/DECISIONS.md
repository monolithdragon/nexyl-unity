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
| D-005 | 2026-11-28 | Minimum Unity 6.3 LTS, CI-mátrix | Javasolt (P03-ban megerősítendő) |
| D-006 | 2026-11-28 | Nyelvi szint: C# 9, .NET Standard 2.1 API | Javasolt |
| D-007 | 2026-11-28 | Monorepo, csomagonkénti SemVer, belső terjesztés git URL-lel | Javasolt |
| D-008 | 2026-11-28 | `com.nexyl.*` csomagnév munkanévként | Nyitott (határidő: P03 kapu) |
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
| D-025 | 2026-11-28 | Terjesztési csatorna az első nyilvános kiadáshoz | Nyitott (határidő: P03 kapu) |
| D-026 | 2026-11-28 | Unity-licenc stratégia a CI-hoz | Nyitott (alapértelmezés: A opció) |
| D-027 | 2026-11-28 | Az ingyenes csomagok licence | Nyitott (határidő: P04 előtt) |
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
- **Státusz:** Nyitott. **Határidő:** a P03 kapu (az első nyilvános kiadás előtt, mert később a névváltás minden fogyasztónak törő változás).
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
- **Státusz:** Nyitott. **Határidő:** P03 kapu. **[SZOLGÁLTATÓFÜGGŐ]**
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
| A-11 | Az NFR-04 teljesítménycéljai kezdeti értékek | Részben igazolva (2026-11-28) | Átkalibrálás | P02-T12 (i7-9750H, 16 GB, NVMe, 6000.6.11f1, batchmode): Nexyl-bootstrap 0,02 ms, lifecycle-reset < 1 ms, play mode-belépés 29,8 ms (medián, domain reload nélkül), domain reload 2,4 s. A „≤ 100 ms Nexyl-init” cél teljesül; az NFR-04 nem változik. A többi célt (inspector, scan, szerializáló, graph) a saját fázisa méri |
| A-12 | A saját játék Unity 6.3 LTS-en vagy újabbon fut | Igazolva | Régebbi verzióhoz a minimumot újra kell gondolni | **2026-11-28 (P02):** a tulajdonos szerint a játék a 6.6-on vagy újabbon fut. A 6.3-as minimum (`D-005`) felülvizsgálata a P03 kapun nyitott pont |
| A-13 | Az editor UI és a publikus dokumentáció angol | [FELTÉTELEZÉS] | Lokalizációs réteg kell | P04 előtt |
| A-14 | UPM git-függőség `?path=` és `#tag` paraméterrel monorepóból | **Igazolva (2026-11-28, 6000.6.11f1)** | Csomagonkénti repó vagy registry kell | P02-T13: üres próbaprojektben a `https://github.com/monolithdragon/nexyl-unity.git?path=/Packages/com.nexyl.core#com.nexyl.core/v0.1.0` feloldódott (`source: git`, hash `e6973e3`), a `Nexyl.Core` lefordult, 0 hiba és 0 figyelmeztetés. A `/` jelet tartalmazó tagnév is működik. Privát repónál a Unity git-hívásának nem interaktív hitelesítés kell (K-07). A `D-007` változatlan |
| A-15 | A `file:` relatív útvonal a manifest mappájához viszonyul | **Igazolva (2026-11-28)** | Útvonal-korrekció | P02-T05: a `Sandbox/UnityLatest/Packages/manifest.json` hivatkozása `file:../../../Packages/com.nexyl.core` (a `Packages/` mappához képest). A `packages-lock.json` szerint `source: local`, a csomag lefordul, és a friss klónban is működik (`verify-clean-import`) |
| A-16 | A Pipeline-adapter Version Defines-szal feltételesen fordítható | **Igazolva (2026-11-28, 6000.6.11f1, P03-T05)** | Reflection-alapú regisztráció kell (de nem belső API!) | Csomag nélkül és 0.10.0-exp.1-gyel az adapter kimarad, 1.0.1-gyel fordul. A `CommandRegistry.DiscoverCommands()` megtalálja a `[CliCommand]`-ot; mindhárom változat 0 hiba és 0 figyelmeztetés. Az attribútumok a `Unity.Pipeline.Attributes` assemblyben vannak (`U-08`). A Pipeline dokumentációja maga is ezt a mintát ajánlja |
| A-17 | Assemblynkénti `csc.rsp` (warnaserror, nullable) működik csomagban | **Igazolva (2026-11-28, 6000.6.11f1 és 7000.0.0a22)**; a 6.3-on nem ellenőrizve (`D-044`), a `D-045` óta nem szükséges | Figyelmeztetés-ellenőrzés CI-szkriptből | P02-T11: a `tools/verify-warnings-as-errors.ps1` szerint a CS0219 és a CS8600 hiba lett a `Nexyl.Core`-ban → `D-042` |
| A-18 | A GTK és a Unity-csomagok licence engedi a függőséget fizetős termékben | **Igazolva (2026-11-28, P03-T02)** | Más gráf-szerkesztő stratégia | A 6.4+-on a GTK az Editor része (modul); a régi csomag licence a Unity Package Distribution License. A Nexyl csak hivatkozik rá, nem terjeszti (`DATA_SOURCES.md` 7.) |
| A-19 | Publikus API-val megoldható a globális Nexyl-inspector | [ELLENŐRIZENDŐ: P06] | Opt-in modell (alaposztály vagy attribútum) | P06 spike |
| A-20 | A „Nexyl” név szabadon használható (védjegy, domain) | **Cáfolva nyilvános névként (2026-11-28, P03-T08)** | Névváltás | A `nexyl.com`, `.net` és `.app` foglalt; a név más termékeken is fut, egyiknél jogi vitával (S-39). Belső kódnévként marad; nyilvános termék- és publisher-név a P09 előtt (`D-048`). Kézi védjegy-ellenőrzés (TMview, WIPO) a tulajdonos teendője |
