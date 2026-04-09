using System.Runtime.CompilerServices;

namespace FinanceTrackerApp.Interfaces
{
    public interface IAuthService
    {
    Task SignInAsync(string email, string password);
    Task SignUpAsync(string firstName, string lastName, string email, string password);
    Task SignOutAsync();

    string GetUserEmail();
    string GetUserFullName();
    string GetUserInitials();
    }
}