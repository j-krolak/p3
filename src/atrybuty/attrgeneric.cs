// @desc Generyczny atrybut walidatora (C# 11) i jego użycie przez refleksję
// @tags generic attribute validator IValidator C#11
// @vars ValidatorAttribute, IValidator
using System.Reflection;

// @begin
public interface IValidator { bool IsValid(object? value); }

public abstract class ValidatorBaseAttribute : Attribute
{
    public abstract IValidator Create();
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class ValidatorAttribute<T> : ValidatorBaseAttribute where T : IValidator, new()
{
    public override IValidator Create() => new T();
}

public static class Validation
{
    public static IEnumerable<string> InvalidProperties(object obj) =>
        from prop in obj.GetType().GetProperties()
        let attr = prop.GetCustomAttribute<ValidatorBaseAttribute>()
        where attr is not null && !attr.Create().IsValid(prop.GetValue(obj))
        select prop.Name;
}
// @end
