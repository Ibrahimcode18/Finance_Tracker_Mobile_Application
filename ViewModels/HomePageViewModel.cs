using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;

namespace FinanceTrackerApp.ViewModels;

public partial class HomePageViewModel : ObservableObject
{
    private readonly Supabase.Client _supabase;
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
    public partial ObservableCollection<Transaction> RecentTransactions { get; set; }

    public HomePageViewModel(Supabase.Client supabase)
    {
        _supabase = supabase;
        TotalBalance = 8420.50m;
        TotalIncome = 3200.00m;
        TotalExpenses = 779.50m;
        BudgetUsageFraction = 0.65;
        
        RecentTransactions = new ObservableCollection<Transaction>
        {
            new Transaction { Title = "Grocery Store", TimestampText = "Today, 2:30 PM", Amount = 84.50m, IsIncome = false},
            new Transaction { Title = "Monthly Salary", TimestampText = "Today, 9:00 AM", Amount = 3200.00m, IsIncome = true},
            new Transaction { Title = "Netflix", TimestampText = "Yesterday", Amount = 15.99m, IsIncome = false}
        };
        LoadUserData();
    }
    
    private void LoadUserData()
    {
        try
        {
            var currentUser = _supabase.Auth.CurrentUser;
            if (currentUser == null) return;

            string FirstName = "Unknown";
            string LastName = "User";

            if (currentUser.UserMetadata != null)
            {
                if (currentUser.UserMetadata.TryGetValue("first_name", out var rawFirstName))
                    FirstName = rawFirstName.ToString();
                    
                if (currentUser.UserMetadata.TryGetValue("last_name", out var rawLastName))
                    LastName = rawLastName.ToString();
            }

            Fullname = $"{FirstName} {LastName}";
            UserInitials = $"{FirstName?[0]}{LastName?[0]}".ToUpper();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading user: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task AddTransaction()
    {
        await Shell.Current.GoToAsync(nameof(Views.AddTransactionPage));
    }
    
    [RelayCommand]
    private async Task AddBudget()
    {
        await Shell.Current.GoToAsync(nameof(Views.AddBudgetPage));
    }
}