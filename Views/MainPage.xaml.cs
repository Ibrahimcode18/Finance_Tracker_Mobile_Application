using FinanceTrackerApp.ViewModels; // Match your namespace

namespace FinanceTrackerApp.Views; 

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainPageViewModel(); // This links the UI to your logic!
    }
}