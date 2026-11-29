# Nexyl – Fogalomtár és adatdefiníciók

Állapot: P01, 2026-11-28. Ezek **tervezési szintű** definíciók: a mezőnevek irányadók, a pontos típusokat az adott fázis rögzíti, és ezt a fájlt frissíti. Jelölések: lásd `PROJECT_STATE.md`.

## 1. Fogalomtár

### 1.1 Projekt és szervezés
| Fogalom | Definíció |
|---|---|
| **Nexyl** | A teljes framework és ökoszisztéma (csomagok, eszközök, termékek). |
| **Csomag (package)** | Önállóan verziózott UPM-egység (`com.nexyl.*`), saját `package.json`-nal. |
| **Modul** | Egy csomag funkcionális egysége (pl. Setup, Workflow). Gyakran megegyezik a csomaggal. |
| **Termék** | Kívülről terjesztett csomag vagy csomagcsoport (Reload Doctor, Graph Runtime). |
| **Vertikális modul** | Egy domén-specifikus megoldás a Graph Runtime-ra építve (dialógus, küldetés, állapotgép). |
| **Réteg** | Az `ARCHITECTURE.md` 4. fejezetének szintjei. Egy réteg csak az alatta lévőket használhatja. |
| **Sandbox** | Fejlesztői Unity-projekt (`Sandbox/<verzió>/`), amely `file:` hivatkozással tölti be a csomagokat. Mindig domain reload nélkül fut. |
| **Spike** | Időkorlátos, eldobható technikai kísérlet (`Spikes/`). Eredménye dokumentum, nem termékkód. |
| **Dogfooding** | A Nexylt elsőként a saját játékfejlesztésben használjuk. |
| **Fájdalomnapló** | Kéthetes napló a saját játék editoros időrablóiról (sablon: `phases/phase-01-…`). |
| **Kapu (gate)** | Fázisvégi döntési pont mérhető feltételekkel. |
| **Handoff** | Fázisvégi átadó dokumentum a következő chatnek (`docs/handoffs/`). |
| **ADR / döntés** | Rögzített architekturális vagy termékdöntés (`DECISIONS.md`). |

### 1.2 Unity-fogalmak (ahogy itt használjuk)
| Fogalom | Definíció |
|---|---|
| **Assembly / asmdef** | Fordítási egység; az asmdef fájl írja le a nevét, a hivatkozásait, a platformjait és a feltételeit. |
| **Runtime kód / Editor kód** | A buildbe kerülő kód, illetve a csak editorban futó kód. Runtime soha nem hivatkozik editorra. |
| **LTS / Update release** | Hosszú támogatású (kétéves) Unity-verzió, illetve köztes, rövidebb támogatású verzió. |
| **Domain reload** | A Mono-alapú editor teljes kód-újratöltése, amely a statikus változókat is nullázza. |
| **Code reload** | A CoreCLR (Unity 7) újratöltése; **a statikus változókat nem nullázza** (S-14). |
| **FEPM** | Fast Enter Play Mode: belépés a play mode-ba domain reload nélkül. A 6.6-tól az új projektek alapértelmezése. |
| **Lifecycle Management API** | A 6.5-ben megjelent attribútumok (pl. `[AutoStaticsCleanup]`) a statikus állapot resetjéhez (S-12). |
| **IL2CPP / AOT** | Előre fordító scripting backend; runtime reflection és kódgenerálás korlátozott, a stripping eltávolíthat kódot. |
| **Source generator** | Roslyn-bővítmény, amely fordításkor C#-kódot generál (S-05). |
| **Version Defines / Define Constraints** | asmdef-beállítások szimbólum definiálására csomag- vagy Unity-verzió alapján, illetve egy assembly feltételes fordítására (S-07). |
| **UTF** | Unity Test Framework (EditMode- és PlayMode-tesztek). |
| **GTK** | Unity Graph Toolkit: kísérleti gráf-szerkesztő keretrendszer, runtime nélkül (S-20). |
| **Pipeline** | `com.unity.pipeline`: kísérleti csomag, amely a Unity CLI-nek helyi HTTP/JSON API-n keresztül vezérelhetővé teszi az editort (S-19). |

