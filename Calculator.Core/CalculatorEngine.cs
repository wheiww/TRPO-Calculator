namespace Calculator.Core;

public static class CalculatorEngine
{
    public static decimal Calculate(decimal left, string operation, decimal right) =>
        operation switch
        {
            "+" => left + right,
            "−" => left - right,
            "×" => left * right,
            "÷" when right == 0 => throw new CalculationException("Деление на ноль"),
            "÷" => left / right,
            _ => throw new CalculationException("Неизвестная операция")
        };

    public static decimal Apply(string key, decimal value, decimal left, string? operation) =>
        key switch
        {
            "±" => -value,
            "%" when operation is "+" or "−" => left * (value / 100),
            "%" when operation is "×" or "÷" => value / 100,
            "%" => 0,
            "x²" => value * value,
            "1/x" => Calculate(1, "÷", value),
            "√" when value < 0 => throw new CalculationException("Корень из отрицательного числа"),
            "√" => SquareRoot(value),
            _ => throw new CalculationException("Неизвестная функция")
        };

    private static decimal SquareRoot(decimal value)
    {
        if (value == 0) return 0;

        decimal root = (decimal)Math.Sqrt((double)value);
        return (root + value / root) / 2;
    }
}
