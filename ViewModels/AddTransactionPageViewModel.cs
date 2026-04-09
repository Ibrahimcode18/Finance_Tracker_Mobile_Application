using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;
using FinanceTrackerApp.Interfaces;

namespace FinanceTrackerApp.ViewModels;

public partial class AddTransactionPageViewModel : BaseViewModel
{
    private readonly IDatabaseService _database;

    [ObservableProperty]
    public partial bool IsIncome { get; set; } = false; // Set Expense as default

    [ObservableProperty]
    public partial decimal Amount { get; set; }

    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DateTime TransactionDate { get; set; } = DateTime.Today;

    // Category dropdown
    [ObservableProperty]
    public partial ObservableCollection<string> Categories { get; set; }

    [ObservableProperty]
    public partial string SelectedCategory { get; set; }

    private readonly List<string> _expenseCategories = new() { "Food", "Transport", "Shopping", "Bills", "Health", "Entertainment", "Other" };
    private readonly List<string> _incomeCategories = new() { "Salary", "Allowance", "Other" };

    public AddTransactionPageViewModel(IDatabaseService database)
    {
        _database = database;
        Categories = new ObservableCollection<string>(_expenseCategories);
        SelectedCategory = Categories.FirstOrDefault();
    }

    partial void OnIsIncomeChanged(bool value)
    {
        Categories.Clear();
        var newCategories = value ? _incomeCategories : _expenseCategories;
        foreach (var cat in newCategories)
        {
            Categories.Add(cat);
        }
        SelectedCategory = Categories.FirstOrDefault(); 
    }

    [RelayCommand]
    private void SetAsExpense() => IsIncome = false;

    [RelayCommand]
    private void SetAsIncome() => IsIncome = true;

    [RelayCommand]
    private async Task SaveTransaction()
    {
        if (Amount <= 0)
        {
            await Shell.Current.DisplayAlertAsync("Error", "Please enter a valid amount.", "OK");
            return;
        }

        if (string.IsNullOrEmpty(SelectedCategory))
        {
            await Shell.Current.DisplayAlertAsync("Error", "Please select a category.", "OK");
            return;
        }

        try
        {
            var newTran = new TransactionModel
            {
                Amount = Amount,
                Category = SelectedCategory,
                Description = Description,
                IsIncome = IsIncome,
                Date = TransactionDate.ToUniversalTime()
            };

            await _database.AddTransactionAsync(newTran);
            await Shell.Current.DisplayAlertAsync("Success", "Transaction was added Successfully", "OK");
            await Shell.Current.GoToAsync(".."); 
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Save Failed", ex.Message, "OK");
        }
    }
}

