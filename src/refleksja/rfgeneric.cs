// @desc Typy i metody generyczne: MakeGenericType, MakeGenericMethod
// @tags generic MakeGenericType MakeGenericMethod GetGenericArguments open type
// @vars GenericMethod, Host
static class Host
{
    public static string GenericMethod<T>() => typeof(T).Name;
}

static class RfGenericDemo
{
    public static void Run()
    {
        // @begin
        Type closed = typeof(Dictionary<,>).MakeGenericType(typeof(string), typeof(int));
        object dictionary = Activator.CreateInstance(closed)!;
        Type[] arguments = closed.GetGenericArguments();

        object? result = typeof(Host).GetMethod(nameof(Host.GenericMethod))!
            .MakeGenericMethod(typeof(int))
            .Invoke(null, null);
        // @end
        _ = (dictionary, arguments, result);
    }
}