### 1.3 Nexyl-fogalmak
| Fogalom | Definíció |
|---|---|
| **Életciklus-szolgáltatás** | A Core regisztere a statikus állapot resetjére (FR-CORE-03). |
| **Stabil hash** | Folyamatok és gépek között determinisztikus hash (64 bites), perzisztált azonosítókhoz és cache-kulcsokhoz. |
| **Parancs** | Azonosítóval, argumentumokkal, `readonly` vagy `destructive` taggel rendelkező művelet a parancsrétegben. |
| **Terv (dry-run)** | A parancs által végrehajtandó műveletek listája, végrehajtás nélkül. |
| **Parancseredmény** | Állapot, adatok, diagnosztikák, `runId`, időtartam (3.3). |
| **Diagnosztika** | Strukturált üzenet `NXL` kóddal, súlyossággal és helyhivatkozással (3.1). |
| **Naplóbejegyzés** | Működési esemény a naplózási rétegben (3.2). A diagnosztikától eltérően nem eredmény, hanem nyomkövetés. |
| **Sink** | A napló kimenete: Console, fájl vagy memória. |
| **Property tree** | Az inspector belső fája a kijelölt objektumok tagjairól. |
| **Csomópont (PropertyNode)** | A fa egy eleme (mező, property, metódus vagy csoport). |
| **Értékforrás (`IValueSource`)** | Absztrakció egy csomópont értékének olvasására és írására. Megvalósítások: `UnitySerializedSource`, `MemberSource`, `NexylSerializedSource`. |
| **Drawer / drawer-lánc** | Egy csomópont kirajzolója; a lánc prioritás szerint választ közülük, és egymásba is fűzheti őket. |
| **Attribútum-processzor** | Szabály, amely egy attribútumból a csomópont állapotát (látható, szerkeszthető, üzenetek) számolja ki minden frissítéskor (C1, P06). A C2–C4-ben attribútumokat is hozzáadhat vagy átírhat. |
| **Elrendezés (`TypeLayout`)** | Egy típus Nexyl-attribútumos tagjai és attribútumai sorformátumban (3.11). Forrása a generátor vagy a reflection; mindkettő ugyanazt adja (`D-058` 2.). |
| **Kirajzolási szintek** | 1. generált, típusonkénti editor; 2. fallback editor; 3. mező szintű `PropertyDrawer` (`D-058`). |
| **Kifejezés** | `"@..."` előtagú, korlátozott nyelvtanú kifejezés attribútum-paraméterben (pl. feltétel). |
| **Payload** | A Nexyl Serialization szöveges adatrésze (Unity-szerializált string). |
| **Típusazonosító (`NexylTypeId`)** | Stabil, ember által olvasható típusnév a payloadban, a .NET-típusnév helyett. |
| **Objektumreferencia-tábla** | Unity-szerializált lista a payloadban hivatkozott `UnityEngine.Object`-ekről; a payload indexszel hivatkozik rájuk. |
| **Migráció** | Formátum- vagy típusverzió közötti átalakító lépés. |
| **UnknownPayload** | Ismeretlen vagy nem olvasható adatrész, változatlanul megőrizve. |
| **Projektprofil** | Verziózott leírás egy projekt kívánt struktúrájáról és beállításairól (Setup). |
| **Művelet (action)** | A Setup-terv egy lépése (pl. mappa létrehozása). |
| **Statikus találat** | A Reload Doctor egy felderített statikus tagja, besorolással (3.6). |
| **Hierarchy-szabály** | Illesztési feltétel és a hozzá tartozó dekoráció (3.7). |
| **Backend (Hierarchy)** | A dekorációk kirajzolója: régi callback vagy új `Unity.Hierarchy` API. |
| **Runtime graph** | A GTK-gráfból importált, futtatható asset. |
| **Executor** | A Graph Runtime végrehajtó motorja. |

