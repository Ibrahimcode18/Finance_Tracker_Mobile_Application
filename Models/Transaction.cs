namespace FinanceTrackerApp.Models;

public class Transaction
{
    public string Title { get; set; }
    public string Category { get; set; }
    public decimal Amount { get; set; }
     public string TimestampText { get; set; }    
     public bool IsIncome { get; set; }
}