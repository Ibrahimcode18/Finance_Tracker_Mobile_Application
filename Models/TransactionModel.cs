using Postgrest.Attributes;
using Postgrest.Models;

namespace FinanceTrackerApp.Models;

[Table("transactions")]
public class TransactionModel : BaseModel
{
    [PrimaryKey("id", false)]
    public int Id { get; set; }
    
    [Column("user_id")]
    public string UserId { get; set; }
    
    [Column("amount")]
    public decimal Amount { get; set; }
    
    [Column("category")]
    public string Category { get; set; }
    
    [Column("date")]
    public DateTime Date { get; set; }
    
    [Column("description")]
    public string Description { get; set; }

    [Column("is_income")]
    public bool IsIncome { get; set; }
}