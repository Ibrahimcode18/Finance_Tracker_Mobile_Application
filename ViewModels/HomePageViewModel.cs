using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;

namespace FinanceTrackerApp.ViewModels;

public partial class HomePageViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Transaction> transactions;

    [ObservableProperty]
    private decimal totalBalance = 10000; // Sample balance
    public HomePageViewModel()
    {
        // Sample data for testing
        Transactions = new ObservableCollection<Transaction>
        {
            new Transaction { Title = "Salary", Category = "Income", Amount = 5000, IsIncome = true, Icon = "salary_icon.png" },
            new Transaction { Title = "Groceries", Category = "Expense", Amount = 150, IsIncome = false, Icon = "groceries_icon.png" },
            new Transaction { Title = "Electricity Bill", Category = "Expense", Amount = 75, IsIncome = false, Icon = "electricity_icon.png" }
        };
    }

    [RelayCommand]
    private void AddTransaction()
    {
        // Logic to add a new transaction (e.g., navigate to a new page or show a dialog)
        Console.WriteLine("Add Transaction button clicked!");
    }
}