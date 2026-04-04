using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace FinanceTrackerApp.ViewModels;

public partial class AddBudgetPageViewModel : ObservableObject
{
    [ObservableProperty] 
    public partial ObservableCollection<string> Categories { get; set; } = new();

    [ObservableProperty] 
    public partial string SelectedCategory { get; set; }

    [ObservableProperty] 
    public partial string AmountLimit { get; set; }

    public AddBudgetPageViewModel()
    {
        Categories.Add("Food");
        Categories.Add("Transport");
        Categories.Add("Shopping");
        Categories.Add("Bills");
        Categories.Add("Health");
        Categories.Add("Entertainment");
        Categories.Add("Other");

        // Select the first one by default so it's not blank
        SelectedCategory = Categories.FirstOrDefault();
    }

    [RelayCommand]
    private async Task SaveBudget()
    {
        // Basic validation
        if (string.IsNullOrWhiteSpace(AmountLimit))
        {
            await Shell.Current.DisplayAlert("Error", "Please enter a budget limit.", "OK");
            return;
        }

        // Save this data to SQLite!

        await Shell.Current.GoToAsync("..");
    }
}
