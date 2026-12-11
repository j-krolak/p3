// @desc Skan assembly: zwaliduj każdy typ pochodny i zbierz błędy w AggregateException
// @tags SharpArgs scan assembly AggregateException validator derived
// @vars SharpOptions
// @req savalidate
using System.Reflection;

public abstract class SharpOptions;

// @begin
public static class AssemblyValidator
{
    public static void Validate(Assembly assembly)
    {
        var errors = new List<Exception>();
        foreach (Type type in assembly.GetTypes()
                     .Where(t => !t.IsAbstract && t.IsSubclassOf(typeof(SharpOptions))))
        {
            try { ModelValidator.Validate(type); }
            catch (SharpArgsException e) { errors.Add(e); }
        }
        if (errors.Count > 0) throw new AggregateException(errors);
    }
}
// @end
