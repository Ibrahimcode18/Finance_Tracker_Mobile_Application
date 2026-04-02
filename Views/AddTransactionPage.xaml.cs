using System;
using FinanceTrackerApp.ViewModels;

namespace FinanceTrackerApp.Views;

public partial class AddTransactionPage : ContentPage
{
    public AddTransactionPage(AddTransactionPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}