// @desc Własny zwalnialny AssemblyLoadContext z resolverem zależności (pluginy, runner testów)
// @tags AssemblyLoadContext plugin collectible unload resolver isolation
// @vars PluginLoadContext
// @begin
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
// @end
