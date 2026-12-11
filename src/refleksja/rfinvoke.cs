// @desc Invoke z rozpakowaniem TargetInvocationException (i obsługą metod async)
// @tags invoke exception TargetInvocationException InnerException Task async
using System.Reflection;

static class RfInvokeDemo
{
    // @begin
    public static object? SafeInvoke(MethodInfo method, object? target, params object?[] args)
    {
        try
        {
            object? result = method.Invoke(target, args);
            if (result is Task task) task.GetAwaiter().GetResult();
            return result;
        }
        catch (TargetInvocationException e)
        {
            Console.WriteLine($"{e.InnerException!.GetType().Name}: {e.InnerException.Message}");
            return null;
        }
    }
    // @end
}
