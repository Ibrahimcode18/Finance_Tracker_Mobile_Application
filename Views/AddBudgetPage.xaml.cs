using System;
using FinanceTrackerApp.ViewModels;

namespace FinanceTrackerApp.Views;

public partial class AddBudgetPage : ContentPage
{
    public AddBudgetPage(AddBudgetPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}