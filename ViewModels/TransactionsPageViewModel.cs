using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;

namespace FinanceTrackerApp.ViewModels;

public partial class TransactionsPageViewModel : ObservableObject
{

    [ObservableProperty]
    public partial string CurrentType { get; set; } = "All";


    public TransactionsPageViewModel()
    {
    

    }


    [RelayCommand]
    private async Task GoToAddTransaction()
    {
        await Shell.Current.GoToAsync("AddTransactionPage");
    }



    // --- FILTER LOGIC ---
    // If the user selects a new category from the dropdown, re-filter the list!
    
}
