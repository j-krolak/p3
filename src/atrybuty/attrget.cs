// @desc Odczyt atrybutów (jeden i wiele) z typu, metody, assembly
// @tags GetCustomAttribute GetCustomAttributes read assembly
// @vars TagAttribute, Tagged
using System.Reflection;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class TagAttribute : Attribute { }
[Tag] class Tagged { }

static class AttrGetDemo
{
    public static void Run()
    {
        // @begin
        bool has = typeof(Tagged).IsDefined(typeof(TagAttribute), inherit: false);
        IEnumerable<TagAttribute> many = typeof(Tagged).GetCustomAttributes<TagAttribute>();
        IEnumerable<TagAttribute> fromAssembly = Assembly.GetExecutingAssembly().GetCustomAttributes<TagAttribute>();
        // @end
        _ = (has, many, fromAssembly);
    }
}
