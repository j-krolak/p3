// @desc TypeCrafter: CraftInstance<T>() buduje obiekt z danych z konsoli (rekurencyjnie)
// @tags TypeCrafter CraftInstance console recursive MakeGenericMethod ParseException
// @req rfparse
using System.Reflection;

// @begin
public class ParseException(string message) : Exception(message);

public static class TypeCrafter
{
    public static T CraftInstance<T>()
    {
        Type type = typeof(T);
        if (!type.IsValueType && type.GetConstructor(Type.EmptyTypes) is null)
            throw new InvalidOperationException($"{type.Name} nie ma publicznego konstruktora bezparametrowego.");

        object instance = Activator.CreateInstance(type)!;
        foreach (PropertyInfo prop in type.GetProperties().Where(p => p.SetMethod is { IsPublic: true }))
        {
            Type target = prop.PropertyType;
            object? value;
            if (target == typeof(string) || target.GetMethods().Any(m => m is { Name: "TryParse", IsStatic: true }))
            {
                Console.Write($"{type.Name}.{prop.Name} ({target.Name}): ");
                string? input = Console.ReadLine();
                if (!Parsing.TryConvert(target, input, out value))
                    throw new ParseException($"Nie można sparsować '{input}' do {target.Name}.");
            }
            else
            {
                value = typeof(TypeCrafter).GetMethod(nameof(CraftInstance))!
                    .MakeGenericMethod(target)
                    .Invoke(null, BindingFlags.DoNotWrapExceptions, null, null, null);
            }
            prop.SetValue(instance, value);
        }
        return (T)instance;
    }
}
// @end
