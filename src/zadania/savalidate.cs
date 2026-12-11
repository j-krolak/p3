// @desc SharpArgs: walidacja modelu (typy flag/opcji, duplikaty krótkich form)
// @tags SharpArgs validate duplicates bool IParsable GroupBy
// @req saattr
// @begin
using System.Reflection;

public class SharpArgsException(string message) : Exception(message);

public static class ModelValidator
{
    public static void Validate(Type model)
    {
        var props = model.GetProperties();

        foreach (var prop in props.Where(p => p.IsDefined(typeof(FlagAttribute))))
            if (prop.PropertyType != typeof(bool))
                throw new SharpArgsException($"{model.Name}.{prop.Name}: flaga musi być typu bool.");

        foreach (var prop in props.Where(p => p.IsDefined(typeof(OptionAttribute))))
            if (prop.PropertyType != typeof(string) &&
                !prop.PropertyType.GetInterfaces().Any(i =>
                    i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IParsable<>)))
                throw new SharpArgsException($"{model.Name}.{prop.Name}: typ nie jest IParsable.");

        var duplicates = props
            .Select(p => p.GetCustomAttribute<FlagAttribute>()?.Short ?? p.GetCustomAttribute<OptionAttribute>()?.Short)
            .OfType<char>()
            .GroupBy(c => c)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToArray();
        if (duplicates.Length > 0)
            throw new SharpArgsException($"{model.Name}: powtórzone: {string.Join(", ", duplicates)}.");
    }
}
// @end
