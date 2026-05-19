# FT FINANCE TRACKER MOBILE APPLICATION

A cross-platform .NET MAUI personal finance tracker with Supabase-backed authentication and data storage.

---

## 🚀 Project Overview & Motivation

`FinanceTrackerApp` is built with .NET MAUI and designed to run on Android

It provides authenticated user access, transaction management, monthly budgets, and profile information from a unified mobile/desktop UI.

---
## MOTIVATION
University life is very busy, often leaving students with little time to manage their finances. Between classes and studying, students often choose quick, easy meals like fast food. Although these meals seem cheap at the time, these small daily costs add up to a big financial problem over time. In addition to daily food expenses, students also have to manage regular bills such as rent, electricity, transport and water. Trying to keep track of all these without a clear plan often causes overspending and financial worries.

To help with this problem, this mobile application **(FT)** was created as a primary finance management tool designed to fit students' lifestyles. The main goal of the app is to help students manage their money better, develop good saving habits, and spend wiser.

The application is designed to be very flexible and easy to use. It allows users to set their own personalised monthly budgets and track where every penny goes. Knowing that people make mistakes, the app gives users full control to easily add, edit, or delete their transactions. Also, the app uses simple sorting options and colour-coded visuals. This ensures that users are instantly aware of their ongoing transactions and current financial standing at just a glance, making financial management a seamless part of their daily routine.


---

## ✨ Key Features

- **User authentication**
  - Email/password sign-in
  - User registration with first name / last name metadata
  - Sign out

- **Transaction management**
  - View transaction history
  - Add new transactions
  - Edit existing transactions
  - Delete transactions

- **Budget tracking**
  - Fetch budgets by category
  - Automatically add default budget categories each month
  - Update budget limits

- **Profile display**
  - Show user full name
  - Show user email
  - Generate initials from user profile

---

## 🧩 Architecture

- `AppShell.xaml`
  - Defines app navigation structure
  - Uses tabs for `Home`, `Transactions`, `Budgets`, `Profile`
  - Login/Register pages are hidden from the main shell navigation and used as entry points

- `MauiProgram.cs`
  - Configures MAUI
  - Registers services and pages with dependency injection
  - Initializes Supabase client with session persistence

- `Services/`
  - `AuthService.cs` — manages Supabase auth operations
  - `DatabaseService.cs` — manages Supabase CRUD operations for `TransactionModel` and `BudgetModel`

- `Interfaces/`
  - `IAuthService.cs`
  - `IDatabaseService.cs`

- `Models/`
  - `TransactionModel.cs`
  - `BudgetModel.cs`

---

## 📁 Main Pages

- `Views/LoginPage.xaml`
- `Views/RegisterPage.xaml`
- `Views/HomePage.xaml`
- `Views/TransactionsPage.xaml`
- `Views/BudgetPage.xaml`
- `Views/ProfilePage.xaml`
- `Views/AddTransactionPage.xaml`
- `Views/EditTransactionPage.xaml`

---

## 🔧 Dependencies

The app uses these primary NuGet packages:

- `CommunityToolkit.Maui`
- `CommunityToolkit.Mvvm`
- `Microsoft.Maui.Controls`
- `gotrue-csharp`
- `postgrest-csharp`
- `supabase-csharp`
- `Microsoft.Extensions.Logging.Debug`

---

## ⚙️ Configuration & Security

To safely decouple infrastructure settings and prevent API credentials from being leaked into public version control, this project abstracts keys into a configuration file.

### Setup Instructions

1. Create a file named `Constants.cs` at the root level of your project directory.
2. Ensure `Constants.cs` is added to your local `.gitignore` file before committing code.
3. Populate the file with the following C# code structure, replacing the placeholders with your unique Supabase credentials found in your project dashboard:

```csharp
namespace FinanceTrackerApp;

public static class Constants
{
    public const string SupabaseUrl = "your-supabase-url";
    public const string SupabaseAnonKey = "your-anon-key";
}
```
> For production use, replace these values with your own Supabase project credentials and keep them secure.

---

## 🛠️ Build & Run

### Recommended
Open `Mobile_App_Project.sln` in Visual Studio Code with .NET MAUI workloads installed.

## Start Up Virtual Device
Start your Android Emulator and Connect it to your Visual Studio Code

### CLI
From the project root:

```powershell
dotnet build
dotnet run -f net10.0-android
```

---

## 💡 Notes

- `MauiXamlInflator` is enabled for source-gen XAML performance.
- Uses `Supabase.Client` with `SessionHandler = new Helpers.SessionStorage()` to persist auth sessions.
- Default budgets are created automatically by category for each month if none exist.

---

## 🧭 Useful Files

- `FinanceTrackerApp.csproj` — project configuration and target platforms
- `AppShell.xaml` — navigation layout
- `MauiProgram.cs` — DI and app startup
- `Services/AuthService.cs` — auth logic
- `Services/DatabaseService.cs` — data access
- `Constants.cs` — Supabase endpoint and keys

