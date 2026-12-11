// @desc Klasy oznaczone atrybutem + ich metody z atrybutem
// @tags attribute types methods GetCustomAttribute IsDefined scan
// @vars ClassMarkAttribute, MethodMarkAttribute
using System.Reflection;

class ClassMarkAttribute : Attribute { }
class MethodMarkAttribute : Attribute { }

static class RfAttrTypesDemo
{
    public static void Run(Assembly assembly)
    {
        // @begin
        var classes = assembly.GetTypes().Where(t => t.IsDefined(typeof(ClassMarkAttribute)));
        foreach (Type type in classes)
        {
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.IsDefined(typeof(MethodMarkAttribute)));
            foreach (MethodInfo method in methods)
                Console.WriteLine($"{type.Name}.{method.Name}");
        }
        // @end
    }
}
