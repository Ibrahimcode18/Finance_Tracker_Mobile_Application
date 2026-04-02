using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;

namespace FinanceTrackerApp.ViewModels;

public partial class TransactionsPageViewModel : ObservableObject
{
    private readonly List<Transaction> _allTransactions = new();

    [ObservableProperty]
    public partial ObservableCollection<Transaction> DisplayedTransactions { get; set; }

    [ObservableProperty]
    public partial string CurrentType { get; set; } = "All";

    [ObservableProperty]
    public partial ObservableCollection<string> FilterCategories { get; set; }

    [ObservableProperty]
    public partial string SelectedCategory { get; set; }

    public TransactionsPageViewModel()
    {
        DisplayedTransactions = new ObservableCollection<Transaction>();
        FilterCategories = new ObservableCollection<string>();

        // 1. Load some dummy data to test the page
        _allTransactions.Add(new Transaction { Title = "Grocery Store", TimestampText = "Today, 2:30 PM", Amount = 84.50m, IsIncome = false, Category = "Food" });
        _allTransactions.Add(new Transaction { Title = "Monthly Salary", TimestampText = "Today, 9:00 AM", Amount = 3200.00m, IsIncome = true, Category = "Salary" });
        _allTransactions.Add(new Transaction { Title = "Netflix", TimestampText = "Yesterday", Amount = 15.99m, IsIncome = false, Category = "Entertainment" });
        _allTransactions.Add(new Transaction { Title = "Uber Ride", TimestampText = "Mar 7", Amount = 12.40m, IsIncome = false, Category = "Transport" });

        // 2. Initialize the filters
        UpdateCategoryDropdown();
        ApplyFilters();
    }

    // --- BUTTON COMMANDS ---
    [RelayCommand]
    private void SetTypeFilter(string type)
    {
        CurrentType = type;
        UpdateCategoryDropdown();
        ApplyFilters();
    }

    [RelayCommand]
    private async Task GoToAddTransaction()
    {
        await Shell.Current.GoToAsync("AddTransactionPage");
    }

    [RelayCommand]
    private async Task EditTransaction(Transaction t)
    {
        await Application.Current.MainPage.DisplayAlert("Edit", $"Edit clicked for {t.Title}", "OK");
    }

    [RelayCommand]
    private async Task DeleteTransaction(Transaction t)
    {
        await Application.Current.MainPage.DisplayAlert("Delete", $"Delete clicked for {t.Title}", "OK");
    }

    // --- FILTER LOGIC ---
    // If the user selects a new category from the dropdown, re-filter the list!
    partial void OnSelectedCategoryChanged(string value)
    {
        if (string.IsNullOrEmpty(value)) return;
        ApplyFilters();
    }

    private void UpdateCategoryDropdown()
    {
        FilterCategories.Clear();
        FilterCategories.Add("All Categories");

        if (CurrentType == "All" || CurrentType == "Expense")
        {
            FilterCategories.Add("Food");
            FilterCategories.Add("Transport");
            FilterCategories.Add("Entertainment");
            FilterCategories.Add("Bills");
            FilterCategories.Add("Health");
        }
        
        if (CurrentType == "All" || CurrentType == "Income")
        {
            FilterCategories.Add("Salary");
            FilterCategories.Add("Allowance");
            FilterCategories.Add("Other");
        }

        SelectedCategory = "All Categories"; // Reset dropdown
    }

    private void ApplyFilters()
    {
        var filtered = _allTransactions.AsEnumerable();

        // 1. Filter by Type
        if (CurrentType == "Income") filtered = filtered.Where(t => t.IsIncome);
        if (CurrentType == "Expense") filtered = filtered.Where(t => !t.IsIncome);

        // 2. Filter by Category
        if (!string.IsNullOrEmpty(SelectedCategory) && SelectedCategory != "All Categories")
        {
            filtered = filtered.Where(t => t.Category == SelectedCategory);
        }

        // 3. Update the screen
        DisplayedTransactions.Clear();
        foreach (var t in filtered)
        {
            DisplayedTransactions.Add(t);
        }
    }
}
