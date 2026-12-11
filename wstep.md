# Snippety C#: refleksja, atrybuty, assembly

Gotowce pod laboratorium [Zestawy, refleksja](https://csharp.mini.pw.edu.pl/pl/labs/07.assembly-reflection/)
i wykłady [08. Refleksja](https://csharp.mini.pw.edu.pl/pl/lectures/08.reflection/reflection/).

## Szukanie

- na GitHubie: `Ctrl+F` po [indeksie](#indeks) (opis i słowa kluczowe),
- w terminalu: `./szukaj.py plugin unload` (lista), `./szukaj.py rfalc` (kod).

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

## Rozwijanie

Każdy snippet to plik w `src/`: nagłówek `@desc`, `@tags`, `@vars`, `@req`, a kod między `@begin` i `@end`.

```sh
cd src && dotnet run   # kompilacja i testy
./build.py             # README.md, szablony Ridera i VS Code
```
