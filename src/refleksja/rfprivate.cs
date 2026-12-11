// @desc Odczyt i zapis prywatnego pola, wywołanie prywatnej metody
// @tags private field method NonPublic GetField SetValue Invoke
// @vars _field, PrivateMethod
using System.Reflection;

static class RfPrivateDemo
{
    public static void Run(object obj, object value)
    {
        // @begin
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;

        FieldInfo field = obj.GetType().GetField("_field", hidden)!;
        object? old = field.GetValue(obj);
        field.SetValue(obj, value);

        MethodInfo method = obj.GetType().GetMethod("PrivateMethod", hidden)!;
        object? result = method.Invoke(obj, null);
        // @end
        _ = (old, result);
    }
}
