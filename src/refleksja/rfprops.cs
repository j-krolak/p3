// @desc Właściwości z atrybutem: odczyt atrybutu, typu i wartości
// @tags properties attribute PropertyInfo GetValue
// @vars MyPropAttribute
using System.Reflection;

class MyPropAttribute : Attribute { }

static class RfPropsDemo
{
    public static void Run(object obj)
    {
        // @begin
        foreach (PropertyInfo prop in obj.GetType().GetProperties())
        {
            var attr = prop.GetCustomAttribute<MyPropAttribute>();
            if (attr is null) continue;
            Console.WriteLine($"{prop.PropertyType.Name} {prop.Name} = {prop.GetValue(obj)}");
        }
        // @end
    }
}
