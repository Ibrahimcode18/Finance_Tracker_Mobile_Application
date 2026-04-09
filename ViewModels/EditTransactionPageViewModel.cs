using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;
using FinanceTrackerApp.Interfaces;

namespace FinanceTrackerApp.ViewModels;

[QueryProperty(nameof(TransactionToEdit), "Transaction")] 
public partial class EditTransactionPageViewModel : BaseViewModel
{
    private readonly IDatabaseService _database;
    private TransactionModel _transactionToEdit;

    [ObservableProperty] 
    public partial decimal Amount { get; set; }

    [ObservableProperty] 
    public partial string Description { get; set; }

    [ObservableProperty] 
    public partial DateTime TransactionDate { get; set; }

    [ObservableProperty] 
    public partial string SelectedCategory { get; set; }

    [ObservableProperty] 
    public partial ObservableCollection<string> Categories { get; set; } = new();

    [ObservableProperty]
    public partial bool IsLoading {get; set;}
    
    public TransactionModel TransactionToEdit
    {
        get => _transactionToEdit;
        set
        {
            _transactionToEdit = value;
            if (_transactionToEdit != null)
            {
                Amount = _transactionToEdit.Amount;
                Description = _transactionToEdit.Description;
                TransactionDate = _transactionToEdit.Date.ToLocalTime();
                LoadCategories(_transactionToEdit.IsIncome);
                SelectedCategory = _transactionToEdit.Category;
            }
        }
    }

    public EditTransactionPageViewModel(IDatabaseService database)
    {
        _database = database;
    }

    private void LoadCategories(bool isIncome)  
    {
        Categories.Clear();
        var cats = isIncome     // AI was used to fully implement this condition check
            ? new List<string> { "Salary", "Allowance", "Other" }
            : new List<string> { "Food", "Transport", "Shopping", "Bills", "Health", "Entertainment", "Other" };

        foreach (var c in cats) Categories.Add(c);
    }

    [RelayCommand]
    private async Task UpdateTransaction()
    {
        if (Amount <= 0 || string.IsNullOrEmpty(SelectedCategory))
        {
            await Shell.Current.DisplayAlert("Error", "Please enter a valid amount and category.", "OK");
            return;
        }

        IsLoading = true;
        try
        {
            TransactionToEdit.Amount = Amount;
            TransactionToEdit.Description = Description;
            TransactionToEdit.Category = SelectedCategory;
            TransactionToEdit.Date = TransactionDate.ToUniversalTime();

            await _database.UpdateTransactionAsync(TransactionToEdit);
            await Shell.Current.DisplayAlertAsync("Successful", "Transaction Successfully Updated", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Update Failed", ex.Message, "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }
}