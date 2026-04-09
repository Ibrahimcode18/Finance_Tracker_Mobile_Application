using System;
using FinanceTrackerApp.ViewModels;

namespace FinanceTrackerApp.Views;

public partial class TransactionsPage : ContentPage
{
    public TransactionsPage(TransactionsPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = (TransactionsPageViewModel)BindingContext;
        viewModel.LoadTransactionsCommand.Execute(null);
    }
}