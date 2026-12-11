# Snippety C#: refleksja, atrybuty, assembly

Gotowce pod laboratorium [Zestawy, refleksja](https://csharp.mini.pw.edu.pl/pl/labs/07.assembly-reflection/)
i wykłady [08. Refleksja](https://csharp.mini.pw.edu.pl/pl/lectures/08.reflection/reflection/).

Szukanie: `Ctrl+F` po [indeksie](#indeks).

## Instalacja

**Rider:** skopiuj `rider/reflection.sln.DotSettings` obok pliku rozwiązania i nazwij go tak jak rozwiązanie,
np. `Lab.sln` → `Lab.sln.DotSettings` (dla `.slnx`: `Lab.slnx.DotSettings`), po czym otwórz rozwiązanie ponownie.
Jeśli plik o tej nazwie już istnieje, zaimportuj szablony przez *Settings → Editor → Live Templates*.

**VS Code:** skopiuj `vscode/reflection.code-snippets` do katalogu `.vscode/` projektu.

W edytorze wpisz skrót (np. `rfalc`) i naciśnij `Tab`. Brakujące `using` dodasz przez `Alt+Enter` (Rider)
lub `Ctrl+.` (VS Code). Snippety z nagłówkami typów (np. `rfalc`, `mtrunner`) wklejaj do pustego pliku.

## Ściąga csproj

```xml
<ItemGroup>
  <EmbeddedResource Include="lorem.txt" />
  <ProjectReference Include="../MiniTest/MiniTest.csproj" />
</ItemGroup>
```

Plugin, który ma zależności, potrzebuje w swoim csproj `<EnableDynamicLoading>true</EnableDynamicLoading>`.

## Indeks

### Pod konkretne zadania (TypeCrafter, MiniTest, SharpArgs)

| Skrót | Opis | Słowa kluczowe |
|---|---|---|
| [`mtassert`](#mtassert) | MiniTest: AssertionException i klasa Assert | MiniTest Assert AreEqual AreNotEqual ThrowsException IsTrue Fail |
| [`mtattrs`](#mtattrs) | MiniTest: komplet atrybutów testowych | MiniTest TestClass TestMethod BeforeEach AfterEach Priority DataRow Description |
| [`mtmain`](#mtmain) | MiniTest: Main runnera, ładuje DLL z args w osobnych kontekstach | MiniTest main args AssemblyLoadContext unload |
| [`mtrunner`](#mtrunner) | MiniTest: runner (wykrywanie, priorytety, DataRow, Before/After, kolory, podsumowania) | MiniTest runner discovery priority DataRow console color summary passed failed |
| [`saattr`](#saattr) | SharpArgs: atrybuty Flag i Option | SharpArgs Flag Option attribute command line |
| [`saparse`](#saparse) | SharpArgs: parser args -&gt; model (-s / --long, flagi, opcje, Default, Required, błędy) | SharpArgs parse args flags options Unknown option Required Default |
| [`sascan`](#sascan) | Skan assembly: zwaliduj każdy typ pochodny i zbierz błędy w AggregateException | SharpArgs scan assembly AggregateException validator derived |
| [`savalidate`](#savalidate) | SharpArgs: walidacja modelu (typy flag/opcji, duplikaty krótkich form) | SharpArgs validate duplicates bool IParsable GroupBy |
| [`tccraft`](#tccraft) | TypeCrafter: CraftInstance&lt;T&gt;() buduje obiekt z danych z konsoli (rekurencyjnie) | TypeCrafter CraftInstance console recursive MakeGenericMethod ParseException |

### Refleksja

| Skrót | Opis | Słowa kluczowe |
|---|---|---|
| [`rfattrtypes`](#rfattrtypes) | Klasy oznaczone atrybutem + ich metody z atrybutem | attribute types methods GetCustomAttribute IsDefined scan |
| [`rfcreate`](#rfcreate) | Tworzenie obiektu: konstruktor bezparametrowy lub z argumentami | constructor CreateInstance ConstructorInfo new instance |
| [`rfdelegate`](#rfdelegate) | Szybkie wywołania: MethodInfo -&gt; delegat (sprawdza też sygnaturę) | delegate CreateDelegate performance benchmark Stopwatch signature |
| [`rfdump`](#rfdump) | Wypisanie wszystkich składowych typu (także prywatnych i statycznych) | members fields properties methods constructors BindingFlags NonPublic dump |
| [`rfgeneric`](#rfgeneric) | Typy i metody generyczne: MakeGenericType, MakeGenericMethod | generic MakeGenericType MakeGenericMethod GetGenericArguments open type |
| [`rfimpl`](#rfimpl) | Czy typ implementuje interfejs generyczny (np. IParsable&lt;&gt;) | interface generic IParsable GetGenericTypeDefinition check |
| [`rfinvoke`](#rfinvoke) | Invoke z rozpakowaniem TargetInvocationException (i obsługą metod async) | invoke exception TargetInvocationException InnerException Task async |
| [`rfparse`](#rfparse) | Konwersja stringa na dowolny typ przez statyczne TryParse (out + MakeByRefType) | TryParse parse IParsable MakeByRefType out enum nullable convert |
| [`rfprivate`](#rfprivate) | Odczyt i zapis prywatnego pola, wywołanie prywatnej metody | private field method NonPublic GetField SetValue Invoke |
| [`rfprops`](#rfprops) | Właściwości z atrybutem: odczyt atrybutu, typu i wartości | properties attribute PropertyInfo GetValue |
| [`rftypes`](#rftypes) | Wszystkie konkretne typy w assembly dziedziczące po / implementujące bazę | types derived subclass interface IsAssignableFrom scan |
| [`rfunsafe`](#rfunsafe) | UnsafeAccessor: dostęp do prywatnego pola bez refleksji (.NET 8+) | UnsafeAccessor private performance AOT |

### Atrybuty

| Skrót | Opis | Słowa kluczowe |
|---|---|---|
| [`attr`](#attr) | Własny atrybut: AttributeUsage, parametr pozycyjny i nazwany | attribute AttributeUsage AllowMultiple Inherited targets custom |
| [`attrcaller`](#attrcaller) | Caller Info i CallerArgumentExpression: log błędu i Assert z treścią warunku | CallerMemberName CallerLineNumber CallerFilePath CallerArgumentExpression assert log nameof |
| [`attrgeneric`](#attrgeneric) | Generyczny atrybut walidatora (C# 11) i jego użycie przez refleksję | generic attribute validator IValidator C#11 |
| [`attrget`](#attrget) | Odczyt atrybutów (jeden i wiele) z typu, metody, assembly | GetCustomAttribute GetCustomAttributes read assembly |

### Assembly i AssemblyLoadContext

| Skrót | Opis | Słowa kluczowe |
|---|---|---|
| [`rfalc`](#rfalc) | Własny zwalnialny AssemblyLoadContext z resolverem zależności (pluginy, runner testów) | AssemblyLoadContext plugin collectible unload resolver isolation |
| [`rfasm`](#rfasm) | Pobranie assembly: bieżące, startowe, z typu, z pliku | assembly load executing entry path |
| [`rfplugins`](#rfplugins) | Pętla po ścieżkach DLL z args: załaduj, znajdź implementacje interfejsu, wywołaj, Unload | plugin load args interface IsAssignableFrom CreateInstance unload |
| [`rfresource`](#rfresource) | Odczyt zasobu osadzonego (EmbeddedResource) jako tekst | embedded resource GetManifestResourceStream csproj |
| [`rfresx`](#rfresx) | Tłumaczenia z plików .resx przez ResourceManager i CurrentUICulture | resx localization culture ResourceManager satellite |

## Snippety

### mtassert

Asercje do testów. Każda nieudana rzuca `AssertionException`, a runner liczy taki test jako `FAILED`.

```csharp
public class AssertionException(string message) : Exception(message);

public static class Assert
{
    public static void ThrowsException<TException>(Action action, string message = "") where TException : Exception
    {
        try { action(); }
        catch (TException) { return; }
        catch (Exception e)
        {
            Fail($"Oczekiwano wyjątku {typeof(TException).Name}, otrzymano {e.GetType().Name}. {message}");
        }
        Fail($"Oczekiwano wyjątku {typeof(TException).Name}, nie rzucono żadnego. {message}");
    }

    public static void AreEqual<T>(T? expected, T? actual, string message = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            Fail($"Oczekiwano: {expected}. Otrzymano: {actual}. {message}");
    }

    public static void AreNotEqual<T>(T? notExpected, T? actual, string message = "")
    {
        if (EqualityComparer<T>.Default.Equals(notExpected, actual))
            Fail($"Oczekiwano dowolnej wartości poza: {notExpected}. Otrzymano: {actual}. {message}");
    }

    public static void IsTrue(bool condition, string message = "")
    {
        if (!condition) Fail(message);
    }

    public static void IsFalse(bool condition, string message = "") => IsTrue(!condition, message);

    public static void Fail(string message = "") => throw new AssertionException(message);
}
```

[↑ indeks](#indeks)

### mtattrs

Atrybuty, którymi oznacza się klasy i metody testowe. Same nic nie robią, odczytuje je runner (`mtrunner`). `DataRow` można nałożyć wiele razy, a opis podaje się jako `Description = "..."`.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public sealed class TestClassAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method)]
public sealed class TestMethodAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method)]
public sealed class BeforeEachAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method)]
public sealed class AfterEachAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method)]
public sealed class PriorityAttribute(int priority) : Attribute
{
    public int Priority { get; } = priority;
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class DataRowAttribute(params object?[] data) : Attribute
{
    public object?[] Data { get; } = data ?? [null];
    public string? Description { get; set; }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class DescriptionAttribute(string description) : Attribute
{
    public string Description { get; } = description;
}
```

[↑ indeks](#indeks)

### mtmain

Część `Main`: dla każdej ścieżki z `args` ładuje DLL do osobnego kontekstu, uruchamia testy i zwalnia kontekst. Assembly z atrybutami jest współdzielone, inaczej runner nie znalazłby żadnego testu.

Wymaga: [`rfalc`](#rfalc), [`mtrunner`](#mtrunner)

```csharp
foreach (string path in args.Select(a => Path.GetFullPath(a)))
{
    if (!File.Exists(path))
    {
        Console.WriteLine($"Warning: brak pliku {path}");
        continue;
    }

    // biblioteka z atrybutami musi być współdzielona z runnerem
    var context = new PluginLoadContext(path, typeof(TestClassAttribute).Assembly.GetName().Name!);
    try { TestRunner.RunAssembly(context.LoadFromAssemblyPath(path)); }
    finally { context.Unload(); }
}
```

[↑ indeks](#indeks)

### mtrunner

Szuka w assembly klas z `[TestClass]`, sortuje testy po `Priority`, potem po nazwie, i uruchamia każdy z `BeforeEach` i `AfterEach`. Każdy `DataRow` to osobny test. Złe konfiguracje pomija z ostrzeżeniem.

Wymaga: [`mtattrs`](#mtattrs), [`rfalc`](#rfalc)

```csharp

using System.Reflection;

public static class TestRunner
{
    public static (int Passed, int Failed) RunAssembly(Assembly assembly)
    {
        int passed = 0, failed = 0;
        foreach (Type type in assembly.GetTypes().Where(t => t.IsDefined(typeof(TestClassAttribute))))
        {
            var (p, f) = RunClass(type);
            passed += p;
            failed += f;
        }
        Console.WriteLine($"{assembly.GetName().Name}: total {passed + failed}, passed {passed}, failed {failed}");
        return (passed, failed);
    }

    private static (int, int) RunClass(Type type)
    {
        if (type.GetConstructor(Type.EmptyTypes) is null)
        {
            Write(ConsoleColor.Yellow, $"Warning: {type.Name} bez konstruktora bezparametrowego, pomijam.");
            return (0, 0);
        }

        object instance = Activator.CreateInstance(type)!;
        MethodInfo[] methods = type.GetMethods();
        MethodInfo? before = methods.FirstOrDefault(m => m.IsDefined(typeof(BeforeEachAttribute)));
        MethodInfo? after = methods.FirstOrDefault(m => m.IsDefined(typeof(AfterEachAttribute)));
        int passed = 0, failed = 0;

        Console.WriteLine($"== {type.Name} {type.GetCustomAttribute<DescriptionAttribute>()?.Description}");
        var tests = methods.Where(m => m.IsDefined(typeof(TestMethodAttribute)))
            .OrderBy(m => m.GetCustomAttribute<PriorityAttribute>()?.Priority ?? 0)
            .ThenBy(m => m.Name, StringComparer.Ordinal);

        foreach (MethodInfo test in tests)
        {
            var rows = test.GetCustomAttributes<DataRowAttribute>().ToArray();
            var cases = rows.Length > 0
                ? rows.Select(r => (Args: r.Data, Info: r.Description))
                : [(Args: Array.Empty<object?>(), Info: null)];

            foreach (var (args, info) in cases)
            {
                if (!Matches(test.GetParameters(), args))
                {
                    Write(ConsoleColor.Yellow, $"Warning: {test.Name}: złe parametry, pomijam.");
                    continue;
                }

                string name = $"{test.Name} {info ?? test.GetCustomAttribute<DescriptionAttribute>()?.Description}";
                try
                {
                    Call(before, instance);
                    try { Call(test, instance, args); }
                    finally { Call(after, instance); }
                    passed++;
                    Write(ConsoleColor.Green, $"PASSED {name}");
                }
                catch (Exception e)
                {
                    failed++;
                    Write(ConsoleColor.Red, $"FAILED {name}: {e.Message}");
                }
            }
        }

        Console.WriteLine($"total {passed + failed}, passed {passed}, failed {failed}");
        return (passed, failed);
    }

    private static bool Matches(ParameterInfo[] parameters, object?[] args) =>
        parameters.Length == args.Length && parameters.Zip(args).All(x => x.Second is null
            ? !x.First.ParameterType.IsValueType || Nullable.GetUnderlyingType(x.First.ParameterType) is not null
            : x.First.ParameterType.IsInstanceOfType(x.Second));

    private static void Call(MethodInfo? method, object instance, object?[]? args = null)
    {
        object? result = method?.Invoke(instance, BindingFlags.DoNotWrapExceptions, null, args, null);
        if (result is Task task) task.GetAwaiter().GetResult();
    }

    private static void Write(ConsoleColor color, string text)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
```

[↑ indeks](#indeks)

### saattr

Atrybuty opisujące argumenty linii poleceń: `Flag` to przełącznik (`-v`), `Option` to argument z wartością (`-c 3`).

```csharp
[AttributeUsage(AttributeTargets.Property)]
public sealed class FlagAttribute(string id, char @short) : Attribute
{
    public string Id { get; } = id;
    public char Short { get; } = @short;
    public string? Long { get; set; }
    public string? Help { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class OptionAttribute(string id, char @short) : Attribute
{
    public string Id { get; } = id;
    public char Short { get; } = @short;
    public string? Long { get; set; }
    public string? Default { get; set; }
    public bool Required { get; set; } = true;
    public string? Help { get; set; }
}
```

[↑ indeks](#indeks)

### saparse

Zamienia `args` na obiekt modelu. Zwraca model i listę błędów: nieznany argument, zła wartość, brak wymaganej opcji. Używa wartości `Default`.

Wymaga: [`saattr`](#saattr), [`rfparse`](#rfparse)

```csharp

using System.Reflection;

public static class ArgsParser
{
    public static (T Model, List<string> Errors) Parse<T>(string[] args) where T : new()
    {
        T model = new();
        var errors = new List<string>();
        var props = typeof(T).GetProperties();
        var seen = new HashSet<PropertyInfo>();

        bool Is(string arg, char @short, string? @long) =>
            arg == $"-{@short}" || (@long is not null && arg == $"--{@long}");

        void Assign(PropertyInfo prop, string text)
        {
            if (Parsing.TryConvert(prop.PropertyType, text, out var value)) prop.SetValue(model, value);
            else errors.Add($"Invalid value: {text}.");
        }

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            var flag = props.FirstOrDefault(p => p.GetCustomAttribute<FlagAttribute>() is { } f && Is(arg, f.Short, f.Long));
            var option = props.FirstOrDefault(p => p.GetCustomAttribute<OptionAttribute>() is { } o && Is(arg, o.Short, o.Long));

            if (flag is not null) flag.SetValue(model, true);
            else if (option is not null && i + 1 < args.Length)
            {
                seen.Add(option);
                Assign(option, args[++i]);
            }
            else errors.Add($"Unknown option: {arg}.");
        }

        foreach (var prop in props.Where(p => !seen.Contains(p)))
        {
            if (prop.GetCustomAttribute<OptionAttribute>() is not { } o) continue;
            if (o.Default is not null) Assign(prop, o.Default);
            else if (o.Required) errors.Add($"Missing required option: {o.Id}.");
        }

        return (model, errors);
    }
}
```

[↑ indeks](#indeks)

### sascan

Waliduje wszystkie klasy w assembly dziedziczące po `SharpOptions`. Nie przerywa na pierwszym błędzie, tylko zbiera je w `AggregateException`.

Wymaga: [`savalidate`](#savalidate)

Do podmiany: `SharpOptions`

```csharp
using System.Reflection;

public static class AssemblyValidator
{
    public static void Validate(Assembly assembly)
    {
        var errors = new List<Exception>();
        foreach (Type type in assembly.GetTypes()
                     .Where(t => !t.IsAbstract && t.IsSubclassOf(typeof(SharpOptions))))
        {
            try { ModelValidator.Validate(type); }
            catch (SharpArgsException e) { errors.Add(e); }
        }
        if (errors.Count > 0) throw new AggregateException(errors);
    }
}
```

[↑ indeks](#indeks)

### savalidate

Sprawdza model: flagi muszą być `bool`, opcje `string` albo `IParsable<>`, a krótkie formy nie mogą się powtarzać. Rzuca pierwszy znaleziony błąd.

Wymaga: [`saattr`](#saattr)

```csharp

using System.Reflection;

public class SharpArgsException(string message) : Exception(message);

public static class ModelValidator
{
    public static void Validate(Type model)
    {
        var props = model.GetProperties();

        foreach (var prop in props.Where(p => p.IsDefined(typeof(FlagAttribute))))
            if (prop.PropertyType != typeof(bool))
                throw new SharpArgsException($"{model.Name}.{prop.Name}: flaga musi być typu bool.");

        foreach (var prop in props.Where(p => p.IsDefined(typeof(OptionAttribute))))
            if (prop.PropertyType != typeof(string) &&
                !prop.PropertyType.GetInterfaces().Any(i =>
                    i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IParsable<>)))
                throw new SharpArgsException($"{model.Name}.{prop.Name}: typ nie jest IParsable.");

        var duplicates = props
            .Select(p => p.GetCustomAttribute<FlagAttribute>()?.Short ?? p.GetCustomAttribute<OptionAttribute>()?.Short)
            .OfType<char>()
            .GroupBy(c => c)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToArray();
        if (duplicates.Length > 0)
            throw new SharpArgsException($"{model.Name}: powtórzone: {string.Join(", ", duplicates)}.");
    }
}
```

[↑ indeks](#indeks)

### tccraft

Tworzy obiekt `T` i wypełnia jego publiczne właściwości. Stringi i typy z `TryParse` czyta z konsoli, a dla pozostałych wywołuje sam siebie przez `MakeGenericMethod`. Błędne dane kończą się `ParseException`, brak konstruktora bezparametrowego `InvalidOperationException`.

Wymaga: [`rfparse`](#rfparse)

```csharp
using System.Reflection;

public class ParseException(string message) : Exception(message);

public static class TypeCrafter
{
    public static T CraftInstance<T>()
    {
        Type type = typeof(T);
        if (!type.IsValueType && type.GetConstructor(Type.EmptyTypes) is null)
            throw new InvalidOperationException($"{type.Name} nie ma publicznego konstruktora bezparametrowego.");

        object instance = Activator.CreateInstance(type)!;
        foreach (PropertyInfo prop in type.GetProperties().Where(p => p.SetMethod is { IsPublic: true }))
        {
            Type target = prop.PropertyType;
            object? value;
            if (target == typeof(string) || target.GetMethods().Any(m => m is { Name: "TryParse", IsStatic: true }))
            {
                Console.Write($"{type.Name}.{prop.Name} ({target.Name}): ");
                string? input = Console.ReadLine();
                if (!Parsing.TryConvert(target, input, out value))
                    throw new ParseException($"Nie można sparsować '{input}' do {target.Name}.");
            }
            else
            {
                value = typeof(TypeCrafter).GetMethod(nameof(CraftInstance))!
                    .MakeGenericMethod(target)
                    .Invoke(null, BindingFlags.DoNotWrapExceptions, null, null, null);
            }
            prop.SetValue(instance, value);
        }
        return (T)instance;
    }
}
```

[↑ indeks](#indeks)

### rfattrtypes

Znajduje klasy z danym atrybutem, a w nich publiczne metody instancyjne z drugim atrybutem.

Do podmiany: `ClassMarkAttribute`, `MethodMarkAttribute`

```csharp
using System.Reflection;

var classes = assembly.GetTypes().Where(t => t.IsDefined(typeof(ClassMarkAttribute)));
foreach (Type type in classes)
{
    var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
        .Where(m => m.IsDefined(typeof(MethodMarkAttribute)));
    foreach (MethodInfo method in methods)
        Console.WriteLine($"{type.Name}.{method.Name}");
}
```

[↑ indeks](#indeks)

### rfcreate

Dwa sposoby tworzenia obiektu: `Activator.CreateInstance` dla konstruktora bezparametrowego i `ConstructorInfo.Invoke` dla konstruktora z argumentami.

Do podmiany: `MyType`

```csharp
Type type = typeof(MyType);

if (type.GetConstructor(Type.EmptyTypes) is null)
    throw new InvalidOperationException($"{type.Name} nie ma publicznego konstruktora bezparametrowego.");
object first = Activator.CreateInstance(type)!;

var ctor = type.GetConstructor([typeof(int), typeof(string)])!;
object second = ctor.Invoke([1, "name"]);
```

[↑ indeks](#indeks)

### rfdelegate

Zamienia metody statyczne bez parametrów na delegaty `Action` i mierzy ich czas. Metody o innej sygnaturze pomija. Delegat jest dużo szybszy niż `Invoke`.

Do podmiany: `MyHost`

```csharp
using System.Diagnostics;
using System.Reflection;

foreach (MethodInfo method in typeof(MyHost).GetMethods(BindingFlags.Public | BindingFlags.Static))
{
    if (Delegate.CreateDelegate(typeof(Action), method, throwOnBindFailure: false) is not Action action)
        continue;

    var watch = Stopwatch.StartNew();
    for (int i = 0; i < 1000; i++) action();
    Console.WriteLine($"{method.Name}: {watch.Elapsed.TotalMicroseconds / 1000:F3} us");
}
```

[↑ indeks](#indeks)

### rfdump

Wypisuje klasę bazową, interfejsy, pola, właściwości, konstruktory i metody typu, także prywatne i statyczne. Bez składowych dziedziczonych (`DeclaredOnly`).

```csharp
using System.Reflection;

public static void Dump(Type type)
{
    const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic |
                             BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    Console.WriteLine($"{type.FullName} : {type.BaseType?.Name}");
    foreach (Type i in type.GetInterfaces())
        Console.WriteLine($"  interface {i.Name}");
    foreach (FieldInfo f in type.GetFields(all))
        Console.WriteLine($"  field {f.FieldType.Name} {f.Name}");
    foreach (PropertyInfo p in type.GetProperties(all))
        Console.WriteLine($"  property {p.PropertyType.Name} {p.Name} get={p.CanRead} set={p.CanWrite}");
    foreach (ConstructorInfo c in type.GetConstructors(all))
        Console.WriteLine($"  ctor({string.Join(", ", c.GetParameters().Select(x => x.ParameterType.Name))})");
    foreach (MethodInfo m in type.GetMethods(all).Where(m => !m.IsSpecialName))
        Console.WriteLine($"  method {m.ReturnType.Name} {m.Name}({string.Join(", ", m.GetParameters().Select(x => $"{x.ParameterType.Name} {x.Name}"))})");
}
```

[↑ indeks](#indeks)

### rfgeneric

Domyka typ generyczny (`Dictionary<,>` na `Dictionary<string, int>`) i wywołuje metodę generyczną z typem znanym dopiero w czasie działania.

Do podmiany: `GenericMethod`, `Host`

```csharp
Type closed = typeof(Dictionary<,>).MakeGenericType(typeof(string), typeof(int));
object dictionary = Activator.CreateInstance(closed)!;
Type[] arguments = closed.GetGenericArguments();

object? result = typeof(Host).GetMethod(nameof(Host.GenericMethod))!
    .MakeGenericMethod(typeof(int))
    .Invoke(null, null);
```

[↑ indeks](#indeks)

### rfimpl

Sprawdza, czy typ implementuje interfejs generyczny z dowolnym argumentem. Zwykłe `IsAssignableFrom` nie działa dla otwartego `IParsable<>`.

```csharp
public static bool Implements(Type type, Type openInterface) =>
    type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == openInterface);
```

[↑ indeks](#indeks)

### rfinvoke

`Invoke` opakowuje wyjątki w `TargetInvocationException`. Ta metoda wypisuje właściwy wyjątek i czeka na metody `async` zwracające `Task`.

```csharp
using System.Reflection;

public static object? SafeInvoke(MethodInfo method, object? target, params object?[] args)
{
    try
    {
        object? result = method.Invoke(target, args);
        if (result is Task task) task.GetAwaiter().GetResult();
        return result;
    }
    catch (TargetInvocationException e)
    {
        Console.WriteLine($"{e.InnerException!.GetType().Name}: {e.InnerException.Message}");
        return null;
    }
}
```

[↑ indeks](#indeks)

### rfparse

Zamienia tekst na wartość dowolnego typu: string, enum, nullable i wszystko ze statycznym `TryParse`. Zwraca `false`, gdy tekst jest niepoprawny.

```csharp
using System.Reflection;

public static class Parsing
{
    public static bool TryConvert(Type type, string? text, out object? value)
    {
        value = text;
        if (type == typeof(string)) return true;
        type = Nullable.GetUnderlyingType(type) ?? type;
        if (type.IsEnum) return Enum.TryParse(type, text, true, out value);

        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
        // bool ma publiczne tylko TryParse(string, out bool)
        MethodInfo? method =
            type.GetMethod("TryParse", flags, [typeof(string), typeof(IFormatProvider), type.MakeByRefType()])
            ?? type.GetMethod("TryParse", flags, [typeof(string), type.MakeByRefType()]);
        if (method is null) throw new NotSupportedException($"Typ {type.Name} nie ma TryParse.");

        object?[] args = method.GetParameters().Length == 3 ? [text, null, null] : [text, null];
        bool ok = (bool)method.Invoke(null, args)!;
        value = args[^1];
        return ok;
    }
}
```

[↑ indeks](#indeks)

### rfprivate

Czyta i ustawia prywatne pole oraz wywołuje prywatną metodę. Bez `BindingFlags.NonPublic | Instance` zwróciłoby `null`.

Do podmiany: `_field`, `PrivateMethod`

```csharp
using System.Reflection;

const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;

FieldInfo field = obj.GetType().GetField("_field", hidden)!;
object? old = field.GetValue(obj);
field.SetValue(obj, value);

MethodInfo method = obj.GetType().GetMethod("PrivateMethod", hidden)!;
object? result = method.Invoke(obj, null);
```

[↑ indeks](#indeks)

### rfprops

Przechodzi po właściwościach obiektu i dla oznaczonych atrybutem wypisuje typ, nazwę i wartość.

Do podmiany: `MyPropAttribute`

```csharp
using System.Reflection;

foreach (PropertyInfo prop in obj.GetType().GetProperties())
{
    var attr = prop.GetCustomAttribute<MyPropAttribute>();
    if (attr is null) continue;
    Console.WriteLine($"{prop.PropertyType.Name} {prop.Name} = {prop.GetValue(obj)}");
}
```

[↑ indeks](#indeks)

### rftypes

Zwraca konkretne klasy z bieżącego assembly dziedziczące po typie bazowym lub implementujące go.

Do podmiany: `BaseType`

```csharp
using System.Reflection;

Type[] types = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => !t.IsAbstract && !t.IsInterface && t != typeof(BaseType))
    .Where(t => typeof(BaseType).IsAssignableFrom(t))
    .ToArray();
```

[↑ indeks](#indeks)

### rfunsafe

Deklaracja dająca bezpośredni dostęp do prywatnego pola, bez kosztu refleksji. Nazwa pola musi być znana przy kompilacji. Użycie: `SecretRef(obj) = "x";`.

Do podmiany: `TargetType`, `_secret`

```csharp
using System.Runtime.CompilerServices;

[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_secret")]
public static extern ref string SecretRef(TargetType target);
```

[↑ indeks](#indeks)

### attr

Deklaracja własnego atrybutu: gdzie można go nałożyć, czy wielokrotnie i czy jest dziedziczony. `name` to parametr pozycyjny, `Description` nazwany.

Do podmiany: `MyInfoAttribute`

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property,
    AllowMultiple = false, Inherited = false)]
public sealed class MyInfoAttribute(string name) : Attribute
{
    public string Name { get; } = name;
    public string? Description { get; set; }
}
```

[↑ indeks](#indeks)

### attrcaller

`Log` sam dostaje nazwę metody, plik i linię wywołania. `Assert` dostaje treść warunku jako tekst. Wartości wstawia kompilator.

```csharp
using System.Runtime.CompilerServices;

public static void Log(string message,
    [CallerMemberName] string member = "",
    [CallerFilePath] string file = "",
    [CallerLineNumber] int line = 0) =>
    Console.Error.WriteLine($"{message} ({member}, {file}:{line})");

public static void Assert(bool condition,
    [CallerArgumentExpression(nameof(condition))] string? expression = null)
{
    if (!condition) Console.Error.WriteLine($"Assertion failed: {expression}");
}
```

[↑ indeks](#indeks)

### attrgeneric

Atrybut z typem walidatora, np. `[Validator<EmailValidator>]`. `InvalidProperties` zwraca nazwy właściwości, które nie przeszły walidacji.

Do podmiany: `ValidatorAttribute`, `IValidator`

```csharp
using System.Reflection;

public interface IValidator { bool IsValid(object? value); }

public abstract class ValidatorBaseAttribute : Attribute
{
    public abstract IValidator Create();
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class ValidatorAttribute<T> : ValidatorBaseAttribute where T : IValidator, new()
{
    public override IValidator Create() => new T();
}

public static class Validation
{
    public static IEnumerable<string> InvalidProperties(object obj) =>
        from prop in obj.GetType().GetProperties()
        let attr = prop.GetCustomAttribute<ValidatorBaseAttribute>()
        where attr is not null && !attr.Create().IsValid(prop.GetValue(obj))
        select prop.Name;
}
```

[↑ indeks](#indeks)

### attrget

Sprawdza, czy atrybut jest nałożony, i odczytuje wszystkie jego wystąpienia z typu lub z assembly.

Do podmiany: `TagAttribute`, `Tagged`

```csharp
using System.Reflection;

bool has = typeof(Tagged).IsDefined(typeof(TagAttribute), inherit: false);
IEnumerable<TagAttribute> many = typeof(Tagged).GetCustomAttributes<TagAttribute>();
IEnumerable<TagAttribute> fromAssembly = Assembly.GetExecutingAssembly().GetCustomAttributes<TagAttribute>();
```

[↑ indeks](#indeks)

### rfalc

Kontekst do ładowania pluginów, który można zwolnić przez `Unload`. Zależności szuka obok DLL pluginu. Nazwy z `shared` bierze z kontekstu domyślnego, żeby host i plugin widziały ten sam interfejs.

Do podmiany: `PluginLoadContext`

```csharp

using System.Reflection;
using System.Runtime.Loader;

public sealed class PluginLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;
    private readonly string[] _shared;

    public PluginLoadContext(string pluginPath, params string[] shared) : base(isCollectible: true)
    {
        _resolver = new AssemblyDependencyResolver(pluginPath);
        _shared = shared;
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        // wspólny kontrakt musi pochodzić z domyślnego kontekstu, inaczej typy są "różne"
        if (_shared.Contains(assemblyName.Name)) return null;
        string? path = _resolver.ResolveAssemblyToPath(assemblyName);
        return path is null ? null : LoadFromAssemblyPath(path);
    }
}
```

[↑ indeks](#indeks)

### rfasm

Różne sposoby zdobycia `Assembly` i wypisanie jego publicznych typów.

```csharp
using System.Reflection;

Assembly current = Assembly.GetExecutingAssembly();
Assembly? entry = Assembly.GetEntryAssembly();
Assembly ofType = typeof(string).Assembly;
Assembly fromFile = Assembly.LoadFrom(Path.GetFullPath(path));

foreach (Type type in fromFile.GetExportedTypes())
    Console.WriteLine(type.FullName);
```

[↑ indeks](#indeks)

### rfplugins

Dla każdej ścieżki z `args` ładuje DLL, tworzy klasy implementujące interfejs i wywołuje je. Brakujące pliki pomija.

Wymaga: [`rfalc`](#rfalc)

Do podmiany: `IPlugin`

```csharp
foreach (string arg in args)
{
    string path = Path.GetFullPath(arg);
    if (!File.Exists(path))
    {
        Console.WriteLine($"Brak pliku: {path}");
        continue;
    }

    var context = new PluginLoadContext(path, typeof(IPlugin).Assembly.GetName().Name!);
    try
    {
        var types = context.LoadFromAssemblyPath(path).GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IPlugin).IsAssignableFrom(t));

        foreach (Type type in types)
        {
            var plugin = (IPlugin)Activator.CreateInstance(type)!;
            Console.WriteLine(plugin.Name);
        }
    }
    finally
    {
        context.Unload();
    }
}
```

[↑ indeks](#indeks)

### rfresource

Czyta plik wbudowany w assembly. Szuka po końcówce nazwy, więc nie trzeba znać przestrzeni nazw.

Do podmiany: `lorem`

```csharp
using System.Reflection;

// csproj: <EmbeddedResource Include="lorem.txt" />
Assembly assembly = Assembly.GetExecutingAssembly();
string resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("lorem.txt"));
using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
string content = reader.ReadToEnd();
```

[↑ indeks](#indeks)

### rfresx

Pobiera teksty w wybranym języku z plików `Resources.resx`, `Resources.pl.resx` itd.

Do podmiany: `MyApp`

```csharp
using System.Globalization;
using System.Resources;

Thread.CurrentThread.CurrentUICulture = new CultureInfo("pl");
var resources = new ResourceManager("MyApp.Resources", typeof(Program).Assembly);
Func<string, string?> text = key => resources.GetString(key);
```

[↑ indeks](#indeks)
