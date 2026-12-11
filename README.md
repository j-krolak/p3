# Snippety C#: refleksja, atrybuty, assembly

Gotowce pod laboratorium [Zestawy, refleksja](https://csharp.mini.pw.edu.pl/pl/labs/07.assembly-reflection/)
i wykłady [08. Refleksja](https://csharp.mini.pw.edu.pl/pl/lectures/08.reflection/reflection/).

## Czego potrzebujesz?

### [TypeCrafter](docs/typecrafter.md)

| Do czego | Skrót |
|---|---|
| Zbuduj obiekt z danych z konsoli | [`tccraft`](docs/typecrafter.md#tccraft) |
| Zamień tekst na dowolny typ | [`rfparse`](docs/typecrafter.md#rfparse) |

### [MiniTest](docs/minitest.md)

| Do czego | Skrót |
|---|---|
| Atrybuty testowe | [`mtattrs`](docs/minitest.md#mtattrs) |
| Klasa Assert | [`mtassert`](docs/minitest.md#mtassert) |
| Runner testów | [`mtrunner`](docs/minitest.md#mtrunner) |
| Main: ładowanie DLL z testami | [`mtmain`](docs/minitest.md#mtmain) |

### [SharpArgs](docs/sharpargs.md)

| Do czego | Skrót |
|---|---|
| Atrybuty Flag i Option | [`saattr`](docs/sharpargs.md#saattr) |
| Walidacja modelu | [`savalidate`](docs/sharpargs.md#savalidate) |
| Walidacja wszystkich modeli w assembly | [`sascan`](docs/sharpargs.md#sascan) |
| Parser argumentów | [`saparse`](docs/sharpargs.md#saparse) |

### [Refleksja](docs/refleksja.md)

| Do czego | Skrót |
|---|---|
| Znajdź klasy dziedziczące lub implementujące | [`rftypes`](docs/refleksja.md#rftypes) |
| Znajdź klasy i metody z atrybutem | [`rfattrtypes`](docs/refleksja.md#rfattrtypes) |
| Właściwości z atrybutem | [`rfprops`](docs/refleksja.md#rfprops) |
| Wypisz wszystko o typie | [`rfdump`](docs/refleksja.md#rfdump) |
| Utwórz obiekt | [`rfcreate`](docs/refleksja.md#rfcreate) |
| Prywatne pola i metody | [`rfprivate`](docs/refleksja.md#rfprivate) |
| Prywatne pole bez refleksji | [`rfunsafe`](docs/refleksja.md#rfunsafe) |
| Typy i metody generyczne | [`rfgeneric`](docs/refleksja.md#rfgeneric) |
| Czy typ implementuje interfejs generyczny | [`rfimpl`](docs/refleksja.md#rfimpl) |
| Wywołaj metodę i złap wyjątek | [`rfinvoke`](docs/refleksja.md#rfinvoke) |
| Metoda jako delegat, pomiar czasu | [`rfdelegate`](docs/refleksja.md#rfdelegate) |

### [Atrybuty](docs/atrybuty.md)

| Do czego | Skrót |
|---|---|
| Własny atrybut | [`attr`](docs/atrybuty.md#attr) |
| Odczyt atrybutów | [`attrget`](docs/atrybuty.md#attrget) |
| Atrybut generyczny (walidator) | [`attrgeneric`](docs/atrybuty.md#attrgeneric) |
| Skąd wywołano, treść warunku | [`attrcaller`](docs/atrybuty.md#attrcaller) |

### [Assembly i pluginy](docs/assembly.md)

| Do czego | Skrót |
|---|---|
| Pobierz assembly | [`rfasm`](docs/assembly.md#rfasm) |
| Własny AssemblyLoadContext | [`rfalc`](docs/assembly.md#rfalc) |
| Załaduj pluginy z DLL | [`rfplugins`](docs/assembly.md#rfplugins) |
| Zasób wbudowany w assembly | [`rfresource`](docs/assembly.md#rfresource) |
| Tłumaczenia z .resx | [`rfresx`](docs/assembly.md#rfresx) |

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
