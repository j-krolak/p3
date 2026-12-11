// @desc Tłumaczenia z plików .resx przez ResourceManager i CurrentUICulture
// @tags resx localization culture ResourceManager satellite
// @vars MyApp
using System.Globalization;
using System.Resources;

static class RfResxDemo
{
    public static void Run()
    {
        // @begin
        Thread.CurrentThread.CurrentUICulture = new CultureInfo("pl");
        var resources = new ResourceManager("MyApp.Resources", typeof(Program).Assembly);
        Func<string, string?> text = key => resources.GetString(key);
        // @end
        _ = text;
    }
}
