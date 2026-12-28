namespace Calculator.UI;

public sealed class App(CalculatorPage page) : Application
{
    protected override Window CreateWindow(IActivationState? activationState) =>
        new(page)
        {
            Title = "Калькулятор",
            Width = 830,
            Height = 620,
            MinimumWidth = 720,
            MinimumHeight = 540
        };
}
