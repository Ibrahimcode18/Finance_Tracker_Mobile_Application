using System;
using FinanceTrackerApp.ViewModels;

namespace FinanceTrackerApp.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfilePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}