// @desc Pętla po ścieżkach DLL z args: załaduj, znajdź implementacje interfejsu, wywołaj, Unload
// @tags plugin load args interface IsAssignableFrom CreateInstance unload
// @vars IPlugin
// @req rfalc
public interface IPlugin { string Name { get; } }

static class RfPluginsDemo
{
    public static void Run(string[] args)
    {
        // @begin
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
        // @end
    }
}