## 2. Azonosító- és elnevezési sémák

| Elem | Séma | Példa |
|---|---|---|
| Csomagnév **[FELTÉTELEZÉS: munkanév]** `D-008` | `com.nexyl.<kebab-név>` | `com.nexyl.reload-doctor` |
| Assembly | `Nexyl.<PascalNév>[.Editor][.<Integráció>][.Tests]` | `Nexyl.ReloadDoctor.Editor` |
| Namespace | Az assembly nevével egyezik | `Nexyl.Core` |
| Scripting define | `NEXYL_<NAGYBETŰS_NÉV>`; csomagjelenlét: `NEXYL_HAS_<X>` | `NEXYL_HAS_PIPELINE` |
| Naplókategória | `Nexyl.<Csomag>[.<Alrendszer>]` | `Nexyl.Setup.Plan` |
| Diagnosztikai kód | `NXL` + 4 számjegy, csomagonkénti tartomány (lent) | `NXL6003` |
| Parancsazonosító | `nexyl.<csoport>.<ige>`, snake_case (a Unity CLI konvenciója, S-18) | `nexyl.reload_doctor.scan` |
| Típusazonosító | Kisbetűs, pontokkal tagolt, legalább két szegmens, kötőjel megengedett, csak egyszer adható ki, és soha nem használható újra | `game.inventory.item-stack` |
| Git-tag | `<csomagnév>/v<semver>` | `com.nexyl.core/v0.1.0` |
| Menü | `Tools/Nexyl/<Modul>/<Parancs>` vagy `Window/Nexyl/<Ablak>` | `Window/Nexyl/Reload Doctor` |
| Projekt-ID-k | `FR-<MOD>-NN`, `NFR-NN`, `D-NNN`, `A-NN`, `R-NN`, `U-NN`, `B-NN`, `K-NN`, `S-NN`, `PNN` | `FR-RD-03` |

**Diagnosztikai kódtartományok**
| Tartomány | Csomag |
|---|---|
| NXL0001–0999 | core |
| NXL1000–1999 | serialization |
| NXL2000–2999 | inspector (2001–2099: inspector-futás, 2101–2199: parancsok) |
| NXL3000–3999 | hierarchy |
| NXL4000–4999 | setup |
| NXL5000–5999 | workflow |
| NXL6000–6999 | reload-doctor |
| NXL7000–7999 | graph |
| NXL8000–8999 | validátor |
| NXL9000–9999 | foglalt (integrációk, vertikális modulok) |

## 3. Adatentitások

### 3.1 Diagnosztika (`Diagnostic`)
| Mező | Típus | Kötelező | Leírás |
|---|---|---|---|
| `code` | string | igen | `NXL####` |
| `severity` | enum `Severity` | igen | Info, Warning, Error |
| `message` | string | igen | Angol, egymondatos, a javítást is megnevezi |
| `location.assetPath` | string | nem | Projekt-relatív, `/` elválasztóval |
| `location.assetGuid` | string | nem | Unity GUID |
| `location.objectPath` | string | nem | Hierarchia-útvonal (pl. `Root/Child`) |
| `location.propertyPath` | string | nem | `SerializedProperty.propertyPath` |
| `location.file` / `location.line` | string / int | nem | Forráshely (pl. Reload Doctor) |
| `helpAnchor` | string | igen | Horgony a csomag `Documentation~` mappájában |

### 3.2 Naplóbejegyzés (`LogEntry`)
| Mező | Típus | Leírás |
|---|---|---|
| `timestampUtc` | ISO-8601, UTC, ms pontossággal | – |
| `level` | enum `LogLevel` | Trace, Debug, Info, Warning, Error |
| `category` | string | 2. fejezet szerinti séma |
| `runId` | string vagy üres | A parancsfutás korrelációs azonosítója |
| `message` | string | – |
| `exception` | string vagy üres | Típus, üzenet, stack trace |
| `context` | string vagy üres | Objektum- vagy asset-hivatkozás (projekt-relatív) |

