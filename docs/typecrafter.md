# TypeCrafter

[← spis](../README.md)

| Skrót | Do czego |
|---|---|
| [`tccraft`](#tccraft) | Zbuduj obiekt z danych z konsoli |
| [`rfparse`](#rfparse) | Zamień tekst na dowolny typ |

---

## tccraft

**Zbuduj obiekt z danych z konsoli.** Tworzy obiekt `T` i wypełnia jego publiczne właściwości. Stringi i typy z `TryParse` czyta z konsoli, a dla pozostałych wywołuje sam siebie przez `MakeGenericMethod`. Błędne dane kończą się `ParseException`, brak konstruktora bezparametrowego `InvalidOperationException`.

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

---

## rfparse

**Zamień tekst na dowolny typ.** Zamienia tekst na wartość dowolnego typu: string, enum, nullable i wszystko ze statycznym `TryParse`. Zwraca `false`, gdy tekst jest niepoprawny.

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
