using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FinanceTrackerApp.ViewModels;

public partial class LoginPageViewModel : ObservableObject
{
    private readonly Supabase.Client _supabase;
    [ObservableProperty]
    public partial string Email { get; set; }

    [ObservableProperty]
    public partial string Password { get; set; }

    public LoginPageViewModel(Supabase.Client supabase)
    {
        _supabase = supabase;
    }

    [RelayCommand]
    private async Task Login()
    {

        await Shell.Current.GoToAsync(nameof(Views.HomePage));
    }
}