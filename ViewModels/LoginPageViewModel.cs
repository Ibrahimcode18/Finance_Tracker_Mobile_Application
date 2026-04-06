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
            await Shell.Current.DisplayAlertAsync("Error", "Please enter your email and password.", "OK");
            return;
        }
        IsLoading = true;

        try
        {
            var response = await _supabase.Auth.SignIn(Email, Password);
            if (response.User != null)
            {
                await Shell.Current.GoToAsync("//HomePage");
            }
        }
        catch (Exception ex) // AI was used to implement this catch block.
        {
            string cleanMessage = "An error occurred during login. Please try again.";
            try
            {
                using var jsonDoc = System.Text.Json.JsonDocument.Parse(ex.Message);
                if (jsonDoc.RootElement.TryGetProperty("msg", out var msgElement))
                {
                    cleanMessage = msgElement.GetString();
                }
            }
            catch
            {
                cleanMessage = ex.Message;
            }
            await Shell.Current.DisplayAlertAsync("Login Failed", cleanMessage, "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task Register()
    {
        // await Shell.Current.GoToAsync(nameof(Views.RegisterPage));
    }
}