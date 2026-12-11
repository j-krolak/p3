// @desc Tworzenie obiektu: konstruktor bezparametrowy lub z argumentami
// @tags constructor CreateInstance ConstructorInfo new instance
// @vars MyType
class MyType
{
    public MyType() { }
    public MyType(int id, string name) { }
}

static class RfCreateDemo
{
    public static void Run()
    {
        // @begin
        Type type = typeof(MyType);

        if (type.GetConstructor(Type.EmptyTypes) is null)
            throw new InvalidOperationException($"{type.Name} nie ma publicznego konstruktora bezparametrowego.");
        object first = Activator.CreateInstance(type)!;

        var ctor = type.GetConstructor([typeof(int), typeof(string)])!;
        object second = ctor.Invoke([1, "name"]);
        // @end
        _ = (first, second);
    }
}
