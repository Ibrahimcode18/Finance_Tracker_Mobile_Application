using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace FinanceTrackerApp.ViewModels;

public partial class ProfilePageViewModel : ObservableObject
{
    private readonly Supabase.Client _supabase;
    [ObservableProperty]
    public partial string Initials {get; set;} = "??";
    [ObservableProperty]
    public partial string Fullname {get; set;} = "Loading...";
    [ObservableProperty]
    public partial string Email {get; set;} = "Loading...";
    [ObservableProperty]
    public partial bool IsNotifications {get; set;} = true;
    [ObservableProperty]
    public partial ObservableCollection<string> Currencies { get; set; } = new();

    [ObservableProperty]
    public partial string SelectedCurrency { get; set; }

    private bool _isDarkMode = true;

    public bool IsDarkMode
    {
        get => _isDarkMode;
        set
        {
            SetProperty(ref _isDarkMode, value);
            if (Application.Current != null)
            {
                Application.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
            }
        }
    }

    public ProfilePageViewModel(Supabase.Client supabase)
    {
        _supabase = supabase;
        Currencies.Add("USD");
        Currencies.Add("GBP");
        Currencies.Add("NGN");
        SelectedCurrency = "USD";

        LoadUserData();
    }

    [RelayCommand]
    private void LoadUserData()
    {
        try
        {
            var currentUser = _supabase.Auth.CurrentUser;
            if (currentUser == null) return;

            Email = currentUser.Email;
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
            Initials = $"{FirstName?[0]}{LastName?[0]}".ToUpper();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading user: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SignOut()
    {
        await Shell.Current.DisplayAlertAsync("Sign Out", "Do you want to leave?", "OK");
        await _supabase.Auth.SignOut();
        await Shell.Current.GoToAsync("//Login");
    }
}