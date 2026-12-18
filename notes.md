## Wyszukiwanie

```cs
// domyslnie tylko publiczne i statyczne zwroci
t.GetMethods(BindingFlags.Instance | BindingFlags.Static ...)
t.GetMembers(BindingFlags.Instance | BindingFlags.Static ...)
```

## Generyki i interfejsy

```cs
Type.IsGenericType
// rzuca blad gdy Type nie jest generic
Type.GetGenericTypeDefinition() == typeof(List<>)

```

```cs

// Czy implementuje generyczny interfejs
bool Implements(Type t, Type openInterface) =>
    t.GetInterfaces().Any(i => i.IsGenericType &&
                               i.GetGenericTypeDefinition() == openInterface);
// tworzenie generyków
var closed = typeof(List<>).MakeGenericType(typeof(string)); // List<string>

// wykluczanie wszystkich delegatów
if (typeof(Delegate).IsAssignableFrom(type))
```

## Sprawdzanie modyfikatorów dostępu

`MethodBase` i `FieldInfo` mają takie flagi

```cs
.IsPublic
.IsPrivate
.IsFamily // protected
.IsAssembly // internal
.IsFamilyOrAssembly // protected internal
.IfFamilyAndAssembly // private protected
```

> [!WARNING]
>
> ```cs
> f.IsInitOnly   // readonly (ustawiane tylko w konstruktorze/inicjalizatorze)
> f.IsLiteral    // const (wartość znana w czasie kompilacji)
> ```

`PropertyInfo` nie mają takich flag. getter i setter ma.

```cs

var getter = p.GetMethod; // może nie być getter = null
var setter = p.SetMethod;
getter?.IsPublic
```

## Zbieranie członków (pola + właściwości, także prywatne i dziedziczone)

```cs
const BindingFlags Flags =
    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

// GetFields/GetProperties NIE zwracają prywatnych członków klas bazowych,
// trzeba iść po BaseType z DeclaredOnly
for (var t = type; t != null && t != typeof(object); t = t.BaseType)
    foreach (var m in t.GetMembers(Flags))
        if (m.GetCustomAttribute<FieldAttribute>() is { } attr) { /* m is FieldInfo / PropertyInfo */ }
```

- `[property: Field]` na parametrze rekordu ustawia atrybut na właściwości
- `attr.Name ?? member.Name` – nazwa w tekście
- sortowanie: `OrderBy(a => a.Order).ThenBy(a => a.Name, StringComparer.Ordinal)`

## Get / Set niezależnie od rodzaju członka

```cs
object? Get(MemberInfo m, object o) => m switch
{
    FieldInfo f => f.GetValue(o),
    PropertyInfo p => p.GetValue(o),   // działa też dla private getter
    _ => throw new InvalidOperationException()
};

void Set(MemberInfo m, object o, object? v)
{
    if (m is FieldInfo f) f.SetValue(o, v);
    else ((PropertyInfo)m).SetValue(o, v);  // private setter OK, brak settera => wyjątek
}
```

- read-only: `FieldInfo.IsInitOnly`, `PropertyInfo.SetMethod is null`
- `init` ma setter, więc `SetValue` działa

## Tworzenie instancji

```cs
Activator.CreateInstance(type, nonPublic: true);   // także private bezparametrowy ctor
ctor.Invoke(new object?[] { a, b });               // ctor z parametrami

// dobór argumentów po nazwie parametru (record Point(int X, int Y))
p.Name.Equals(member.Name, StringComparison.OrdinalIgnoreCase) && p.ParameterType == memberType

type.GetConstructors()                              // tylko public
type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
```

- brak ctora => pola zostają z inicjalizatorów (`Missing_members_keep_the_value...`)
- `RuntimeHelpers.GetUninitializedObject(type)` omija ctor (tu raczej nie używać)
- niejednoznaczny ctor => rzucić w `Register`

## Typy: nullable, enum, delegaty

```cs
Nullable.GetUnderlyingType(t)        // int? -> int, dla nie-nullable zwraca null
t.IsEnum; Enum.Parse(t, text); Enum.ToObject(t, 3)
typeof(Delegate).IsAssignableFrom(t) // wszystkie delegaty (Action, Func, ...)
t.IsAssignableFrom(derived)          // sprawdzenie polimorfizmu przy odczycie
t.IsAbstract || t.IsInterface        // nie da się zrobić new
```

## Kolekcje

```cs
// element kolekcji po interfejsie, string pominąć (jest IEnumerable<char>)
bool TryElem(Type t, out Type elem)
{
    elem = null!;
    if (t == typeof(string)) return false;
    if (t.IsArray) { elem = t.GetElementType()!; return true; }
    var i = (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>) ? t : null)
         ?? t.GetInterfaces().FirstOrDefault(x => x.IsGenericType
                && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));
    if (i == null) return false;
    elem = i.GetGenericArguments()[0];
    return true;
}
```

