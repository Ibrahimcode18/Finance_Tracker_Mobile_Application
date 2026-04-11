using FinanceTrackerApp.ViewModels;

namespace FinanceTrackerApp.Views;

public partial class HomePage : ContentPage
{
    public HomePage(HomePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = (HomePageViewModel)BindingContext;
        viewModel.LoadDataCommand.Execute(null);
    }
}