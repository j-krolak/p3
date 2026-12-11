// @desc MiniTest: Main runnera, ładuje DLL z args w osobnych kontekstach
// @tags MiniTest main args AssemblyLoadContext unload
// @req rfalc
// @req mtrunner
static class MtMainDemo
{
    public static void Run(string[] args)
    {
        // @begin
        foreach (string path in args.Select(a => Path.GetFullPath(a)))
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Warning: brak pliku {path}");
                continue;
            }

            // biblioteka z atrybutami musi być współdzielona z runnerem
            var context = new PluginLoadContext(path, typeof(TestClassAttribute).Assembly.GetName().Name!);
            try { TestRunner.RunAssembly(context.LoadFromAssemblyPath(path)); }
            finally { context.Unload(); }
        }
        // @end
    }
}
