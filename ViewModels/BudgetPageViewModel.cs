using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FinanceTrackerApp.ViewModels;

public partial class BudgetViewDisplay : ObservableObject
{
    [ObservableProperty] 
    public partial string Category { get; set; }
    [ObservableProperty] 
    public partial decimal AmountLimit { get; set; }
    [ObservableProperty] 
    public partial decimal AmountSpent { get; set; }
    [ObservableProperty] 
    public partial double FractionSpent { get; set; } // 0.0 to 1.0 for the progress bar
    [ObservableProperty] 
    public partial bool IsOverBudget { get; set; }
    [ObservableProperty] 
    public partial string ProgressColor { get; set; }
    public string SpendText => $"${AmountSpent:F2} / ${AmountLimit:F2}";
    public string PercentageText => $"{(FractionSpent * 100):F2}%";
}

public partial class BudgetPageViewModel : ObservableObject
{
    [ObservableProperty] public partial ObservableCollection<BudgetViewDisplay> Budgets { get; set; } = new();
    
    [ObservableProperty] 
    public partial decimal TotalSpent { get; set; }
    [ObservableProperty] 
    public partial decimal TotalBudget { get; set; }
    [ObservableProperty] 
    public partial double TotalFractionSpent { get; set; }
    [ObservableProperty] 
    public partial decimal RemainingTotalBudget { get; set; }
    [ObservableProperty] 
    public partial string CurrentMonthText { get; set; }

    public BudgetPageViewModel()
    {
        CurrentMonthText = DateTime.Now.ToString("MMMM yyyy");
        LoadDummyData();
    }

    private void LoadDummyData()
    {
        Budgets.Add(new BudgetViewDisplay { Category = "Food", AmountLimit = 400, AmountSpent = 320, ProgressColor = "#34D399", FractionSpent = 0.8, IsOverBudget = false });
        Budgets.Add(new BudgetViewDisplay { Category = "Transport", AmountLimit = 150, AmountSpent = 85, ProgressColor = "#3B82F6", FractionSpent = 0.57, IsOverBudget = false });
        Budgets.Add(new BudgetViewDisplay { Category = "Shopping", AmountLimit = 200, AmountSpent = 210, ProgressColor = "#EF4444", FractionSpent = 1.0, IsOverBudget = true });
        Budgets.Add(new BudgetViewDisplay { Category = "Bills", AmountLimit = 300, AmountSpent = 180, ProgressColor = "#FBBF24", FractionSpent = 0.6, IsOverBudget = false });

        TotalBudget = 1050;
        TotalSpent = 795;
        RemainingTotalBudget = TotalBudget - TotalSpent;
        TotalFractionSpent = (double)(TotalSpent / TotalBudget);
    }

    [RelayCommand]
    private async Task AddBudgetCategory()
    {
        await Shell.Current.DisplayAlert("Add Budget", "This will open the Add Budget form!", "OK");
    }
}