using System.Globalization;

namespace Calculator.Core;

public static class DisplayConstants
{
    public const string Zero = "0";
    public const string Error = "Error";
    public const string Separator = ",";
    public const int MaxDigits = 16;
    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    public static string Format(decimal number) =>
        number.ToString("0.############################", Culture);
}
