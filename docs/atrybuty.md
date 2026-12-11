# Atrybuty

[← spis](../README.md)

| Skrót | Do czego |
|---|---|
| [`attr`](#attr) | Własny atrybut |
| [`attrget`](#attrget) | Odczyt atrybutów |
| [`attrgeneric`](#attrgeneric) | Atrybut generyczny (walidator) |
| [`attrcaller`](#attrcaller) | Skąd wywołano, treść warunku |

---

## attr

**Własny atrybut.** Deklaracja własnego atrybutu: gdzie można go nałożyć, czy wielokrotnie i czy jest dziedziczony. `name` to parametr pozycyjny, `Description` nazwany.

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

---

## attrget

**Odczyt atrybutów.** Sprawdza, czy atrybut jest nałożony, i odczytuje wszystkie jego wystąpienia z typu lub z assembly.

Do podmiany: `TagAttribute`, `Tagged`

```csharp
using System.Reflection;

bool has = typeof(Tagged).IsDefined(typeof(TagAttribute), inherit: false);
IEnumerable<TagAttribute> many = typeof(Tagged).GetCustomAttributes<TagAttribute>();
IEnumerable<TagAttribute> fromAssembly = Assembly.GetExecutingAssembly().GetCustomAttributes<TagAttribute>();
```

---

## attrgeneric

**Atrybut generyczny (walidator).** Atrybut z typem walidatora, np. `[Validator<EmailValidator>]`. `InvalidProperties` zwraca nazwy właściwości, które nie przeszły walidacji.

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

---

## attrcaller

**Skąd wywołano, treść warunku.** `Log` sam dostaje nazwę metody, plik i linię wywołania. `Assert` dostaje treść warunku jako tekst. Wartości wstawia kompilator.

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
