using Microsoft.Extensions.Logging;
using Supabase;
using CommunityToolkit.Maui;

namespace FinanceTrackerApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});
		
		var options = new SupabaseOptions
        {
            AutoRefreshToken = true,
            AutoConnectRealtime = false,
            SessionHandler = new Helpers.SessionStorage() 
        };

        var supabaseClient = new Supabase.Client(Constants.SupabaseUrl, Constants.SupabaseAnonKey, options);

#if DEBUG
		builder.Logging.AddDebug();
#endif
		builder.Services.AddSingleton(supabaseClient);
		builder.Services.AddTransient<Views.MainPage>();
		builder.Services.AddTransient<ViewModels.MainPageViewModel>();
		builder.Services.AddTransient<Views.LoginPage>();
		builder.Services.AddTransient<ViewModels.LoginPageViewModel>();
		builder.Services.AddTransient<Views.RegisterPage>();
		builder.Services.AddTransient<ViewModels.RegisterPageViewModel>();
		builder.Services.AddSingleton<Views.HomePage>();
		builder.Services.AddSingleton<ViewModels.HomePageViewModel>();
		builder.Services.AddSingleton<Views.BudgetPage>();
		builder.Services.AddSingleton<ViewModels.BudgetPageViewModel>();
		builder.Services.AddSingleton<Views.ProfilePage>();
		builder.Services.AddSingleton<ViewModels.ProfilePageViewModel>();
		builder.Services.AddSingleton<Views.TransactionsPage>();
		builder.Services.AddSingleton<ViewModels.TransactionsPageViewModel>();
		builder.Services.AddTransient<Views.AddTransactionPage>();
		builder.Services.AddTransient<ViewModels.AddTransactionPageViewModel>();
		builder.Services.AddTransient<Views.AddBudgetPage>();
		builder.Services.AddTransient<ViewModels.AddBudgetPageViewModel>();
		builder.Services.AddTransient<Views.EditTransactionPage>();
		builder.Services.AddTransient<ViewModels.EditTransactionPageViewModel>();

		builder.Services.AddSingleton<Interfaces.IDatabaseService, Services.DatabaseService>();
		builder.Services.AddSingleton<Interfaces.IAuthService, Services.AuthService>();
		return builder.Build();
	}
}
