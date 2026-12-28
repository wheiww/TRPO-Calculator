using Calculator.Core;
using Xunit;

namespace Calculator.Tests;

public class StateTests
{
    private readonly CalculatorViewModel vm = new();

    private void Press(params string[] keys)
    {
        foreach (var key in keys)
            vm.InputCommand.Execute(key);
    }

    [Theory]
    [InlineData("0005", "5")]
    [InlineData("1,2,3", "1,23")]
    [InlineData(",5+,2=", "0,7")]
    [InlineData("1÷4=", "0,25")]
    [InlineData("2+3×4=", "20")]
    [InlineData("9+−4=", "5")]
    [InlineData("5+=", "10")]
    [InlineData("5+3=7", "7")]
    [InlineData("5+3=7=", "7")]
    [InlineData("5+3=×2=", "16")]
    [InlineData("2×3===", "54")]
    [InlineData("12⌫", "1")]
    [InlineData("7±⌫", "0")]
    [InlineData("3±±", "3")]
    [InlineData("3,±5", "-3,5")]
    [InlineData("9+2±=", "7")]
    [InlineData("200−10%=", "180")]
    [InlineData("200×10%=", "20")]
    [InlineData("200÷10%=", "2000")]
    [InlineData("200+10%==", "240")]
    [InlineData("9√", "3")]
    [InlineData("2+9√=", "5")]
    [InlineData("1±√", "Error")]
    [InlineData("5÷0=", "Error")]
    [InlineData("5÷0=C2+3=", "5")]
    [InlineData("12345678901234567", "1234567890123456")]
    public void Input_KeySequence_ShowsExpectedValue(string keys, string expected)
    {
        Press(keys.Select(c => c.ToString()).ToArray());

        Assert.Equal(expected, vm.DisplayText);
    }

    [Fact]
    public void ClearEntry_PendingAddition_KeepsLeftOperand()
    {
        Press("8", "+", "4", "CE", "3", "=");

        Assert.Equal("11", vm.DisplayText);
    }

    [Fact]
    public void Reciprocal_NonzeroValue_ReturnsFraction()
    {
        Press("4", "1/x");

        Assert.Equal("0,25", vm.DisplayText);
    }

    [Fact]
    public void Square_NumberTooLarge_DisplaysError()
    {
        Press("9", "x²", "x²", "x²", "x²", "x²");

        Assert.Equal("Error", vm.DisplayText);
    }

    [Fact]
    public void Divide_ZeroDivisor_ThrowsCalculationException()
    {
        Assert.Throws<CalculationException>(() => CalculatorEngine.Calculate(5, "÷", 0));
    }

    [Fact]
    public void CanExecute_AfterError_OnlyClearIsAvailable()
    {
        Press("5", "÷", "0", "=");

        Assert.True(vm.InputCommand.CanExecute("C"));
        Assert.False(vm.InputCommand.CanExecute("+"));
        Assert.False(vm.InputCommand.CanExecute("5"));
        Assert.False(vm.MemoryAddCommand.CanExecute(null));
    }

    [Fact]
    public void CanExecuteChanged_ErrorAndReset_RaisesTwoEvents()
    {
        var states = new List<bool>();
        vm.InputCommand.CanExecuteChanged += (_, _) => states.Add(vm.InputCommand.CanExecute("5"));

        Press("5", "÷", "0", "=", "C");

        Assert.Equal(new[] { false, true }, states);
    }

    [Fact]
    public void Execute_DuringError_IgnoresDigits()
    {
        Press("0", "1/x", "7");

        Assert.Equal("Error", vm.DisplayText);
    }

    [Fact]
    public void PropertyChanged_DigitInput_ReportsDisplayText()
    {
        var names = new List<string?>();
        vm.PropertyChanged += (_, e) => names.Add(e.PropertyName);

        Press("5");

        Assert.Contains(nameof(vm.DisplayText), names);
    }

    [Fact]
    public void History_TwoResults_NewestExpressionComesFirst()
    {
        Press("5", "+", "3", "=", "=");

        Assert.Equal("8 + 3 =", vm.History[0].Expression);
    }

    [Fact]
    public void History_DivisionByZero_DoesNotSaveError()
    {
        Press("1", "÷", "0", "=");

        Assert.Empty(vm.History);
    }

    [Fact]
    public void RecallHistory_AfterReset_ShowsSavedResult()
    {
        Press("1", "0", "+", "2", "0", "=", "C");

        vm.RecallHistoryCommand.Execute(vm.History[0]);

        Assert.Equal("30", vm.DisplayText);
    }

    [Fact]
    public void ClearHistory_AfterCalculation_RemovesAllEntries()
    {
        Press("1", "+", "2", "=", "=");

        vm.ClearHistoryCommand.Execute(null);

        Assert.Empty(vm.History);
    }

    [Fact]
    public void MemoryAdd_EmptyMemory_StoresDisplayValue()
    {
        Press("1", "0", "+", "2", "0", "=", "M+");

        Assert.Equal(30m, Assert.Single(vm.Memory).Value);
    }

    [Fact]
    public void MemoryAdd_EqualValues_ChangesOnlySelectedItem()
    {
        Press("5", "MS", "MS", "2");

        vm.MemoryAddCommand.Execute(vm.Memory[1]);

        Assert.Equal(new decimal[] { 5, 7 }, vm.Memory.Select(item => item.Value));
    }

    [Fact]
    public void MemoryClear_EqualValues_RemovesSelectedObject()
    {
        Press("5", "MS", "MS");
        var first = vm.Memory[0];

        vm.MemoryClearCommand.Execute(vm.Memory[1]);

        Assert.Same(first, Assert.Single(vm.Memory));
    }

    [Fact]
    public void MemorySubtract_SavedValue_NotifiesTextBinding()
    {
        Press("9", "MS", "2");
        var item = vm.Memory[0];
        string? text = null;
        item.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(item.Text)) text = item.Text; };

        vm.MemorySubtractCommand.Execute(item);

        Assert.Equal("7", text);
    }

    [Fact]
    public void RecallMemory_PendingAddition_UsesSavedOperand()
    {
        Press("5", "MS", "C", "3", "+", "MR", "=");

        Assert.Equal("8", vm.DisplayText);
    }

    [Fact]
    public void MemoryClear_AllItems_DisablesRecall()
    {
        Press("5", "MS", "MS", "MC");

        Assert.False(vm.InputCommand.CanExecute("MR"));
    }

    [Fact]
    public void RecallMemory_OlderItem_ReturnsItsValue()
    {
        Press("5", "MS", "9", "MS");

        vm.RecallMemoryCommand.Execute(vm.Memory[1]);

        Assert.Equal("5", vm.DisplayText);
    }
}
