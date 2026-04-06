using Microsoft.Extensions.Logging;
using Supabase;

namespace FinanceTrackerApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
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
		builder.Services.AddSingleton<Views.LoginPage>();
		builder.Services.AddSingleton<ViewModels.LoginPageViewModel>();
		builder.Services.AddTransient<Views.HomePage>();
		builder.Services.AddTransient<ViewModels.HomePageViewModel>();
		builder.Services.AddTransient<Views.BudgetPage>();
		builder.Services.AddTransient<ViewModels.BudgetPageViewModel>();
		builder.Services.AddTransient<Views.ProfilePage>();
		builder.Services.AddTransient<ViewModels.ProfilePageViewModel>();
		builder.Services.AddTransient<Views.TransactionsPage>();
		builder.Services.AddTransient<ViewModels.TransactionsPageViewModel>();
		builder.Services.AddTransient<Views.AddTransactionPage>();
		builder.Services.AddTransient<ViewModels.AddTransactionPageViewModel>();
		builder.Services.AddTransient<Views.AddBudgetPage>();
		builder.Services.AddTransient<ViewModels.AddBudgetPageViewModel>();
		return builder.Build();
	}
}