- słownik: sprawdzać przed kolekcją (`IDictionary<,>` / `Dictionary<,>` też jest `IEnumerable<KVP>`)
- budowanie:

```cs
var arr = Array.CreateInstance(elem, items.Count); arr.SetValue(item, i);
var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(elem))!; list.Add(x);
var set = Activator.CreateInstance(typeof(HashSet<>).MakeGenericType(elem));
set.GetType().GetMethod("Add")!.Invoke(set, new[] { x });
var dict = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(k, v))!;
```

- interfejs (`IEnumerable<T>`, `IReadOnlyList<T>`, `IList<T>`) => zbuduj `List<T>`
- `IDictionary<,>` => `Dictionary<,>`
- `ISet<T>` => `HashSet<T>`
- serializacja: iterować przez nieogólny `IEnumerable`, nie po konkretnej klasie

## Serializacja tekstu

```cs
using System.Globalization;
d.ToString(CultureInfo.InvariantCulture);          // zawsze invariant
dt.ToString("O", CultureInfo.InvariantCulture);    // round-trip DateTime
double.Parse(s, CultureInfo.InvariantCulture);
Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
```

- escapowanie stringów: `\"`, `\\`, `\n`
- używać `StringBuilder`
- parser: `Peek/Next/SkipWs/Expect(char)`, śledzić `line`/`col` żeby raportować błędy
- wszystkie błędy parsera => `SerializationException` (nie `IndexOutOfRange`/`FormatException`)

## Cykle i referencje

```cs
// cykl: stos bieżącej ścieżki, porównanie po referencji, nie po Equals (record!)
var path = new HashSet<object>(ReferenceEqualityComparer.Instance);
if (!path.Add(obj)) throw new SerializationException("cycle at " + pathString);
try { /* zapis pól */ } finally { path.Remove(obj); }  // ten sam obiekt 2x bez cyklu jest OK

// PreserveReferences: id dla każdego obiektu (nie string/value type)
var ids = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
// odczyt: zarejestruj obiekt PRZED wczytaniem pól, inaczej nie odtworzysz cyklu
var byId = new Dictionary<int, object>();
```

- cykl przez parametr konstruktora nie do odtworzenia (obiekt jeszcze nie istnieje) => czytelny błąd
- ścieżka w błędach: `$.Animals[2].Name`

## Konwertery (etap 4)

```cs
var iface = typeof(IValueConverter<>).MakeGenericType(valueType);
iface.IsAssignableFrom(converterType);                    // walidacja w Register
var conv = Activator.CreateInstance(converterType);       // raz, cache: Dictionary<Type, object>
iface.GetMethod("ToText")!.Invoke(conv, new[] { value });
```

- `Invoke` opakowuje wyjątek w `TargetInvocationException` => rozpakuj `.InnerException`
  i przepakuj w `SerializationException` z pozycją
- priorytet: `[Converter]` na członku > `[Converter]` na typie > `[Default]`
- znajdowanie interfejsu ogólnego: `t.GetInterfaces().First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValueConverter<>))`

## Pluginy / AssemblyLoadContext (etap 4)

```cs
class PluginContext(string path) : AssemblyLoadContext(isCollectible: true)
{
    protected override Assembly? Load(AssemblyName name) =>
        name.Name == "MiniSerial" ? null : /* lub rozwiąż z katalogu pluginu */ null;
}

var ctx = new PluginContext(path);
var asm = ctx.LoadFromAssemblyPath(path);
scanner.ScanAssembly(asm);
ctx.Unload();   // Dispose: wyrejestruj typy i wyzeruj wszystkie referencje (cache!), inaczej GC nie zwolni
```

- `Load` zwracające `null` => assembly rozwiązane w domyślnym kontekście, więc `MiniSerial` jest współdzielone z hostem (te same `Type`, działa `is`/cast)
- po `Unload` sprawdzenie GC: `WeakReference` + `GC.Collect(); GC.WaitForPendingFinalizers();` w pętli, a tworzenie kontekstu w osobnej metodzie `[MethodImpl(NoInlining)]`
- `ScanAssembly`: `assembly.GetTypes()` może rzucić `ReflectionTypeLoadException`

## Wzorzec na cały etap

1. `Register` waliduje wszystko z góry (atrybut, nazwy, typy, ctor, alias) i nic nie dodaje przy błędzie
2. Jedna rekurencyjna funkcja `Write(object?, Type declared, string path)` i `Read(Type declared, string path)`
3. Typ runtime: alias z `AliasOf(value.GetType())`; przy odczycie `Resolve(alias)` + `declared.IsAssignableFrom`
4. Każdy błąd = `SerializationException` z `path` w wiadomości

