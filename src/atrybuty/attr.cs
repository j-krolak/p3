// @desc Własny atrybut: AttributeUsage, parametr pozycyjny i nazwany
// @tags attribute AttributeUsage AllowMultiple Inherited targets custom
// @vars MyInfoAttribute
// @begin
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property,
    AllowMultiple = false, Inherited = false)]
public sealed class MyInfoAttribute(string name) : Attribute
{
    public string Name { get; } = name;
    public string? Description { get; set; }
}
// @end
