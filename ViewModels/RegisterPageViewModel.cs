using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Interfaces;

namespace FinanceTrackerApp.ViewModels;

public partial class RegisterPageViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    public partial string FirstName {get; set;}
    
    [ObservableProperty]
    public partial string LastName {get; set;}

    [ObservableProperty]
    public partial string Email {get; set;}

    [ObservableProperty]
    public partial string Password {get; set;}

    [ObservableProperty]
    public partial bool IsLoading {get; set;}

    public RegisterPageViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task Register()
    {
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) ||
            string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Error", "Please fill out all fields to continue.", "OK");
            return;
        }

        IsLoading = true;

        try
        {
            await _authService.SignUpAsync(FirstName, LastName, Email, Password);
            await Shell.Current.GoToAsync("//HomePage");
        } 
        catch (Exception ex)
        {
            string cleanMessage = "An error occurred during registration.";
            try
            {
                using var jsonDoc = System.Text.Json.JsonDocument.Parse(ex.Message);
                if (jsonDoc.RootElement.TryGetProperty("msg", out var msgElement))
                {
                    cleanMessage = msgElement.GetString();
                }
            }
            catch { cleanMessage = ex.Message; }

            await Shell.Current.DisplayAlertAsync("Registration Failed", cleanMessage, "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task GoToLoginPage()
    {
        await Shell.Current.GoToAsync("//Login");
    }
}