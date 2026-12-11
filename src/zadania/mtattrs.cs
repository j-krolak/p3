// @desc MiniTest: komplet atrybutów testowych
// @tags MiniTest TestClass TestMethod BeforeEach AfterEach Priority DataRow Description
// @begin
[AttributeUsage(AttributeTargets.Class)]
public sealed class TestClassAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method)]
public sealed class TestMethodAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method)]
public sealed class BeforeEachAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method)]
public sealed class AfterEachAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method)]
public sealed class PriorityAttribute(int priority) : Attribute
{
    public int Priority { get; } = priority;
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class DataRowAttribute(params object?[] data) : Attribute
{
    public object?[] Data { get; } = data ?? [null];
    public string? Description { get; set; }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class DescriptionAttribute(string description) : Attribute
{
    public string Description { get; } = description;
}
// @end
