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
    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    public LoginPageViewModel(Supabase.Client supabase)
    {
        _supabase = supabase;
    }

    [RelayCommand]
    private async Task Login()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlert("Error", "Please enter your email and password.", "OK");
            return;
        }
        IsLoading = true;

        try
        {
            var response = await _supabase.Auth.SignInWithPassword(Email, Password);
            if (response.User != null)
            {
                await Shell.Current.GoToAsync(nameof(Views.HomePage));
            }
            else
            {
                await Shell.Current.DisplayAlert("Login Failed", "Invalid email or password.", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task Register()
    {
        // await Shell.Current.GoToAsync(nameof(Views.RegisterPage));
    }
}