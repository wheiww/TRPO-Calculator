using Calculator.Core;
using Xunit;

namespace Calculator.Tests;

public class InputTests
{
    private readonly CalculatorViewModel vm = new();

    private void Press(string keys)
    {
        foreach (var key in keys)
            vm.InputCommand.Execute(key.ToString());
    }

    [Fact]
    public void Digit_Five_DisplaysFive()
    {
        vm.InputCommand.Execute("5");

        Assert.Equal("5", vm.DisplayText);
    }

    [Theory]
    [InlineData("5+3=", "8")]
    [InlineData("4−9=", "-5")]
    [InlineData("12×3=", "36")]
    [InlineData("24÷6=", "4")]
    public void Input_BinaryOperation_DisplaysResult(string keys, string expected)
    {
        Press(keys);

        Assert.Equal(expected, vm.DisplayText);
    }

    [Fact]
    public void Sign_PositiveNumber_BecomesNegative()
    {
        Press("5±");

        Assert.Equal("-5", vm.DisplayText);
    }

    [Fact]
    public void Percent_AddTenPercent_IncreasesBase()
    {
        Press("200+10%=");

        Assert.Equal("220", vm.DisplayText);
    }

    [Fact]
    public void Equals_PressedTwice_RepeatsLastOperation()
    {
        Press("5+3==");

        Assert.Equal("11", vm.DisplayText);
    }
}
