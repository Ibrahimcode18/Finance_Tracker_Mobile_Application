using FinanceTrackerApp.Views;
namespace FinanceTrackerApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("AddTransactionPage", typeof(AddTransactionPage));
		Routing.RegisterRoute("EditTransactionPage", typeof(EditTransactionPage));
	}
}
