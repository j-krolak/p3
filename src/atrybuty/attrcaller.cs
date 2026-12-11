// @desc Caller Info i CallerArgumentExpression: log błędu i Assert z treścią warunku
// @tags CallerMemberName CallerLineNumber CallerFilePath CallerArgumentExpression assert log nameof
using System.Runtime.CompilerServices;

static class AttrCallerDemo
{
    // @begin
    public static void Log(string message,
        [CallerMemberName] string member = "",
        [CallerFilePath] string file = "",
        [CallerLineNumber] int line = 0) =>
        Console.Error.WriteLine($"{message} ({member}, {file}:{line})");

    public static void Assert(bool condition,
        [CallerArgumentExpression(nameof(condition))] string? expression = null)
    {
        if (!condition) Console.Error.WriteLine($"Assertion failed: {expression}");
    }
    // @end
}