## Assembly: podstawy

- **Assembly** = `.dll`/`.exe` (kod + metadane typów). Tożsamość: `AssemblyName` (nazwa, wersja, kultura, klucz)
- **Typ jest tożsamy tylko w obrębie kontekstu**: ta sama `MiniSerial.dll` załadowana dwa razy
  do dwóch kontekstów daje **dwa różne** `typeof(SerializableTypeAttribute)`.
  Skutki: `GetCustomAttribute<SerializableTypeAttribute>()` zwraca `null`, `is`/cast rzuca `InvalidCastException`
- **AssemblyLoadContext (ALC)** = "przestrzeń nazw" dla załadowanych assembly
  - `AssemblyLoadContext.Default` – tu żyje host i jego zależności
  - własny ALC = osobna kopia assembly, które do niego załadujesz
  - `isCollectible: true` => da się zrobić `Unload()` i GC zwolni assembly

```cs
using System.Reflection;
using System.Runtime.Loader;

typeof(Person).Assembly                      // assembly typu (host)
Assembly.GetExecutingAssembly()              // assembly aktualnie wykonywanego kodu
Assembly.GetEntryAssembly()                  // exe
AppDomain.CurrentDomain.GetAssemblies()      // wszystkie załadowane (patrz też ALC.All)
AssemblyLoadContext.GetLoadContext(asm)      // w którym kontekście żyje asm
AssemblyLoadContext.All                      // wszystkie konteksty
asm.GetName().Name                           // "MiniSerial"
asm.Location                                 // ścieżka pliku
asm.GetTypes()                               // wszystkie typy (też internal, zagnieżdżone, abstract)
asm.GetExportedTypes()                       // tylko public
```

## Ładowanie assembly - sposoby

| sposób                                                   | kontekst                          | uwagi                                                  |
| -------------------------------------------------------- | --------------------------------- | ------------------------------------------------------ |
| `Assembly.Load(AssemblyName)`                            | Default (lub kontekst wołającego) | po nazwie, szuka w katalogu aplikacji / deps.json      |
| `Assembly.LoadFrom(path)`                                | Default                           | **nie** da się wyładować, tego NIE używamy do pluginów |
| `Assembly.LoadFile(path)`                                | osobny, anonimowy                 | zależności się nie rozwiążą same                       |
| `AssemblyLoadContext.Default.LoadFromAssemblyPath(path)` | Default                           | nie do wyładowania                                     |
| `new MyAlc(...).LoadFromAssemblyPath(path)`              | własny ALC                        | **to jest to do etapu 4**                              |
| `ctx.LoadFromStream(stream)`                             | własny ALC                        | nie blokuje pliku na dysku (przydatne do podmiany dll) |

- `LoadFromAssemblyPath` wymaga **pełnej, absolutnej ścieżki** => `Path.GetFullPath(path)`
- załadowanie tego samego pliku drugi raz do tego samego ALC zwraca tę samą instancję assembly
- ładowanie assembly nie uruchamia kodu; kod typów rusza dopiero przy użyciu (static ctor)

## Jak ALC rozwiązuje zależności (kolejność)

Plugin odwołuje się do `MiniSerial` (np. atrybut `[SerializableType]`). Runtime pyta kontekst pluginu:

1. **`Load(AssemblyName)`** w twoim ALC (override). Zwrócisz `Assembly` => użyje jej.
   Zwrócisz **`null`** => idzie dalej
2. Fallback do **Default ALC**. Tam `MiniSerial` już jest (host), więc plugin dostaje **tego samego**
   `MiniSerial` co host. Dokładnie tego chcą testy (`Plugin_shares_the_library_with_the_host`)
3. Gdyby w Default nie było => `Resolving` event

```cs
sealed class PluginLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;

    public PluginLoadContext(string pluginPath) : base(isCollectible: true)
        => _resolver = new AssemblyDependencyResolver(pluginPath); // czyta <plugin>.deps.json

    protected override Assembly? Load(AssemblyName name)
    {
        // biblioteki współdzielone z hostem MUSZĄ pójść do Default (null), inaczej druga kopia
        if (name.Name == "MiniSerial")
            return null;

        // własne zależności pluginu z jego katalogu
        var path = _resolver.ResolveAssemblyToPath(name);
        return path is null ? null : LoadFromAssemblyPath(path);
    }
}
```

- bez tego `if` i gdy `MiniSerial.dll` leży obok pluginu, resolver załaduje **drugą kopię**
  => atrybuty z pluginu to inny typ niż u hosta => `GetCustomAttribute` zwraca `null`
