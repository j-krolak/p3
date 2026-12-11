# Assembly i pluginy

[← spis](../README.md)

| Skrót | Do czego |
|---|---|
| [`rfasm`](#rfasm) | Pobierz assembly |
| [`rfalc`](#rfalc) | Własny AssemblyLoadContext |
| [`rfplugins`](#rfplugins) | Załaduj pluginy z DLL |
| [`rfresource`](#rfresource) | Zasób wbudowany w assembly |
| [`rfresx`](#rfresx) | Tłumaczenia z .resx |

---

## rfasm

**Pobierz assembly.** Różne sposoby zdobycia `Assembly` i wypisanie jego publicznych typów.

```csharp
using System.Reflection;

Assembly current = Assembly.GetExecutingAssembly();
Assembly? entry = Assembly.GetEntryAssembly();
Assembly ofType = typeof(string).Assembly;
Assembly fromFile = Assembly.LoadFrom(Path.GetFullPath(path));

foreach (Type type in fromFile.GetExportedTypes())
    Console.WriteLine(type.FullName);
```

---

## rfalc

**Własny AssemblyLoadContext.** Kontekst do ładowania pluginów, który można zwolnić przez `Unload`. Zależności szuka obok DLL pluginu. Nazwy z `shared` bierze z kontekstu domyślnego, żeby host i plugin widziały ten sam interfejs.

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

---

## rfplugins

**Załaduj pluginy z DLL.** Dla każdej ścieżki z `args` ładuje DLL, tworzy klasy implementujące interfejs i wywołuje je. Brakujące pliki pomija.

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

---

## rfresource

**Zasób wbudowany w assembly.** Czyta plik wbudowany w assembly. Szuka po końcówce nazwy, więc nie trzeba znać przestrzeni nazw.

Do podmiany: `lorem`

```csharp
using System.Reflection;

// csproj: <EmbeddedResource Include="lorem.txt" />
Assembly assembly = Assembly.GetExecutingAssembly();
string resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("lorem.txt"));
using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
string content = reader.ReadToEnd();
```

---

## rfresx

**Tłumaczenia z .resx.** Pobiera teksty w wybranym języku z plików `Resources.resx`, `Resources.pl.resx` itd.

Do podmiany: `MyApp`

```csharp
using System.Globalization;
using System.Resources;

Thread.CurrentThread.CurrentUICulture = new CultureInfo("pl");
var resources = new ResourceManager("MyApp.Resources", typeof(Program).Assembly);
Func<string, string?> text = key => resources.GetString(key);
```
