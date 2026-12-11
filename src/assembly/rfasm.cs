// @desc Pobranie assembly: bieżące, startowe, z typu, z pliku
// @tags assembly load executing entry path
using System.Reflection;
static class RfAsmDemo
{
    public static void Run(string path)
    {
        // @begin
        Assembly current = Assembly.GetExecutingAssembly();
        Assembly? entry = Assembly.GetEntryAssembly();
        Assembly ofType = typeof(string).Assembly;
        Assembly fromFile = Assembly.LoadFrom(Path.GetFullPath(path));

        foreach (Type type in fromFile.GetExportedTypes())
            Console.WriteLine(type.FullName);
        // @end
    }
}
