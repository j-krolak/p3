// @desc MiniTest: runner (wykrywanie, priorytety, DataRow, Before/After, kolory, podsumowania)
// @tags MiniTest runner discovery priority DataRow console color summary passed failed
// @req mtattrs
// @req rfalc
// @begin
using System.Reflection;

public static class TestRunner
{
    public static (int Passed, int Failed) RunAssembly(Assembly assembly)
    {
        int passed = 0, failed = 0;
        foreach (Type type in assembly.GetTypes().Where(t => t.IsDefined(typeof(TestClassAttribute))))
        {
            var (p, f) = RunClass(type);
            passed += p;
            failed += f;
        }
        Console.WriteLine($"{assembly.GetName().Name}: total {passed + failed}, passed {passed}, failed {failed}");
        return (passed, failed);
    }

    private static (int, int) RunClass(Type type)
    {
        if (type.GetConstructor(Type.EmptyTypes) is null)
        {
            Write(ConsoleColor.Yellow, $"Warning: {type.Name} bez konstruktora bezparametrowego, pomijam.");
            return (0, 0);
        }

        object instance = Activator.CreateInstance(type)!;
        MethodInfo[] methods = type.GetMethods();
        MethodInfo? before = methods.FirstOrDefault(m => m.IsDefined(typeof(BeforeEachAttribute)));
        MethodInfo? after = methods.FirstOrDefault(m => m.IsDefined(typeof(AfterEachAttribute)));
        int passed = 0, failed = 0;

        Console.WriteLine($"== {type.Name} {type.GetCustomAttribute<DescriptionAttribute>()?.Description}");
        var tests = methods.Where(m => m.IsDefined(typeof(TestMethodAttribute)))
            .OrderBy(m => m.GetCustomAttribute<PriorityAttribute>()?.Priority ?? 0)
            .ThenBy(m => m.Name, StringComparer.Ordinal);

        foreach (MethodInfo test in tests)
        {
            var rows = test.GetCustomAttributes<DataRowAttribute>().ToArray();
            var cases = rows.Length > 0
                ? rows.Select(r => (Args: r.Data, Info: r.Description))
                : [(Args: Array.Empty<object?>(), Info: null)];

            foreach (var (args, info) in cases)
            {
                if (!Matches(test.GetParameters(), args))
                {
                    Write(ConsoleColor.Yellow, $"Warning: {test.Name}: złe parametry, pomijam.");
                    continue;
                }

                string name = $"{test.Name} {info ?? test.GetCustomAttribute<DescriptionAttribute>()?.Description}";
                try
                {
                    Call(before, instance);
                    try { Call(test, instance, args); }
                    finally { Call(after, instance); }
                    passed++;
                    Write(ConsoleColor.Green, $"PASSED {name}");
                }
                catch (Exception e)
                {
                    failed++;
                    Write(ConsoleColor.Red, $"FAILED {name}: {e.Message}");
                }
            }
        }

        Console.WriteLine($"total {passed + failed}, passed {passed}, failed {failed}");
        return (passed, failed);
    }

    private static bool Matches(ParameterInfo[] parameters, object?[] args) =>
        parameters.Length == args.Length && parameters.Zip(args).All(x => x.Second is null
            ? !x.First.ParameterType.IsValueType || Nullable.GetUnderlyingType(x.First.ParameterType) is not null
            : x.First.ParameterType.IsInstanceOfType(x.Second));

    private static void Call(MethodInfo? method, object instance, object?[]? args = null)
    {
        object? result = method?.Invoke(instance, BindingFlags.DoNotWrapExceptions, null, args, null);
        if (result is Task task) task.GetAwaiter().GetResult();
    }

    private static void Write(ConsoleColor color, string text)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
// @end
