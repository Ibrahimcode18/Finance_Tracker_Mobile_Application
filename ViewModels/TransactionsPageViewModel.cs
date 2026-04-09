using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;
using FinanceTrackerApp.Interfaces;

namespace FinanceTrackerApp.ViewModels;

public partial class TransactionsPageViewModel : BaseViewModel
{
    private readonly IDatabaseService _database;
    private List<TransactionModel> _allTransactions = new();

    [ObservableProperty]
    public partial ObservableCollection<TransactionModel> DisplayedTransactions { get; set; } = new();

    [ObservableProperty]
    public partial string CurrentType { get; set; } = "All";

    [ObservableProperty]
    public partial ObservableCollection<string> FilterCategories { get; set; } = new();

    [ObservableProperty]
    public partial string SelectedCategory { get; set; }

    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    public TransactionsPageViewModel(IDatabaseService database)
    {
        _database = database;
        UpdateCategoryDropdown();
    }

    [RelayCommand]
    private async Task LoadTransactions()
    {   IsLoading = true;
        try
        {
            var transactions = await _database.GetTransactionsAsync();
            foreach(var tran in transactions)
            {
                if (string.IsNullOrWhiteSpace(tran.Description))
                    tran.Description = tran.Category;
            }
            _allTransactions = transactions.OrderByDescending(t => t.Date).ToList();
            ApplyFilters();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        } finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task GoToEditTransaction(TransactionModel tran)
    {
        var navigationParameter = new Dictionary<string, object>
        {
            { "Transaction", tran }
        };

        await Shell.Current.GoToAsync("EditTransactionPage", navigationParameter);
    }

    [RelayCommand]
    private async Task DeleteTransaction(TransactionModel tran)
    {
        bool confirm = await Shell.Current.DisplayAlertAsync("Delete", $"Do you want to delete {tran.Description}?", "Yes", "No");
        if (!confirm) return;

        try
        {
            await _database.DeleteTransactionAsync(tran);
            _allTransactions.Remove(tran);
            ApplyFilters();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }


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

        SelectedCategory = "All Categories";
    }

    private void ApplyFilters()
    {
        var filtered = _allTransactions.AsEnumerable();

        if (CurrentType == "Income") filtered = filtered.Where(tran => tran.IsIncome);
        if (CurrentType == "Expense") filtered = filtered.Where(t => !t.IsIncome);

        if (!string.IsNullOrEmpty(SelectedCategory) && SelectedCategory != "All Categories")
        {
            filtered = filtered.Where(tran => tran.Category == SelectedCategory);
        }

        DisplayedTransactions.Clear();
        foreach (var tran in filtered)
        {
            DisplayedTransactions.Add(tran);
        }
    }
}
