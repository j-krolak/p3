// @desc UnsafeAccessor: dostęp do prywatnego pola bez refleksji (.NET 8+)
// @tags UnsafeAccessor private performance AOT
// @vars TargetType, _secret
using System.Runtime.CompilerServices;

class TargetType { private string _secret = ""; public override string ToString() => _secret; }

static class RfUnsafeDemo
{
    // @begin
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_secret")]
    public static extern ref string SecretRef(TargetType target);
    // @end
}
