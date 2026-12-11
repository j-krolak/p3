// @desc MiniTest: AssertionException i klasa Assert
// @tags MiniTest Assert AreEqual AreNotEqual ThrowsException IsTrue Fail
// @begin
public class AssertionException(string message) : Exception(message);

public static class Assert
{
    public static void ThrowsException<TException>(Action action, string message = "") where TException : Exception
    {
        try { action(); }
        catch (TException) { return; }
        catch (Exception e)
        {
            Fail($"Oczekiwano wyjątku {typeof(TException).Name}, otrzymano {e.GetType().Name}. {message}");
        }
        Fail($"Oczekiwano wyjątku {typeof(TException).Name}, nie rzucono żadnego. {message}");
    }

    public static void AreEqual<T>(T? expected, T? actual, string message = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            Fail($"Oczekiwano: {expected}. Otrzymano: {actual}. {message}");
    }

    public static void AreNotEqual<T>(T? notExpected, T? actual, string message = "")
    {
        if (EqualityComparer<T>.Default.Equals(notExpected, actual))
            Fail($"Oczekiwano dowolnej wartości poza: {notExpected}. Otrzymano: {actual}. {message}");
    }

    public static void IsTrue(bool condition, string message = "")
    {
        if (!condition) Fail(message);
    }

    public static void IsFalse(bool condition, string message = "") => IsTrue(!condition, message);

    public static void Fail(string message = "") => throw new AssertionException(message);
}
// @end
