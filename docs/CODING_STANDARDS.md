# Nexyl – Kódolási szabványok

Állapot: P06, 2026-11-29. Kötelező minden Nexyl-kódra (`Packages/`, `src/`, `tools/`), emberre és AI-ügynökre egyaránt. Ellentmondás esetén a `DECISIONS.md` és az `ARCHITECTURE.md` az irányadó; ilyenkor ezt a fájlt javítani kell.
A szabályok mellett zárójelben a forrásuk áll. A ✅ a helyes, a ❌ a tiltott mintát jelöli.

---

## 1. Nyelvi szint és platform (`D-006`, `ARCHITECTURE.md` 3.)

- **C# 9** (`LangVersion 9`) és csak **.NET Standard 2.1** API.
- **A Unity 6.x-ben nem támogatott C# 9 elemek tilosak** (a minimum 6000.6, `D-045`). Ezeket a dotnet-fordító nem fogja meg, ezért a `ForbiddenApiScanTests` keresi őket:
  - init-only setter (`init;`)
  - module initializer (`[ModuleInitializer]`)
  - kovariáns visszatérési típus felülírásban
  - `[SkipLocalsInit]`
  - függvénymutató-hívási konvenciók (`delegate* unmanaged[...]`)
- **Record nem lehet Unity-szerializált típus.** A recordot magát is kerüljük a csomagokban, mert a tiltólista-teszt egyszerűsége miatt a `record` kulcsszó tiltott.

```csharp
// ❌
public sealed class Options { public int Size { get; init; } }
// ✅
public sealed class Options
{
    public Options(int size) { Size = size; }
    public int Size { get; }
}
```

- **A Unity 6.6 BCL-je nem nullable-annotált** (K-16): a `string.IsNullOrEmpty` után a Unity-fordító nem tudja, hogy a változó nem null. Ha az érték saját, annotált paraméterbe kerül, explicit `x == null || x.Length == 0` ellenőrzés kell. A dotnet-build ezt nem fogja meg.
- **A Unity 7 (CoreCLR) BCL-je viszont annotált** (K-24): a reflection-hívások `object?`-t, illetve `MethodInfo?`-t adnak. A `(bool)f.GetValue(x)` vagy a `p.GetMethod.IsStatic` a 7-en hiba. Null-biztos minta kell (`is bool b && b`, explicit null-ellenőrzés), és minden változás után a 7-es Sandbox tesztje.
- **Nullable** minden Nexyl-assemblyben be van kapcsolva (dotnet: `<Nullable>enable</Nullable>`; Unity: `-nullable:enable` a `csc.rsp`-ben). A `!` (null-forgiving) csak indoklással, egy sorban kommentelve használható.
- **Kódolás:** UTF-8 BOM nélkül, LF sorvég (`.editorconfig`, `.gitattributes`).

## 2. Elnevezés (`DATA_DICTIONARY.md` 2.)

| Elem | Szabály | Példa |
|---|---|---|
| Assembly és namespace | `Nexyl.<Csomag>[.Editor][.<Integráció>][.Tests]`; a namespace az assemblyvel egyezik, alatta mappa szerinti alnévterek | `Nexyl.Core.Editor`, `Nexyl.Core.Logging` |
| Típus, metódus, property, esemény, konstans | PascalCase | `StableHash.Fnv1a64` |
| Interfész | `I` előtag | `ILogSink` |
| Privát mező | `_camelCase` | `_entries` |
| `static readonly` mező | PascalCase | `EmptyLocation` |
| Paraméter, lokális változó | camelCase | `category` |
| Scripting define | `NEXYL_<NÉV>`, csomagjelenlét: `NEXYL_HAS_<X>` | `NEXYL_LOG_VERBOSE` |
| Naplókategória | `Nexyl.<Csomag>[.<Alrendszer>]` | `Nexyl.Core.Lifecycle` |
| Diagnosztikai kód | `NXL` + 4 számjegy, csomagonkénti tartomány | `NXL0001` (core: 0001–0999) |
| Menü | `Tools/Nexyl/…` vagy `Window/Nexyl/…` (`D-022`) | `Window/Nexyl/Diagnostics` |
| Profiler-marker | `Nexyl.<Csomag>.<Művelet>` | `Nexyl.Core.Lifecycle.Reset` |

Egy fájl egy elsődleges típust tartalmaz, és a fájlnév egyezik a típus nevével.

## 3. Láthatóság és publikus API (`ARCHITECTURE.md` 8.10)

