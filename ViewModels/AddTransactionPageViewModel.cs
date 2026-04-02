using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FinanceTrackerApp.ViewModels;

public partial class AddTransactionPageViewModel : ObservableObject
{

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

    public AddTransactionPageViewModel()
    {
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

    // Toggle buttons for Expense/Income
    [RelayCommand]
    private void SetAsExpense() => IsIncome = false;

    [RelayCommand]
    private void SetAsIncome() => IsIncome = true;

    // Save transaction (for now, just show an alert)
    [RelayCommand]
    private async Task SaveTransaction()
    {
        if (Amount <= 0)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Please enter a valid amount.", "OK");
            return;
        }

        if (string.IsNullOrEmpty(SelectedCategory))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Please select a category.", "OK");
            return;
        }

        string type = IsIncome ? "Income" : "Expense";
        await Application.Current.MainPage.DisplayAlert("Success", $"Saved {type}: {SelectedCategory} - ${Amount}", "OK");

        // Navigate back to HomePage after saving
        await Shell.Current.GoToAsync(".."); 
    }
}

