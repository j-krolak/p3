// @desc Wypisanie wszystkich składowych typu (także prywatnych i statycznych)
// @tags members fields properties methods constructors BindingFlags NonPublic dump
using System.Reflection;

static class RfDumpDemo
{
    // @begin
    public static void Dump(Type type)
    {
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic |
                                 BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        Console.WriteLine($"{type.FullName} : {type.BaseType?.Name}");
        foreach (Type i in type.GetInterfaces())
            Console.WriteLine($"  interface {i.Name}");
        foreach (FieldInfo f in type.GetFields(all))
            Console.WriteLine($"  field {f.FieldType.Name} {f.Name}");
        foreach (PropertyInfo p in type.GetProperties(all))
            Console.WriteLine($"  property {p.PropertyType.Name} {p.Name} get={p.CanRead} set={p.CanWrite}");
        foreach (ConstructorInfo c in type.GetConstructors(all))
            Console.WriteLine($"  ctor({string.Join(", ", c.GetParameters().Select(x => x.ParameterType.Name))})");
        foreach (MethodInfo m in type.GetMethods(all).Where(m => !m.IsSpecialName))
            Console.WriteLine($"  method {m.ReturnType.Name} {m.Name}({string.Join(", ", m.GetParameters().Select(x => $"{x.ParameterType.Name} {x.Name}"))})");
    }
    // @end
}