Fájlformátum: soronként `időbélyeg | szint | kategória | runId | üzenet`; a kivétel behúzva a következő sorokban. UTF-8, LF.

### 3.3 Parancseredmény-boríték (`CommandResult`, JSON)
| Mező | Típus | Leírás |
|---|---|---|
| `schema` | string | `nexyl.command-result/1` |
| `command` | string | Parancsazonosító |
| `runId` | string | Egyedi futásazonosító |
| `status` | enum `CommandStatus` | Succeeded, Failed, PlannedOnly, Cancelled |
| `dryRun` | bool | Csak terv készült-e |
| `startedUtc`, `durationMs` | string, int | – |
| `data` | objektum | Parancs-specifikus, saját sémaazonosítóval |
| `diagnostics` | `Diagnostic[]` | – |

### 3.4 Projektprofil (`SetupProfile`) – ScriptableObject-asset (`U-05` lezárva, `D-054`)
A `SetupProfile` asset és a `ProfileData` (Pure) ugyanazt a modellt írja le. A beépített alapprofil hivatkozása `builtin:default`.

| Mező | Leírás |
|---|---|
| `schemaVersion` | Egész szám (jelenleg 1); a migrációk erre épülnek. Újabb verzió: NXL4004 |
| `profileId`, `displayName` | Azonosítás |
| `folders[]` | Projekt-relatív útvonalak (projektgyökéren belül, T3); a hiányzó szülőmappák is létrejönnek |
| `assemblies[]` | `name`, `rootNamespace`, `folder`, `references[]`, `isEditor`; mellé `AssemblyInfo.cs` horgony kerül |
| `settings[]` | `key` (a `SetupSettingKeys` allowlistje), `value` |
| `files[]` | `target`, `content`, `mode` (CreateIfMissing, Overwrite). A script templatek is fájlok (`Assets/ScriptTemplates/`). A `Merge` mód nem készült el (`D-054`) |
| `packages[]` | Csomagnevek. **Ebben a buildben nincs hatásuk** (NXL4007, `D-029`, `D-054`) |

Tokenek: `{{PROJECT_NAME}}`, `{{PROJECT_NAMESPACE}}` (csak tokencsere, kódfuttatás nincs).

### 3.5 Setup-terv és -művelet (`SetupPlan`, `SetupAction`; JSON: `nexyl.setup-plan/1`, `nexyl.setup-apply/1`)
| Mező | Leírás |
|---|---|
| `plan.profileId`, `plan.createdUtc`, `plan.actionCount`, `plan.actions[]` | – |
| `action.kind` | enum `ActionKind`: CreateFolder, CreateFile, ModifyFile, ModifySetting, CreateAssembly (az AddPackage nem készült el, `D-054`) |
| `action.target` | Projekt-relatív útvonal vagy beállításkulcs |
| `action.before` / `action.after` | Fájlnál `fnv1a64:<hex>` tartalomhash, beállításnál az érték |
| `action.risk` | Low (új), Medium (beállítás), High (fájl felülírása) |
| `apply.applied`, `apply.rolledBack`, `apply.plan` | Az alkalmazás jelentése |

### 3.6 Statikus találat (`StaticFinding`, Reload Doctor)
| Mező | Leírás |
|---|---|
| `assembly`, `typeFullName`, `memberName` | Azonosítás |
| `memberKind` | Field, AutoProperty, Event |
| `isReadonly`, `hasInitializer` | – |
| `valueKind` | Primitive, String, UnityObject, Delegate, Collection, ReferenceType, ValueType |
| `risk` | enum `Risk`: High, Medium, Low, Ignored (szabályok: FR-RD-02) |
| `suggestion` | AutoStaticsCleanup (6.5+), GeneratedReset (6.3–6.4), NoAction, Manual |
| `location` | `file`, `line` (ha ismert, `U-06`) |
| `status` | Open, Fixed, Suppressed (indoklással) |