- **Alapból minden `internal`.** Csak az legyen `public`, amit egy másik Nexyl-csomag vagy a felhasználó ténylegesen használ.
- A publikus API-hoz kötelező:
  - XML-dokumentáció (`<summary>`; paraméterek és kivételek, ha nem triviálisak)
  - teszt
  - CHANGELOG-bejegyzés
- Az `InternalsVisibleTo` csak tesztassemblyknek adható, az assembly `AssemblyInfo.cs` fájljában.
- A hozzáférés-módosító mindig ki van írva (`dotnet_style_require_accessibility_modifiers`).
- A nem öröklésre tervezett osztály `sealed`; a csak statikus tagokat tartalmazó osztály `static`.

```csharp
// ✅
/// <summary>Computes stable 64-bit FNV-1a hashes that do not change between processes.</summary>
public static class StableHash { … }

internal sealed class LogLineFormatter { … }   // implementation detail
```

## 4. Függőségek és rétegek (`D-002`, `D-010`, `ARCHITECTURE.md` 5.3)

1. A szállított csomagokban nincs harmadik féltől származó függőség. A `package.json` csak Unity Registry-csomagra vagy Nexyl-csomagra hivatkozhat.
2. Csak publikus Unity API használható. **Belső editor API-t reflectionnel elérni tilos.**
3. Runtime assembly soha nem hivatkozik Editor assemblyre. A modulok csak a core-ra épülnek, egymásra nem.
4. Opcionális integráció csak levél-assemblyben lehet, Version Defines és Define Constraints segítségével (`NEXYL_HAS_<X>`).
5. A verziófüggő kód a `Compat/` mappában vagy külön assemblyben van, nem szétszórt `#if` blokkokban (`ARCHITECTURE.md` 8.8).

## 5. `Pure/` mappák (`D-014`)

- A Unity-független logika a `Runtime/Pure/` és az `Editor/Pure/` mappába kerül. Ezeket a `src/Nexyl.Pure` linkeli, és dotnet alatt fordítja.
- A `Pure/` fájl **nem hivatkozhat** `UnityEngine`-re, `UnityEditor`-ra vagy `Unity.*` névtérre. Ha mégis, a `dotnet build` elbukik (`tools/verify-pure-isolation.ps1`).
- A `Pure/` kód a környezetet absztrakción kapja meg (pl. `ILogSink`, időforrás-delegált), nem statikus Unity-hívással.

```csharp
// ❌ Runtime/Pure/Logging/NexylLog.cs
UnityEngine.Debug.Log(message);
// ✅ Runtime/Logging/UnityConsoleLogSink.cs (nem Pure) implementálja az ILogSink-et
```

## 6. Tiltott API-k (`D-012`, `ARCHITECTURE.md` 6.)

| ❌ Tilos | ✅ Helyette |
|---|---|
| `AppDomain.CurrentDomain.GetAssemblies()` | Editor: `TypeCache`, `CompilationPipeline`; runtime: generált regiszter |
| `Assembly.Location` | `PackageInfo`, `AssetDatabase`, GUID (`NexylPackagePaths`) |
| `AppDomain.DomainUnload` | `AssemblyReloadEvents`, illetve 6.5+ lifecycle-hookok |
| `BinaryFormatter` | Saját szöveges formátum vagy `JsonUtility` |
| `string.GetHashCode()` perzisztált adatban vagy cache-kulcsban | `StableHash` |
| Mellékhatásos statikus konstruktor | Explicit inicializálás életciklus-hookból |
| `Type.GetType()` adatból kapott stringgel | Generált allowlist (`[NexylTypeId]`) |
| Előre fordított DLL a csomagban | Forráskód (kivétel: generátor- és analyzer-DLL) |
| Szűkítő `IntPtr`-konverzió | 64 bites változat |
| Hálózati API (`HttpClient`, `UnityWebRequest`, `Socket`) | Nincs: offline működés (`D-018`) |

## 7. Statikus állapot és életciklus (`D-011`, `ARCHITECTURE.md` 8.7)

