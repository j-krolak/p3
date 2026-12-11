// @desc SharpArgs: atrybuty Flag i Option
// @tags SharpArgs Flag Option attribute command line
// @begin
[AttributeUsage(AttributeTargets.Property)]
public sealed class FlagAttribute(string id, char @short) : Attribute
{
    public string Id { get; } = id;
    public char Short { get; } = @short;
    public string? Long { get; set; }
    public string? Help { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class OptionAttribute(string id, char @short) : Attribute
{
    public string Id { get; } = id;
    public char Short { get; } = @short;
    public string? Long { get; set; }
    public string? Default { get; set; }
    public bool Required { get; set; } = true;
    public string? Help { get; set; }
}
// @end