### 3.7 Hierarchy-szabály (`HierarchyRule`)
| Mező | Leírás |
|---|---|
| `priority` | Egész szám; nagyobb érték erősebb |
| `match` | `tag`, `layer`, `componentType`, `namePattern` (glob) – ÉS-kapcsolatban |
| `decoration` | `icon`, `color`, `style` (Header, Separator, Normal), `showComponentIcons`, `showActiveToggle`, `warnMissingScript` |

### 3.8 Konstansgenerálás konfigurációja (`ConstantsConfig`)
| Mező | Leírás |
|---|---|
| `sources[]` | Tags, Layers, SortingLayers, Scenes, (később) AnimatorParameters |
| `namespace`, `className` | Generált típus |
| `outputFolder` | Alap: `Assets/Generated/Nexyl/` |
| `autoRegenerate` | Változás esetén automatikus újragenerálás |

### 3.9 Nexyl Serialization boríték (P10-ben véglegesítendő)
| Elem | Leírás |
|---|---|
| Fejléc: `format` | Állandó: `nexyl` |
| Fejléc: `formatVersion` | Egész szám; a formátum migrációinak alapja |
| Fejléc: `typeId`, `typeVersion` | A gyökér típusazonosítója és sémaverziója |
| Törzs | Szöveges, sor- és diff-barát, determinisztikus kulcssorrenddel |
| Objektumreferencia | `ref:<index>` alak, az objektumreferencia-táblára mutat |
| Ismeretlen rész | `UnknownPayload`: változatlan, eredeti szöveg |
| Korlátok | Maximális mélység, elemszám és méret (T2), konfigurálható alapértékekkel |

### 3.10 Cache-bejegyzés fejléce (`CacheHeader`)
| Mező | Leírás |
|---|---|
| `cacheSchema` | Csomagonkénti cache-séma verziója |
| `unityVersion`, `packageVersion` | Érvénytelenítési kulcs része |
| `inputHash` | Stabil hash a bemenetekről |
| `createdUtc` | – |

### 3.11 Inspector-elrendezés (generált sorformátum, format 2, `D-058`, `D-062`)
A `Nexyl.Inspector.Generator` minden Nexyl-attribútumos, nem generikus, nem absztrakt `MonoBehaviour`- és `ScriptableObject`-típushoz `#if UNITY_EDITOR` mögött ezt generálja:
- `Nexyl.Generated.<Típus>_NexylEditor`: `[CustomEditor(typeof(T))]`, amely a `NexylEditorHook.CreateInspector`-t hívja;
- egy layout-osztályt `[NexylGeneratedLayout(typeof(T), 2)]` jelöléssel. `partial` típusnál beágyazva (`T.__NexylInspectorLayout`), különben `Nexyl.Generated.<Típus>_NexylLayout`. Statikus mezője nincs, csak metódusai vannak:

| Metódus | Tartalom | Formátum |
|---|---|---|
| `string[][] GetRows()` | Sorok, deklaráló típusonként az ősosztálytól: előbb a mezők, utána a metódusok | 1 |
| `bool TryGetBool(object target, string member, out bool value)` | A hivatkozott bool feltételek és a kifejezések bool tagjai, switch-csel | 1 |
| `bool TryInvoke(object target, string method)` | A `[Button]`- és `[OnValueChanged]`-metódusok | 1 |
| `bool TryGetNumber(…, out double value)`, `TryGetEnum(…, out long value)`, `TryGetString(…, out string value)`, `TryGetObject(…, out bool value)` | A `"@..."` kifejezések első szintű tagjai típus szerint (az objektumnál: nem null-e, a deklarált típus `!=` operátorával, így a Unity null-ellenőrzésével). A többszintű útvonalat (`a.b`) az editor lefordított delegáltja olvassa | 2 |

