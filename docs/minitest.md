# MiniTest

[← spis](../README.md)

| Skrót | Do czego |
|---|---|
| [`mtattrs`](#mtattrs) | Atrybuty testowe |
| [`mtassert`](#mtassert) | Klasa Assert |
| [`mtrunner`](#mtrunner) | Runner testów |
| [`mtmain`](#mtmain) | Main: ładowanie DLL z testami |

---

## mtattrs

**Atrybuty testowe.** Atrybuty, którymi oznacza się klasy i metody testowe. Same nic nie robią, odczytuje je runner (`mtrunner`). `DataRow` można nałożyć wiele razy, a opis podaje się jako `Description = "..."`.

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

---

## mtassert

**Klasa Assert.** Asercje do testów. Każda nieudana rzuca `AssertionException`, a runner liczy taki test jako `FAILED`.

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

---

## mtrunner

**Runner testów.** Szuka w assembly klas z `[TestClass]`, sortuje testy po `Priority`, potem po nazwie, i uruchamia każdy z `BeforeEach` i `AfterEach`. Każdy `DataRow` to osobny test. Złe konfiguracje pomija z ostrzeżeniem.

Wymaga: [`mtattrs`](#mtattrs), [`rfalc`](assembly.md#rfalc)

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

---

## mtmain

**Main: ładowanie DLL z testami.** Część `Main`: dla każdej ścieżki z `args` ładuje DLL do osobnego kontekstu, uruchamia testy i zwalnia kontekst. Assembly z atrybutami jest współdzielone, inaczej runner nie znalazłby żadnego testu.

Wymaga: [`rfalc`](assembly.md#rfalc), [`mtrunner`](#mtrunner)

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
