namespace FinanceTrackerApp.Models;

public class Budgets
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Category { get; set; }
    public decimal AmountLimit { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
}