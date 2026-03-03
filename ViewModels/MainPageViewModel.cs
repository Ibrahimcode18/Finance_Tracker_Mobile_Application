using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FinanceTrackerApp.ViewModels;
public partial class MainPageViewModel : ObservableObject
{
    [ObservableProperty]
    private int clickCount = 0;

    [ObservableProperty]
    private string buttonText = "Click me";

    [RelayCommand]
    private void Increment()
    {
        ClickCount++;
        ButtonText = $"Clicked {ClickCount} time{(ClickCount == 1 ? "" : "s")}";
    }
}