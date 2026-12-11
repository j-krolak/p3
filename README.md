# Snippety C#: refleksja, atrybuty, assembly

Gotowce pod laboratorium [Zestawy, refleksja](https://csharp.mini.pw.edu.pl/pl/labs/07.assembly-reflection/)
i wykłady [08. Refleksja](https://csharp.mini.pw.edu.pl/pl/lectures/08.reflection/reflection/).

## Czego potrzebujesz?

### [TypeCrafter](docs/typecrafter.md)

- [Zbuduj obiekt z danych z konsoli](docs/typecrafter.md#zbuduj-obiekt-z-danych-z-konsoli)
- [Zamień tekst na dowolny typ](docs/typecrafter.md#zamień-tekst-na-dowolny-typ)

### [MiniTest](docs/minitest.md)

- [Atrybuty testowe](docs/minitest.md#atrybuty-testowe)
- [Klasa Assert](docs/minitest.md#klasa-assert)
- [Runner testów](docs/minitest.md#runner-testów)
- [Main: ładowanie DLL z testami](docs/minitest.md#main-ładowanie-dll-z-testami)

### [SharpArgs](docs/sharpargs.md)

- [Atrybuty Flag i Option](docs/sharpargs.md#atrybuty-flag-i-option)
- [Walidacja modelu](docs/sharpargs.md#walidacja-modelu)
- [Walidacja wszystkich modeli w assembly](docs/sharpargs.md#walidacja-wszystkich-modeli-w-assembly)
- [Parser argumentów](docs/sharpargs.md#parser-argumentów)

### [Refleksja](docs/refleksja.md)

- [Znajdź klasy dziedziczące lub implementujące](docs/refleksja.md#znajdź-klasy-dziedziczące-lub-implementujące)
- [Znajdź klasy i metody z atrybutem](docs/refleksja.md#znajdź-klasy-i-metody-z-atrybutem)
- [Właściwości z atrybutem](docs/refleksja.md#właściwości-z-atrybutem)
- [Wypisz wszystko o typie](docs/refleksja.md#wypisz-wszystko-o-typie)
- [Utwórz obiekt](docs/refleksja.md#utwórz-obiekt)
- [Prywatne pola i metody](docs/refleksja.md#prywatne-pola-i-metody)
- [Prywatne pole bez refleksji](docs/refleksja.md#prywatne-pole-bez-refleksji)
- [Typy i metody generyczne](docs/refleksja.md#typy-i-metody-generyczne)
- [Czy typ implementuje interfejs generyczny](docs/refleksja.md#czy-typ-implementuje-interfejs-generyczny)
- [Wywołaj metodę i złap wyjątek](docs/refleksja.md#wywołaj-metodę-i-złap-wyjątek)
- [Metoda jako delegat, pomiar czasu](docs/refleksja.md#metoda-jako-delegat-pomiar-czasu)

### [Atrybuty](docs/atrybuty.md)

- [Własny atrybut](docs/atrybuty.md#własny-atrybut)
- [Odczyt atrybutów](docs/atrybuty.md#odczyt-atrybutów)
- [Atrybut generyczny (walidator)](docs/atrybuty.md#atrybut-generyczny-walidator)
- [Skąd wywołano, treść warunku](docs/atrybuty.md#skąd-wywołano-treść-warunku)

### [Assembly i pluginy](docs/assembly.md)

- [Pobierz assembly](docs/assembly.md#pobierz-assembly)
- [Własny AssemblyLoadContext](docs/assembly.md#własny-assemblyloadcontext)
- [Załaduj pluginy z DLL](docs/assembly.md#załaduj-pluginy-z-dll)
- [Zasób wbudowany w assembly](docs/assembly.md#zasób-wbudowany-w-assembly)
- [Tłumaczenia z .resx](docs/assembly.md#tłumaczenia-z-resx)

## Instalacja

**Rider:** skopiuj `rider/reflection.sln.DotSettings` obok pliku rozwiązania i nazwij go tak jak rozwiązanie,
np. `Lab.sln` → `Lab.sln.DotSettings` (dla `.slnx`: `Lab.slnx.DotSettings`), po czym otwórz rozwiązanie ponownie.
Jeśli plik o tej nazwie już istnieje, zaimportuj szablony przez *Settings → Editor → Live Templates*.

**VS Code:** skopiuj `vscode/reflection.code-snippets` do katalogu `.vscode/` projektu.

W edytorze wpisz `tc`, `mt`, `sa`, `rf` albo `attr` i wybierz snippet z listy po opisie. Brakujące `using` dodasz przez `Alt+Enter` (Rider)
lub `Ctrl+.` (VS Code). Snippety z nagłówkami typów (całe klasy) wklejaj do pustego pliku.

## Ściąga csproj

```xml
<ItemGroup>
  <EmbeddedResource Include="lorem.txt" />
  <ProjectReference Include="../MiniTest/MiniTest.csproj" />
</ItemGroup>
```

Plugin, który ma zależności, potrzebuje w swoim csproj `<EnableDynamicLoading>true</EnableDynamicLoading>`.
