using System.Globalization;

namespace Finterra.Desktop.Core;

public static class Format
{
    private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

    public static string Money(double value)
    {
        if (!double.IsFinite(value)) return "—";
        return Math.Round(value).ToString("N0", Ru) + " ₽";
    }

    public static string MoneyPerHour(double value)
    {
        if (!double.IsFinite(value)) return "—";
        return Math.Round(value).ToString("N0", Ru) + " ₽/ч";
    }

    public static string Hours(double value)
    {
        if (!double.IsFinite(value)) return "—";
        return value.ToString("N1", Ru) + " ч";
    }

    public static string Percent(double value, int digits = 0)
    {
        if (!double.IsFinite(value)) return "—";
        return (value * 100).ToString("N" + digits, Ru) + "%";
    }
}