- **Módosítható statikus állapot csak regisztrált resettel létezhet.** A regisztráció a `NexylLifecycle` szolgáltatáson át történik.
- A statikus konstruktornak nem lehet mellékhatása. Konstans és `static readonly` érték megengedett, ha immutábilis.
- A `Type`-, `MemberInfo`- és `UnityEngine.Object`-hivatkozást tartó cache-t kódkiürítés előtt üríteni kell.
- **Kötelező tesztminta:** két egymást követő play mode-belépés után nincs maradék állapot.
- **UAL-megfelelés (`D-052`, K-09):** minden típus, amelynek statikus mezője (a `const` kivételével), statikus auto-property-je vagy statikus eseménye van, **típusszinten** `[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]` jelölést kap. A resetet a `NexylLifecycle` végzi, nem a Unity. A `Pure/` fájlokban az attribútum `#if UNITY_6000_5_OR_NEWER` mögött áll, mert a dotnet ezt a szimbólumot nem definiálja. Az `[AutoStaticsCleanup]` csak `partial` típuson megengedett (K-01), és a Nexyl-kód nem használja. A UAL-t `-nowarn`-nal elnémítani tilos. Ellenőrzi: `StaticsCleanupAttributeScanTests` (dotnet).
- A Unity 6.5+ Lifecycle Management attribútumait (`[OnCodeUnloading]` stb.) csak `partial` típusban szabad használni (UAC0031, `KNOWN_ISSUES.md` K-06). Ezek a `Compat/` mappába kerülnek.

```csharp
// ✅
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
internal static class RecentItems
{
    private static readonly List<string> Items = new List<string>();

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Register() => NexylLifecycle.RegisterReset("Nexyl.Workflow.RecentItems", Items.Clear);
}
// ❌ private static int _counter; // reset nélkül: domain reload nélkül megmarad
```

## 8. Allokáció és teljesítmény (`ARCHITECTURE.md` 8.9)

- **Forró út** (frame-enként vagy elemenként futó kód):
  - nincs LINQ, nincs lambda-elkapás, nincs boxing
  - nincs `string.Format` vagy interpoláció, ha az eredményt nem használjuk
  - `foreach` csak struct enumerátorral (`List<T>`, tömb) lehet
- **Naplózás:** letiltott szinten nincs formázás és nincs allokáció. A formázandó paraméteres hívásra a generikus túlterhelés való, vagy előtte `IsEnabled` ellenőrzés:

```csharp
// ✅ nem allokál, ha az Info le van tiltva
NexylLog.Info(Category, "Loaded {0} items", count);
// ❌ mindig allokál
NexylLog.Info(Category, $"Loaded {count} items");
```

- Minden fő művelet `ProfilerMarker`-t kap `Nexyl.` előtaggal. A marker `static readonly` mező (ez megengedett statikus állapot, mert immutábilis).
- A forró úton lévő gyűjtemények előre foglaltak és újrahasznosítottak. `IReadOnlyList<T>`-n `foreach` helyett index-ciklus kell (az interfész-enumerátor allokál).
- **Reflection a forró úton tilos** (K-25): a CoreCLR minden `GetValue`/`Invoke` hívásnál boxol. Editorban egyszer lefordított, típusos delegált kell (`System.Linq.Expressions`), vagy generált kód (`D-032`).

## 9. Naplózás és diagnosztika (`D-015`, `ARCHITECTURE.md` 8.1–8.2)

- **Szintek:** Trace, Debug, Info, Warning, Error. A Trace és a Debug hívás runtime buildben kiesik (`[Conditional]`).
- **Console** (tiszta konzol, NFR-03): Warning és Error szint csak a felhasználó által javítható problémára mehet. Belső állapotot Info vagy alacsonyabb szinten naplózunk.
- **A várható hiba `Diagnostic`, nem kivétel.** Kivétel csak programozási hibánál keletkezik.
- **Kivételt csendben elnyelni tilos.** A határokon (callback, parancsvégrehajtó) elkapjuk, és Error-naplót és diagnosztikát készítünk belőle.
- **Diagnosztikai üzenet:** angol, egymondatos, és megnevezi a javítást. A kód a csomag tartományából való, és van dokumentációs horgonya:

```csharp
// ✅
new Diagnostic("NXL0101", Severity.Warning,
    "Reset callback 'Game.Cache' threw an exception. Fix the callback so that it does not throw.",
    helpAnchor: "lifecycle#nxl0101");
```

- A naplóban nincs személyes adat és nincs abszolút útvonal (csak projekt-relatív).

## 10. Unity-specifikus szabályok

- Unity-szerializált adatot csak `SerializedProperty`-n át írunk. Gomb- és metódushívás előtt `Undo.RecordObjects` fut minden kijelölt objektumra.
- **Editor UI:** UI Toolkit; IMGUI csak ott, ahol a Unity API kényszeríti (`D-022`).
- **Fájlírás:**
  - atomikus: ideiglenes fájl, majd csere
  - csak a projektgyökéren belül, validált útvonallal
  - a destruktív parancs alapból dry-run (`D-019`)
