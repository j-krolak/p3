# SharpArgs

[← spis](../README.md)

- [Atrybuty Flag i Option](#atrybuty-flag-i-option)
- [Walidacja modelu](#walidacja-modelu)
- [Walidacja wszystkich modeli w assembly](#walidacja-wszystkich-modeli-w-assembly)
- [Parser argumentów](#parser-argumentów)

---

## Atrybuty Flag i Option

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

---

## Walidacja modelu

Sprawdza model: flagi muszą być `bool`, opcje `string` albo `IParsable<>`, a krótkie formy nie mogą się powtarzać. Rzuca pierwszy znaleziony błąd.

Wymaga: [Atrybuty Flag i Option](#atrybuty-flag-i-option)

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

---

## Walidacja wszystkich modeli w assembly

Waliduje wszystkie klasy w assembly dziedziczące po `SharpOptions`. Nie przerywa na pierwszym błędzie, tylko zbiera je w `AggregateException`.

Wymaga: [Walidacja modelu](#walidacja-modelu)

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

---

## Parser argumentów

Zamienia `args` na obiekt modelu. Zwraca model i listę błędów: nieznany argument, zła wartość, brak wymaganej opcji. Używa wartości `Default`.

Wymaga: [Atrybuty Flag i Option](#atrybuty-flag-i-option), [Zamień tekst na dowolny typ](typecrafter.md#zamień-tekst-na-dowolny-typ)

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
