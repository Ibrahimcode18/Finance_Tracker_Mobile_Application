using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;
using FinanceTrackerApp.Interfaces;

namespace FinanceTrackerApp.ViewModels;

public partial class HomePageViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDatabaseService _database;

    [ObservableProperty]
    public partial string Fullname { get; set; }

    [ObservableProperty]
    public partial string UserInitials { get; set; }

    [ObservableProperty]
    public partial decimal TotalBalance { get; set; }

    [ObservableProperty]
    public partial decimal TotalIncome { get; set; }

    [ObservableProperty]
    public partial decimal TotalExpenses { get; set; }

    [ObservableProperty]
    public partial double BudgetUsageFraction { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<TransactionModel> RecentTransactions { get; set; } = new();

    public HomePageViewModel(IAuthService authService, IDatabaseService database)
    {
        _authService = authService;
        _database = database;
        LoadUserData();
    }
    
    private void LoadUserData()
    {
        Fullname = _authService.GetUserFullName();
        UserInitials = _authService.GetUserInitials();
    }

    [RelayCommand]
    private async Task LoadData()
    {
        try
        {
            // Ensure current month budgets exist
            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            await _database.AddDefaultBudgetsAsync(currentMonth, currentYear);

            // Load all transactions and budgets
            var allTransactions = await _database.GetTransactionsAsync() ?? new List<TransactionModel>();
            var allBudgets = await _database.GetBudgetsAsync() ?? new List<BudgetModel>();

            // Calculate total income, expenses, and balance
            decimal allTimeIncome = allTransactions.Where(t => t.IsIncome).Sum(t => t.Amount);
            decimal allTimeExpenses = allTransactions.Where(t => !t.IsIncome).Sum(t => t.Amount);
            TotalBalance = allTimeIncome - allTimeExpenses;

            // Sum up transactions for the current month for the budget card display
            var thisMonthTransactions = allTransactions.Where(t => t.Date.Month == currentMonth && t.Date.Year == currentYear).ToList();
            TotalIncome = thisMonthTransactions.Where(t => t.IsIncome).Sum(t => t.Amount);
            TotalExpenses = thisMonthTransactions.Where(t => !t.IsIncome).Sum(t => t.Amount);

            // Calculate budget usage fraction for the current month
            var thisMonthBudgets = allBudgets.Where(b => b.Month == currentMonth && b.Year == currentYear).ToList();
            decimal totalBudgetLimit = thisMonthBudgets.Sum(b => b.LimitAmount);
            
            if (totalBudgetLimit > 0)
            {
                BudgetUsageFraction = Math.Min((double)(TotalExpenses / totalBudgetLimit), 1.0);
            }
            else
            {
                BudgetUsageFraction = 0;
            }

            var latest = allTransactions.OrderByDescending(t => t.Date).Take(4).ToList();
            RecentTransactions ??= new ObservableCollection<TransactionModel>();
            RecentTransactions.Clear();
            foreach (var tran in latest)
            {
                if (string.IsNullOrWhiteSpace(tran.Description)) tran.Description = tran.Category;
                RecentTransactions.Add(tran);
            }
        }   catch (Exception ex)
        {
            Console.WriteLine($"Home Page Error: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task AddTransaction()
    {
        await Shell.Current.GoToAsync("AddTransactionPage");
    }
    
    [RelayCommand]
    private async Task ViewBudgets()
    {
        await Shell.Current.GoToAsync("//BudgetPage");
    }
}