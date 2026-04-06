using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTrackerApp.Models;

namespace FinanceTrackerApp.ViewModels;

public partial class RegisterPageViewModel : ObservableObject
{
    private readonly Supabase.Client _supabase;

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

    public RegisterPageViewModel(Supabase.Client supabase)
    {
        _supabase = supabase;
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
            var session = await _supabase.Auth.SignUp(Email, Password);
            if (session?.User != null)
            {
                var newUser = new UserModel
                {
                    Id = session.User.Id,
                    FirstName = this.FirstName,
                    LastName = this.LastName
                };

                await _supabase.From<UserModel>().Insert(newUser);
                
                await Shell.Current.GoToAsync("//HomePage");
            }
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