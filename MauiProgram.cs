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
		// Register your View and ViewModel
		builder.Services.AddTransient<Views.MainPage>();
		builder.Services.AddTransient<ViewModels.MainPageViewModel>();
		return builder.Build();
	}
}
