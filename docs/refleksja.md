# Refleksja

[← spis](../README.md)

| Skrót | Do czego |
|---|---|
| [`rftypes`](#rftypes) | Znajdź klasy dziedziczące lub implementujące |
| [`rfattrtypes`](#rfattrtypes) | Znajdź klasy i metody z atrybutem |
| [`rfprops`](#rfprops) | Właściwości z atrybutem |
| [`rfdump`](#rfdump) | Wypisz wszystko o typie |
| [`rfcreate`](#rfcreate) | Utwórz obiekt |
| [`rfprivate`](#rfprivate) | Prywatne pola i metody |
| [`rfunsafe`](#rfunsafe) | Prywatne pole bez refleksji |
| [`rfgeneric`](#rfgeneric) | Typy i metody generyczne |
| [`rfimpl`](#rfimpl) | Czy typ implementuje interfejs generyczny |
| [`rfinvoke`](#rfinvoke) | Wywołaj metodę i złap wyjątek |
| [`rfdelegate`](#rfdelegate) | Metoda jako delegat, pomiar czasu |

---

## rftypes

**Znajdź klasy dziedziczące lub implementujące.** Zwraca konkretne klasy z bieżącego assembly dziedziczące po typie bazowym lub implementujące go.

Do podmiany: `BaseType`

```csharp
using System.Reflection;

Type[] types = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => !t.IsAbstract && !t.IsInterface && t != typeof(BaseType))
    .Where(t => typeof(BaseType).IsAssignableFrom(t))
    .ToArray();
```

---

## rfattrtypes

**Znajdź klasy i metody z atrybutem.** Znajduje klasy z danym atrybutem, a w nich publiczne metody instancyjne z drugim atrybutem.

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

---

## rfprops

**Właściwości z atrybutem.** Przechodzi po właściwościach obiektu i dla oznaczonych atrybutem wypisuje typ, nazwę i wartość.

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

---

## rfdump

**Wypisz wszystko o typie.** Wypisuje klasę bazową, interfejsy, pola, właściwości, konstruktory i metody typu, także prywatne i statyczne. Bez składowych dziedziczonych (`DeclaredOnly`).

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

---

## rfcreate

**Utwórz obiekt.** Dwa sposoby tworzenia obiektu: `Activator.CreateInstance` dla konstruktora bezparametrowego i `ConstructorInfo.Invoke` dla konstruktora z argumentami.

Do podmiany: `MyType`

```csharp
Type type = typeof(MyType);

if (type.GetConstructor(Type.EmptyTypes) is null)
    throw new InvalidOperationException($"{type.Name} nie ma publicznego konstruktora bezparametrowego.");
object first = Activator.CreateInstance(type)!;

var ctor = type.GetConstructor([typeof(int), typeof(string)])!;
object second = ctor.Invoke([1, "name"]);
```

---

## rfprivate

**Prywatne pola i metody.** Czyta i ustawia prywatne pole oraz wywołuje prywatną metodę. Bez `BindingFlags.NonPublic | Instance` zwróciłoby `null`.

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

---

## rfunsafe

**Prywatne pole bez refleksji.** Deklaracja dająca bezpośredni dostęp do prywatnego pola, bez kosztu refleksji. Nazwa pola musi być znana przy kompilacji. Użycie: `SecretRef(obj) = "x";`.

Do podmiany: `TargetType`, `_secret`

```csharp
using System.Runtime.CompilerServices;

[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_secret")]
public static extern ref string SecretRef(TargetType target);
```

---

## rfgeneric

**Typy i metody generyczne.** Domyka typ generyczny (`Dictionary<,>` na `Dictionary<string, int>`) i wywołuje metodę generyczną z typem znanym dopiero w czasie działania.

Do podmiany: `GenericMethod`, `Host`

```csharp
Type closed = typeof(Dictionary<,>).MakeGenericType(typeof(string), typeof(int));
object dictionary = Activator.CreateInstance(closed)!;
Type[] arguments = closed.GetGenericArguments();

object? result = typeof(Host).GetMethod(nameof(Host.GenericMethod))!
    .MakeGenericMethod(typeof(int))
    .Invoke(null, null);
```

---

## rfimpl

**Czy typ implementuje interfejs generyczny.** Sprawdza, czy typ implementuje interfejs generyczny z dowolnym argumentem. Zwykłe `IsAssignableFrom` nie działa dla otwartego `IParsable<>`.

```csharp
public static bool Implements(Type type, Type openInterface) =>
    type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == openInterface);
```

---

## rfinvoke

**Wywołaj metodę i złap wyjątek.** `Invoke` opakowuje wyjątki w `TargetInvocationException`. Ta metoda wypisuje właściwy wyjątek i czeka na metody `async` zwracające `Task`.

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

---

## rfdelegate

**Metoda jako delegat, pomiar czasu.** Zamienia metody statyczne bez parametrów na delegaty `Action` i mierzy ich czas. Metody o innej sygnaturze pomija. Delegat jest dużo szybszy niż `Invoke`.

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
