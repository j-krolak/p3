using System.Reflection;

static void Check(bool ok, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(ok))] string? what = null)
{
    if (!ok) throw new Exception($"FAIL: {what}");
}

Check(Parsing.TryConvert(typeof(int), "5", out var five) && five is 5);
Check(Parsing.TryConvert(typeof(bool), "true", out var yes) && yes is true);
Check(Parsing.TryConvert(typeof(Guid?), Guid.Empty.ToString(), out _));
Check(!Parsing.TryConvert(typeof(decimal), "x", out _));
Check(RfImplDemo.Implements(typeof(int), typeof(IParsable<>)));

Console.SetIn(new StringReader("7\nAla\n2\n"));
var crafted = TypeCrafter.CraftInstance<Outer>();
Check(crafted is { Id: 7, Inner: { Name: "Ala", Count: 2 } });

var (model, errors) = ArgsParser.Parse<Options>(["-v", "--count", "3", "zle"]);
Check(model is { Verbose: true, Count: 3, Name: "x" });
Check(errors is ["Unknown option: zle."]);

try { AssemblyValidator.Validate(Assembly.GetExecutingAssembly()); Check(false); }
catch (AggregateException e) { Check(e.InnerExceptions.Count == 1); }

var secret = new TargetType();
RfUnsafeDemo.SecretRef(secret) = "ok";
Check(secret.ToString() == "ok");

RfCreateDemo.Run();
RfGenericDemo.Run();
RfResourceDemo.Run();
RfDumpDemo.Dump(typeof(Outer));

var (passed, failed) = TestRunner.RunAssembly(Assembly.GetExecutingAssembly());
Check((passed, failed) == (3, 1));
Console.WriteLine("OK");

public class Inner { public string Name { get; set; } = ""; public int Count { get; set; } }
public class Outer { public int Id { get; set; } public Inner Inner { get; set; } = null!; }

public class Options : SharpOptions
{
    [Flag("verbose", 'v')] public bool Verbose { get; set; }
    [Option("count", 'c', Long = "count")] public int Count { get; set; }
    [Option("name", 'n', Default = "x")] public string Name { get; set; } = "";
}

public class BrokenOptions : SharpOptions
{
    [Flag("a", 'a')] public int NotBool { get; set; }
}

[TestClass]
public class SampleTests
{
    [TestMethod, DataRow(1, 1), DataRow(2, 3)]
    public void Equal(int a, int b) => Assert.AreEqual(a, b);

    [TestMethod, Priority(-1)]
    public void Throws() => Assert.ThrowsException<InvalidOperationException>(() => throw new InvalidOperationException());

    [TestMethod]
    public async Task Async() => await Task.Yield();
}
