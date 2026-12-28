using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using static Calculator.Core.DisplayConstants;

namespace Calculator.Core;

public sealed partial class CalculatorViewModel : ObservableObject, ICalculatorViewModel
{
    private enum Stage { Entering, Waiting, Value, Result, Failed }

    private Stage stage;
    private decimal left;
    private string? operation;
    private string? lastOperation;
    private decimal lastRight;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplaySize))]
    private string displayText = Zero;

    public double DisplaySize => DisplayText.Length switch
    {
        <= 12 => 44,
        <= 18 => 30,
        <= 24 => 22,
        _ => 17
    };

    [ObservableProperty] private string expression = string.Empty;

    public ObservableCollection<HistoryItem> History { get; } = [];
    public ObservableCollection<MemoryItem> Memory { get; } = [];

    private decimal Current => decimal.Parse(DisplayText, Culture);
    private bool Ready() => stage != Stage.Failed;

    private bool CanInput(string? key) => key switch
    {
        null => false,
        "C" => true,
        "MC" or "MR" => Ready() && Memory.Count > 0,
        _ => Ready()
    };

    [RelayCommand(CanExecute = nameof(CanInput))]
    private void Input(string key)
    {
        if (!CanInput(key)) return;
        try
        {
            switch (key)
            {
                case "C": Reset(); break;
                case "CE": ClearEntry(); break;
                case "⌫": Backspace(); break;
                case Separator: Enter(key); break;
                case "+" or "−" or "×" or "÷": SelectOperation(key); break;
                case "=": Evaluate(); break;
                case "±" or "%" or "x²" or "√" or "1/x": ApplyFunction(key); break;
                case "MS": Store(Current); break;
                case "MR": RecallMemory(Memory[0]); break;
                case "MC": Memory.Clear(); InputCommand.NotifyCanExecuteChanged(); break;
                case "M+" or "M−":
                    if (Memory.Count == 0) Store(key == "M+" ? Current : -Current);
                    else AdjustMemory(Memory[0], key == "M+" ? "+" : "−");
                    break;
                default:
                    if (key.Length == 1 && char.IsAsciiDigit(key[0])) Enter(key);
                    break;
            }
        }
        catch (Exception ex) when (ex is CalculationException or OverflowException)
        {
            Fail();
        }
    }

    private void Enter(string key)
    {
        if (stage == Stage.Result) Reset();
        if (stage != Stage.Entering) DisplayText = Zero;
        stage = Stage.Entering;
        if (key == Separator)
        {
            if (!DisplayText.Contains(Separator)) DisplayText += Separator;
            return;
        }
        if (DisplayText.Count(char.IsAsciiDigit) >= MaxDigits) return;
        DisplayText = DisplayText switch
        {
            Zero => key,
            "-0" => "-" + key,
            _ => DisplayText + key
        };
    }

    private void ClearEntry()
    {
        if (stage == Stage.Result) Reset();
        DisplayText = Zero;
        stage = Stage.Entering;
    }

    private void Backspace()
    {
        if (stage != Stage.Entering) return;
        string shortened = DisplayText[..^1];
        DisplayText = shortened is "" or "-" ? Zero : shortened;
    }

    private void SelectOperation(string key)
    {
        if (operation != null && stage != Stage.Waiting)
            Evaluate();

        left = Current;
        operation = key;
        lastOperation = null;
        Expression = $"{Format(left)} {key}";
        stage = Stage.Waiting;
    }

    private void Evaluate()
    {
        string? symbol = operation ?? lastOperation;
        if (symbol == null) return;

        decimal a = operation == null ? Current : left;
        decimal b = operation == null ? lastRight : Current;
        decimal result = CalculatorEngine.Calculate(a, symbol, b);

        Expression = $"{Format(a)} {symbol} {Format(b)} =";
        DisplayText = Format(result);
        History.Insert(0, new HistoryItem(Expression, DisplayText));
        lastOperation = symbol;
        lastRight = b;
        operation = null;
        stage = Stage.Result;
    }

    private void ApplyFunction(string key)
    {
        if (key == "±" && stage == Stage.Entering)
        {
            DisplayText = DisplayText.StartsWith('-') ? DisplayText[1..] : "-" + DisplayText;
            return;
        }
        decimal value = stage == Stage.Waiting && key == "±" ? 0 : Current;
        decimal result = CalculatorEngine.Apply(key, value, left, operation);
        if (operation == null)
        {
            lastOperation = null;
            Expression = key switch
            {
                "√" => $"√({Format(value)})",
                "x²" => $"({Format(value)})²",
                "1/x" => $"1 ÷ ({Format(value)})",
                _ => string.Empty
            };
        }
        DisplayText = Format(result);
        stage = Stage.Value;
        if (key == "±" && value == 0)
        {
            DisplayText = "-0";
            stage = Stage.Entering;
        }
    }

    private void Reset()
    {
        left = lastRight = 0;
        operation = lastOperation = null;
        DisplayText = Zero;
        Expression = string.Empty;
        stage = Stage.Entering;
        RefreshCommands();
    }

    private void Fail()
    {
        DisplayText = Error;
        stage = Stage.Failed;
        RefreshCommands();
    }

    private void RefreshCommands()
    {
        InputCommand.NotifyCanExecuteChanged();
        RecallHistoryCommand.NotifyCanExecuteChanged();
        ClearHistoryCommand.NotifyCanExecuteChanged();
        RecallMemoryCommand.NotifyCanExecuteChanged();
        MemoryAddCommand.NotifyCanExecuteChanged();
        MemorySubtractCommand.NotifyCanExecuteChanged();
        MemoryClearCommand.NotifyCanExecuteChanged();
    }

    private void Recall(string text)
    {
        if (operation == null) Reset();
        DisplayText = text;
        stage = Stage.Value;
    }

    [RelayCommand(CanExecute = nameof(Ready))]
    private void RecallHistory(HistoryItem? item)
    {
        if (Ready() && item != null) Recall(item.Result);
    }

    [RelayCommand(CanExecute = nameof(Ready))]
    private void ClearHistory()
    {
        if (Ready()) History.Clear();
    }

    private void Store(decimal value)
    {
        Memory.Insert(0, new MemoryItem(value));
        FinishMemoryInput();
        InputCommand.NotifyCanExecuteChanged();
    }

    private void FinishMemoryInput()
    {
        if (stage == Stage.Entering) stage = Stage.Value;
    }

    [RelayCommand(CanExecute = nameof(Ready))]
    private void RecallMemory(MemoryItem? item)
    {
        if (Ready() && item != null) Recall(item.Text);
    }

    [RelayCommand(CanExecute = nameof(Ready))]
    private void MemoryAdd(MemoryItem? item) => AdjustMemory(item, "+");

    [RelayCommand(CanExecute = nameof(Ready))]
    private void MemorySubtract(MemoryItem? item) => AdjustMemory(item, "−");

    private void AdjustMemory(MemoryItem? item, string symbol)
    {
        if (!Ready() || item == null) return;
        try
        {
            item.Value = CalculatorEngine.Calculate(item.Value, symbol, Current);
            FinishMemoryInput();
        }
        catch (OverflowException)
        {
            Fail();
        }
    }

    [RelayCommand(CanExecute = nameof(Ready))]
    private void MemoryClear(MemoryItem? item)
    {
        if (!Ready() || item == null) return;
        Memory.Remove(item);
        InputCommand.NotifyCanExecuteChanged();
    }
}
