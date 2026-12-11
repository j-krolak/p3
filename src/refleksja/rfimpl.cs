// @desc Czy typ implementuje interfejs generyczny (np. IParsable<>)
// @tags interface generic IParsable GetGenericTypeDefinition check
static class RfImplDemo
{
    // @begin
    public static bool Implements(Type type, Type openInterface) =>
        type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == openInterface);
    // @end
}
