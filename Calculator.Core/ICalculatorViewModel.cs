using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Calculator.Core;

public interface ICalculatorViewModel : INotifyPropertyChanged
{
    string DisplayText { get; }
    double DisplaySize { get; }
    string Expression { get; }
    ObservableCollection<HistoryItem> History { get; }
    ObservableCollection<MemoryItem> Memory { get; }

    IRelayCommand<string> InputCommand { get; }
    IRelayCommand<HistoryItem> RecallHistoryCommand { get; }
    IRelayCommand ClearHistoryCommand { get; }
    IRelayCommand<MemoryItem> RecallMemoryCommand { get; }
    IRelayCommand<MemoryItem> MemoryAddCommand { get; }
    IRelayCommand<MemoryItem> MemorySubtractCommand { get; }
    IRelayCommand<MemoryItem> MemoryClearCommand { get; }
}
