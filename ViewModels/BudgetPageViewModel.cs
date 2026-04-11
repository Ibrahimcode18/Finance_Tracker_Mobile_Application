using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;
using FinanceTrackerApp.Interfaces;

namespace FinanceTrackerApp.ViewModels;

// Class holding individual budget properties binded to Budget Views
public partial class BudgetViewDisplay : BaseViewModel
{
    public BudgetModel DatabaseBudgets {get; set;}

    [ObservableProperty] 
    public partial string Category { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SpendText))] 
    public partial decimal AmountLimit { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SpendText))]  
    public partial decimal AmountSpent { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PercentageText))]
    [NotifyPropertyChangedFor(nameof(StatusText))]  
    public partial double FractionSpent { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    [NotifyPropertyChangedFor(nameof(StatusBgColor))]
    [NotifyPropertyChangedFor(nameof(StatusTextColor))]
    public partial bool IsOverBudget { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusTextColor))]
    public partial string ProgressColor { get; set; }
    public string SpendText => $"${AmountSpent:F2} / ${AmountLimit:F2}";
    public string PercentageText => $"{(FractionSpent * 100):F2}%";
    public string StatusText => IsOverBudget ? "Over budget" : PercentageText;
    public string StatusBgColor => IsOverBudget ? "#B53F1414" : "#2D3748";
    public string StatusTextColor => IsOverBudget ? "#EF4444" : ProgressColor;
}

// ViewModel Class
public partial class BudgetPageViewModel : BaseViewModel
{
    private readonly IDatabaseService _database;
    [ObservableProperty] 
    public partial ObservableCollection<BudgetViewDisplay> Budgets { get; set; } = new();
    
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
    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    public BudgetPageViewModel(IDatabaseService database)
    {
        _database = database;
        CurrentMonthText = DateTime.Now.ToString("MMMM yyyy");
    }

    [RelayCommand]
    private async Task LoadBudgets()
    {
        IsLoading = true;
        try
        {
            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            
             // Check if new month's budgets have been created
            await _database.AddDefaultBudgetsAsync(currentMonth, currentYear);

            var allBudgets = await _database.GetBudgetsAsync();
            var thisMonthBudgets = allBudgets.Where(b => b.Month == currentMonth && 
                                                b.Year == currentYear).ToList();

            // Get all current month transactions
            var allTransactions = await _database.GetTransactionsAsync();
            var thisMonthExpenses = allTransactions
                                .Where(t => t.Date.Month == currentMonth && 
                                    t.Date.Year == currentYear && 
                                    !t.IsIncome).ToList();

            Budgets.Clear();
            decimal totalLimit = 0;
            decimal totalSpent = 0;

            // Sum up expenses per category and add all expenses and budget limits
            foreach (var budget in thisMonthBudgets)  
            {
                decimal spentOnCategory = thisMonthExpenses
                    .Where(e => e.Category == budget.Category)
                    .Sum(e => e.Amount);

                double fraction = budget.LimitAmount > 0 ? (double)(spentOnCategory / budget.LimitAmount) : 0;
                double progressFraction = fraction > 1.0 ? 1.0 : fraction;  

                string color = "#34D399";
                if (fraction >= 1.0) color = "#EF4444";
                else if (fraction >= 0.8) color = "#FBBF24";

                Budgets.Add(new BudgetViewDisplay 
                { 
                    DatabaseBudgets = budget,
                    Category = budget.Category, 
                    AmountLimit = budget.LimitAmount, 
                    AmountSpent = spentOnCategory, 
                    FractionSpent = progressFraction, 
                    IsOverBudget = fraction >= 1.0,
                    ProgressColor = color
                });

                totalLimit += budget.LimitAmount;
                totalSpent += spentOnCategory;
            }
            TotalBudget = totalLimit;
            TotalSpent = totalSpent;
            RemainingTotalBudget = TotalBudget - TotalSpent;

            // Check that total budget is more than zero to avoid dividing by 0
            TotalFractionSpent = TotalBudget > 0 ? Math.Min((double)(TotalSpent / TotalBudget), 1.0) : 0;
        } catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Error loading budgets: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }

        
    }

    [RelayCommand]
    private async Task EditBudgetLimit(BudgetViewDisplay tappedBudget) // AI was used to implement most of this part
    {
        string result = await Shell.Current.DisplayPromptAsync(
            "Update Budget", 
            $"Enter new limit for {tappedBudget.Category}:", 
            initialValue: tappedBudget.AmountLimit.ToString(), 
            keyboard: Keyboard.Numeric);

        if (!string.IsNullOrWhiteSpace(result) && decimal.TryParse(result, out decimal newLimit))
        {
            try
            {
                tappedBudget.DatabaseBudgets.LimitAmount = newLimit;
                await _database.UpdateBudgetAsync(tappedBudget.DatabaseBudgets);
    
                await LoadBudgets(); 
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", "Could not save budget limit.", "OK");
            }
        }
    }
}