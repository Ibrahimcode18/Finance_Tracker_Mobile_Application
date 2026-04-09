using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Interfaces;
using System.Collections.ObjectModel;

namespace FinanceTrackerApp.ViewModels;

public partial class ProfilePageViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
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

    public ProfilePageViewModel(IAuthService authService)
    {
        _authService = authService;
        Currencies.Add("USD");
        Currencies.Add("GBP");
        Currencies.Add("NGN");
        SelectedCurrency = "USD";

        LoadUserData();
    }

    [RelayCommand]
    private void LoadUserData()
    {
        Email = _authService.GetUserEmail();
        Fullname = _authService.GetUserFullName();
        Initials = _authService.GetUserInitials();
    }

    [RelayCommand]
    private async Task SignOut()
    {
        await Shell.Current.DisplayAlertAsync("Sign Out", "Do you want to leave?", "OK");
        await _authService.SignOutAsync();
        await Shell.Current.GoToAsync("//Login");
    }
}