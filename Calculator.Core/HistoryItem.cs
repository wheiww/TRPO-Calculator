namespace Calculator.Core;

public sealed class HistoryItem(string expression, string result)
{
    public string Expression { get; } = expression;
    public string Result { get; } = result;
}