- w tym projekcie `<Private>false</Private>` + `ExcludeAssets=runtime` w csproj pluginu
  sprawia, że `MiniSerial.dll` nie jest kopiowany do katalogu pluginu - ale i tak zabezpiecz się w `Load`
- `EnableDynamicLoading=true` w csproj pluginu => generuje `.deps.json` / `runtimeconfig` potrzebne resolverowi

## LoadPlugin - szkielet

```cs
public IDisposable LoadPlugin(string path)
{
    var ctx = new PluginLoadContext(Path.GetFullPath(path));
    var asm = ctx.LoadFromAssemblyPath(Path.GetFullPath(path));

    var added = new List<Type>();
    try
    {
        foreach (var t in asm.GetTypes().Where(t => t.GetCustomAttribute<SerializableTypeAttribute>() != null))
        {
            Register(t);
            added.Add(t);
        }
    }
    catch
    {
        Unregister(added); ctx.Unload(); throw;   // nie zostawiaj pół-zarejestrowanego pluginu
    }

    return new PluginHandle(() => { Unregister(added); ctx.Unload(); });
}
```

- `IDisposable`: `Dispose` ma być **idempotentne** (test woła 2x) => flaga `_disposed`
- Dispose = wyrejestruj typy z `_byAlias` + wyczyść cache związany z typami pluginu + `ctx.Unload()`
- po `Dispose` ten sam plik da się załadować ponownie (nowy ALC)

## Dlaczego `Unload` nie zwalnia (test GC)

`Unload()` tylko **zaczyna** wyładowanie; assembly znika dopiero, gdy GC uzna, że nic na nie nie wskazuje.
Trzymają je:

- `Type`, `MethodInfo`, `FieldInfo`, `Assembly` z pluginu w jakimkolwiek polu/cache hosta
  (słowniki typu `Dictionary<Type, ...>`, listy pól per typ, skompilowane delegaty)
- instancja klasy z pluginu zwrócona do hosta (odpowiada za nią wołający)
- instancje konwerterów z pluginu w cache
- statyczne pola i wątki z kodu pluginu

Czyli: przy `Dispose` usuń z **każdego** cache w rejestrze/serializerze wpisy, których `Type.Assembly` należy do tego ALC.
Prosty sposób: `AssemblyLoadContext.GetLoadContext(type.Assembly) == ctx`.

Wzorzec testu GC (z `Stage4Tests`):

```cs
[MethodImpl(MethodImplOptions.NoInlining)]   // żeby JIT nie trzymał lokalnych referencji na stosie
static WeakReference LoadAndDispose() { ...; return new WeakReference(ctx); }

var weak = LoadAndDispose();
for (var i = 0; i < 20 && weak.IsAlive; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
weak.IsAlive // musi być false
```

- `WeakReference` nie trzyma obiektu przy życiu, więc po GC `IsAlive == false` znaczy, że kontekst zniknął
- debug: wyniki z `ctx.Assemblies` / `GC` nie pokażą kto trzyma; szukaj ręcznie cache'ów w swoim kodzie

## Skanowanie assembly - pułapki

```cs
try { types = asm.GetTypes(); }
catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null)!; } // część typów się nie załadowała
```

- `GetTypes()` zwraca też typy zagnieżdżone, generyczne definicje i abstrakcyjne - filtruj atrybutem
- typ z innego assembly (np. konwerter `[Default]` z hosta dla typu z pluginu): sprawdzaj
  `typeof(IValueConverter<>)` przez `GetGenericTypeDefinition()`, nie przez nazwę
- sprawdzenie "czy to ten sam typ" po nazwie jest błędne między kontekstami; porównuj `Type` (==) albo `AssemblyQualifiedName`
- nie twórz typów spoza rejestru: `Type.GetType(string)` / `Activator.CreateInstance(string, string)` zakazane
  (`Never_creates_types_outside_the_registry`) - zawsze `registry.Resolve(alias)`

## Szybkie ćwiczenia (5 min każde, w scratchowej konsoli)

1. Wypisz `AssemblyLoadContext.All` i dla każdego jego `Assemblies` (nazwy)
2. Załaduj `MiniSerial.TestPlugin.dll` do `new PluginLoadContext(...)`, wypisz jego typy i `GetLoadContext(type.Assembly)`
3. Usuń `if (name.Name == "MiniSerial") return null;` i sprawdź, czy `GetCustomAttribute<SerializableTypeAttribute>()` na typie z pluginu zwraca `null` (kopiując `MiniSerial.dll` obok pluginu)
4. `Unload()` + `WeakReference` + pętla GC => `IsAlive` false; potem dodaj trzymanie `Type` w statycznej liście i zobacz, że `IsAlive` zostaje true
