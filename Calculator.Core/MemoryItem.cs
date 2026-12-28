using CommunityToolkit.Mvvm.ComponentModel;

namespace Calculator.Core;

public sealed partial class MemoryItem(decimal initialValue) : ObservableObject
{
    public Guid Id { get; } = Guid.NewGuid();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Text))]
    private decimal value = initialValue;

    public string Text => DisplayConstants.Format(Value);
}
