// @desc Odczyt zasobu osadzonego (EmbeddedResource) jako tekst
// @tags embedded resource GetManifestResourceStream csproj
// @vars lorem
using System.Reflection;

static class RfResourceDemo
{
    public static void Run()
    {
        // @begin
        // csproj: <EmbeddedResource Include="lorem.txt" />
        Assembly assembly = Assembly.GetExecutingAssembly();
        string resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("lorem.txt"));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        string content = reader.ReadToEnd();
        // @end
        Console.WriteLine(content);
    }
}
