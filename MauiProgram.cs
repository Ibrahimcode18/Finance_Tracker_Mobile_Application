using Microsoft.Extensions.Logging;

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

#if DEBUG
		builder.Logging.AddDebug();
#endif
		builder.Services.AddTransient<Views.MainPage>();
		builder.Services.AddTransient<ViewModels.MainPageViewModel>();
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
