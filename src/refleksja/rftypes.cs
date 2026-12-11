// @desc Wszystkie konkretne typy w assembly dziedziczące po / implementujące bazę
// @tags types derived subclass interface IsAssignableFrom scan
// @vars BaseType
using System.Reflection;

class BaseType { }

static class RfTypesDemo
{
    public static void Run()
    {
        // @begin
        Type[] types = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface && t != typeof(BaseType))
            .Where(t => typeof(BaseType).IsAssignableFrom(t))
            .ToArray();
        // @end
        _ = types;
    }
}
