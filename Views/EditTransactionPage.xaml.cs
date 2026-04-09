using FinanceTrackerApp.ViewModels;

namespace FinanceTrackerApp.Views;

public partial class EditTransactionPage : ContentPage
{
    public EditTransactionPage(EditTransactionPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}