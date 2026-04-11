using System;
using FinanceTrackerApp.ViewModels;

namespace FinanceTrackerApp.Views;

public partial class BudgetPage : ContentPage
{
    public BudgetPage(BudgetPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = (BudgetPageViewModel)BindingContext;
        viewModel.LoadBudgetsCommand.Execute(null);
    }
}