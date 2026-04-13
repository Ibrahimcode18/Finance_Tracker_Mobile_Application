using FinanceTrackerApp.Interfaces;
using Supabase.Gotrue;

namespace FinanceTrackerApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly Supabase.Client _supabase;

        public AuthService(Supabase.Client supabaseClient)
        {
            _supabase = supabaseClient;
        }

        public async Task SignInAsync(string email, string password)
        {
            await _supabase.Auth.SignIn(email, password);
        }

        public async Task SignUpAsync(string firstName, string lastName, string email, string password)
        {
            var signUpOptions = new SignUpOptions
            {
                Data = new Dictionary<string, object>
                {
                    { "first_name", firstName },
                    { "last_name", lastName }
                }
            };
            await _supabase.Auth.SignUp(email, password, signUpOptions);
            await _supabase.Auth.SignIn(email, password);   // This is added to immediately signin the user and get the session data.
        }

        public async Task SignOutAsync()
        {
            await _supabase.Auth.SignOut();
        }

        public string GetUserEmail()
        {
            return _supabase.Auth.CurrentUser?.Email ?? "Unknown Email";
        }

        public string GetUserFullName()
        {
            var user = _supabase.Auth.CurrentUser;
            if (user == null) return "Loading...";

            string fName = user.UserMetadata != null && user.UserMetadata.TryGetValue("first_name", out var fn) ? fn.ToString() : "Unknown";
            string lName = user.UserMetadata != null && user.UserMetadata.TryGetValue("last_name", out var ln) ? ln.ToString() : "User";

            return $"{fName} {lName}";
        }

        public string GetUserInitials()
        {
            var fullName = GetUserFullName();
            if (fullName == "Loading...") return "??";

            var parts = fullName.Split(' ');
            if (parts.Length >= 2)
            {
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            }
            return fullName.Length > 0 ? fullName[0].ToString().ToUpper() : "??";
        }
    }
}