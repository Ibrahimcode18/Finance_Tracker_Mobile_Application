using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;

namespace FinanceTrackerApp.ViewModels;

public partial class HomePageViewModel : ObservableObject
{
    [ObservableProperty]
    private string _userName = "Ade Molina";

    [ObservableProperty]
    private string _userInitials = "AM";

    [ObservableProperty]
    private decimal _totalBalance = 8420.50m;

    [ObservableProperty]
    private decimal _totalIncome = 3200.00m;

    [ObservableProperty]
    private decimal _totalExpenses = 779.50m;

    [ObservableProperty]
    private double _budgetUsageFraction = 0.65;

    // Transactions List
   [ObservableProperty]
    private ObservableCollection<Transaction> _recentTransactions;

    public HomePageViewModel()
    {
        RecentTransactions = new ObservableCollection<Transaction>
        {
            new Transaction { Title = "Grocery Store", TimestampText = "Today, 2:30 PM", Amount = -84.50m, IsIncome = false},
            new Transaction { Title = "Monthly Salary", TimestampText = "Today, 9:00 AM", Amount = 3200.00m, IsIncome = true},
            new Transaction { Title = "Netflix", TimestampText = "Yesterday", Amount = -15.99m, IsIncome = false}
        };
    }

    [RelayCommand]
    private void AddTransaction()
    {
        Console.WriteLine("Add Transaction button clicked!");
    }
    [RelayCommand]
    private void ViewBudget()
    {
        Console.WriteLine("View Budget button clicked!");
    }
}