// @desc SharpArgs: parser args -> model (-s / --long, flagi, opcje, Default, Required, błędy)
// @tags SharpArgs parse args flags options Unknown option Required Default
// @req saattr
// @req rfparse
// @begin
using System.Reflection;

public static class ArgsParser
{
    public static (T Model, List<string> Errors) Parse<T>(string[] args) where T : new()
    {
        T model = new();
        var errors = new List<string>();
        var props = typeof(T).GetProperties();
        var seen = new HashSet<PropertyInfo>();

        bool Is(string arg, char @short, string? @long) =>
            arg == $"-{@short}" || (@long is not null && arg == $"--{@long}");

        void Assign(PropertyInfo prop, string text)
        {
            if (Parsing.TryConvert(prop.PropertyType, text, out var value)) prop.SetValue(model, value);
            else errors.Add($"Invalid value: {text}.");
        }

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            var flag = props.FirstOrDefault(p => p.GetCustomAttribute<FlagAttribute>() is { } f && Is(arg, f.Short, f.Long));
            var option = props.FirstOrDefault(p => p.GetCustomAttribute<OptionAttribute>() is { } o && Is(arg, o.Short, o.Long));

            if (flag is not null) flag.SetValue(model, true);
            else if (option is not null && i + 1 < args.Length)
            {
                seen.Add(option);
                Assign(option, args[++i]);
            }
            else errors.Add($"Unknown option: {arg}.");
        }

        foreach (var prop in props.Where(p => !seen.Contains(p)))
        {
            if (prop.GetCustomAttribute<OptionAttribute>() is not { } o) continue;
            if (o.Default is not null) Assign(prop, o.Default);
            else if (o.Required) errors.Add($"Missing required option: {o.Id}.");
        }

        return (model, errors);
    }
}
// @end
