using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace FinanceTrackerApp.ViewModels;

public partial class ProfilePageViewModel : ObservableObject
{
    private readonly Supabase.Client _supabase;
    [ObservableProperty]
    public partial string Initials {get; set;} = "AM";
    [ObservableProperty]
    public partial string Fullname {get; set;} = "Ade Molina";
    [ObservableProperty]
    public partial string Email {get; set;} = "ademolina@gmail.com";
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
    }

    [RelayCommand]
    private async Task SignOut()
    {
        await Shell.Current.DisplayAlertAsync("Sign Out", "Do you want to leave?", "OK");
        await _supabase.Auth.SignOut();
        await Shell.Current.GoToAsync("//Login");
    }
}