using Calculator.Core;

namespace Calculator.UI;

public partial class CalculatorPage : ContentPage
{
    public CalculatorPage(ICalculatorViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