Az editor az 1. és a 2. formátumot is olvassa (`TypeLayout.MinFormatVersion` … `FormatVersion`); a 2. formátum metódusai opcionálisak.

| Sor | Mezők |
|---|---|
| tag | `["field", név]`, `["property", név]` (2. formátum, csak `[ShowInInspector]`-ral látszik) vagy `["method", név]` |
| attribútum | `["attr", tag, fajta, a0, a1, a2]`: a `fajta` az attribútum neve `Attribute` nélkül; `a0`, `a1` a konstruktorargumentumok sorrendben (bool: `true`/`false`, enum: egész, float: `R` invariáns); `a2` az `InfoBox.VisibleIf` |

Az ismeretlen sorfajtát és a nyitott tag nélküli attribútumot az olvasó figyelmen kívül hagyja; így az újabb generátor kimenete is olvasható marad. A formátum változásához új formátumverzió és teszt kell.

### 3.12 Inspector-beállítás és -parancsok
| Elem | Leírás |
|---|---|
| `UserSettings/Nexyl/Inspector.json` | `_schemaVersion` (1), `_enabled` (alap: `true`). Felhasználónkénti, nem verziókezelt (`D-017`). Újabb sémát nem ír felül |
| EditorPrefs `Nexyl.Inspector.Foldout.<típus>.<útvonal>` | A FoldoutGroup és a beágyazott osztály foldoutjának nyitott állapota felhasználónként |
| EditorPrefs `Nexyl.Inspector.Tab.<típus>.<útvonal>` | A TabGroup kiválasztott fülének indexe felhasználónként (P07) |
| `MemberUndoState` (rejtett `ScriptableObject`, `HideAndDontSave`) | A `[ShowInInspector]` tagok Undo-proxyja (`D-064`): bejegyzésenként cél, tagnév, verzió és érték (`long`, `double`, `string`, objektumreferencia). Nem mentődik; kódkiürítéskor törlődik |
| `nexyl.inspector.describe` → `nexyl.inspector-describe/1` | `type`, `layoutSource` (`generated`/`reflection`), `generatedLayoutClass`, `hasNexylAttributes`, `members[]` (`name`, `kind`, `attributes[]` (`kind`, `arg0..2`)), `issues[]` (`code`, `message`) |
| `nexyl.inspector.set_enabled` → `nexyl.inspector-enabled/1` | `enabled`, `changed`, `settingsFile` |

## 4. Felsorolt típusok
| Enum | Értékek |
|---|---|
| `LogLevel` | Trace, Debug, Info, Warning, Error |
| `Severity` | Info, Warning, Error |
| `CommandStatus` | Succeeded, Failed, PlannedOnly, Cancelled |
| `CommandKind` (tag) | ReadOnly, Destructive |
| `ActionKind` | CreateFolder, CreateFile, ModifyFile, ModifySetting, CreateAssembly, AddPackage |
| `Risk` | High, Medium, Low, Ignored |
| `SettingsScope` | Project, User, Session |

## 5. Formátumok és mértékegységek
- **Idő:** UTC, ISO-8601 (`2026-11-28T12:00:00.000Z`). Időtartam: ezredmásodperc.
- **Útvonal:** projekt-relatív, `/` elválasztóval, kis- és nagybetű megőrzésével. Abszolút útvonal adatban nem tárolható.
- **Szöveg:** UTF-8 BOM nélkül, LF sorvég (a generált fájlokban is).
- **Unity-verzió:** `6000.3.<patch>f<n>` formátum; csomagban `unity` = `6000.3`, a `unityRelease` külön mező.
- **Csomagverzió:** SemVer 2.0 (`0.1.0`, `0.2.0-preview.1`).
- **Hash:** 64 bites, hexadecimális kisbetűs string a perzisztált formában.