- **Útvonal:** beégetett csomagútvonal nincs; a feloldás a `NexylPackagePaths`-szal történik (`D-028`).
- A szerializációs callbackekben nincs Unity API-hívás (`ARCHITECTURE.md` 7.2).

## 11. Tesztelés (`ARCHITECTURE.md` 9.)

| Szint | Hol | Assembly / projekt |
|---|---|---|
| L1 | `src/tests/Nexyl.Pure.Tests` | dotnet, NUnit |
| L2 | `src/tests/Nexyl.Generator.Tests` | dotnet, NUnit, Roslyn |
| L3 | `Packages/<csomag>/Tests/Editor` | `Nexyl.<Csomag>.Editor.Tests` (UTF) |
| L4 | `Packages/<csomag>/Tests/Runtime` | `Nexyl.<Csomag>.Tests` (UTF) |

- **Tesztosztály:** `<Tesztelt típus>Tests`. **Tesztmetódus:** `Metódus_Állapot_ElvártEredmény`, angolul.

```csharp
[Test]
public void Fnv1a64_EmptyString_ReturnsOffsetBasis() { … }
```

- Arrange, Act, Assert szerkezet; tesztenként egy viselkedés. A teszt nem függ a futási sorrendtől, és nem hagy maga után fájlt.
- **Hibajavításnál** előbb egy bukó teszt készül, utána a javítás.
- A lassú tesztek `[Category("Performance")]` jelölést kapnak, és alapból kimaradnak. Ha panelt (`EditorWindow`) igényelnek, `-Graphics`-szel futnak, és grafikus eszköz nélkül `Assert.Ignore`-ral jeleznek (K-22).
- A teszt adatforrása (`TestCaseSource`) statikus metódus legyen, ne statikus mező: a statikus mező a `D-052` szerint statikus állapot.
- **Unity-tesztcsapdák:** jelenetbe tett tesztkomponens a runtime tesztassemblyben legyen, publikus típusként, saját fájlban (K-18). `EditorWindow` UI-ját egy `Build()` metódusban kell felépíteni, és a teszt `CreateInstance` és `Build()` hívással, megjelenítés nélkül fut (batchmode, K-17). A teszt csak a `Temp/` alá vagy egy saját, a `TearDown`-ban törölt `Assets/` almappába írhat.
- **Parancsok** (`INexylCommand`): azonosító `<namespace>.<csoport>.<ige>`; minden projektmódosító parancs `Destructive`, és `context.IsDryRun` esetén nem ír; a várható hiba diagnosztika (`context.Report`), nem kivétel; a terv adatai `IPlanSummary`-t valósítanak meg, ha embernek is szólnak.

## 12. Git és commitok (`CLAUDE.md` 10.)

- **Conventional Commits angolul:** `<típus>(<hatókör>): <felszólító mód, kisbetű>`. Típusok: `feat`, `fix`, `docs`, `test`, `refactor`, `perf`, `build`, `ci`, `chore`. Hatókör: a csomag rövid neve (`core`, `serialization`), illetve `sandbox`, `tools`, `dotnet`.

```text
feat(core): add stable 64-bit hash
fix(core): reset ring buffer when entering play mode
```

- A törő változás `!` jelet kap (`feat(core)!: …`) és `BREAKING CHANGE:` lábjegyzetet.
- Tilos commitolni: licencfájlt, tokent, gépspecifikus útvonalat, `Library/`, `Temp/`, `Logs/`, `UserSettings/` és `artifacts/` tartalmat.

## 13. PowerShell-szkriptek (`D-037`)

- A Windows PowerShell 5.1 és a PowerShell 7 közös részhalmaza használható:
  - ❌ `??`, `?.`, `a ? b : c`, `&&` és `||` a pipeline-ban, `ConvertFrom-Json -AsHashtable`, `ForEach-Object -Parallel`
  - ✅ `if`/`else`, `$LASTEXITCODE` ellenőrzés, `[IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding $false))`
- A forrásfájl ASCII; a megjegyzések angolok.
- A szkript elején `Set-StrictMode -Version 2.0` és `$ErrorActionPreference = 'Stop'` áll.
- A szkriptek gépileg olvasható kimenetet adnak (JSON az `artifacts/` alatt), és egyértelmű kilépési kódot (0 = siker).
- Gépspecifikus útvonal nincs a szkriptben. A Unity-útvonal paraméterből, a `NEXYL_UNITY_PATH` környezeti változóból vagy a Hub alapértelmezett telepítési mappájából jön.
