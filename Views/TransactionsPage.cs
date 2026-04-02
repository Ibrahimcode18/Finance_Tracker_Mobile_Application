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
}