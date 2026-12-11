// @desc Konwersja stringa na dowolny typ przez statyczne TryParse (out + MakeByRefType)
// @tags TryParse parse IParsable MakeByRefType out enum nullable convert
using System.Reflection;

// @begin
public static class Parsing
{
    public static bool TryConvert(Type type, string? text, out object? value)
    {
        value = text;
        if (type == typeof(string)) return true;
        type = Nullable.GetUnderlyingType(type) ?? type;
        if (type.IsEnum) return Enum.TryParse(type, text, true, out value);

        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
        // bool ma publiczne tylko TryParse(string, out bool)
        MethodInfo? method =
            type.GetMethod("TryParse", flags, [typeof(string), typeof(IFormatProvider), type.MakeByRefType()])
            ?? type.GetMethod("TryParse", flags, [typeof(string), type.MakeByRefType()]);
        if (method is null) throw new NotSupportedException($"Typ {type.Name} nie ma TryParse.");

        object?[] args = method.GetParameters().Length == 3 ? [text, null, null] : [text, null];
        bool ok = (bool)method.Invoke(null, args)!;
        value = args[^1];
        return ok;
    }
}
// @end
