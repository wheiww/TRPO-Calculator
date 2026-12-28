using Calculator.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Calculator.UI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddTransient<ICalculatorViewModel, CalculatorViewModel>();
        builder.Services.AddTransient<CalculatorPage>();
        return builder.Build();
    }
}
