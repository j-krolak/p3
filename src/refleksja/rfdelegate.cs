// @desc Szybkie wywołania: MethodInfo -> delegat (sprawdza też sygnaturę)
// @tags delegate CreateDelegate performance benchmark Stopwatch signature
// @vars MyHost
using System.Diagnostics;
using System.Reflection;

static class MyHost { public static void A() { } }

static class RfDelegateDemo
{
    public static void Run()
    {
        // @begin
        foreach (MethodInfo method in typeof(MyHost).GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            if (Delegate.CreateDelegate(typeof(Action), method, throwOnBindFailure: false) is not Action action)
                continue;

            var watch = Stopwatch.StartNew();
            for (int i = 0; i < 1000; i++) action();
            Console.WriteLine($"{method.Name}: {watch.Elapsed.TotalMicroseconds / 1000:F3} us");
        }
        // @end
    }
}
