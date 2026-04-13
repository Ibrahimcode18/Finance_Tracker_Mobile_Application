using Microsoft.Extensions.DependencyInjection;

namespace FinanceTrackerApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		bool isDarkMode = Preferences.Get("IsDarkModePref", true);
        Application.Current.UserAppTheme = isDarkMode ? AppTheme.Dark : AppTheme.Light;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}