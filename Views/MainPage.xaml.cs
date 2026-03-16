using FinanceTrackerApp.ViewModels; // Match your namespace

namespace FinanceTrackerApp.Views; 

public partial class MainPage : ContentPage
{
    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel; // This links the UI to your logic!
    }
}