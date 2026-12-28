namespace Calculator.Core;

public sealed class CalculationException(string message) : Exception(message);
