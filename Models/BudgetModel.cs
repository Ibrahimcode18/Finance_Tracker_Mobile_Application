using Postgrest.Attributes;
using Postgrest.Models;

namespace FinanceTrackerApp.Models;

[Table("budgets")]
public class BudgetModel : BaseModel
{
    [PrimaryKey("id", false)]
    public int Id { get; set; }

    [Column("user_id")]
    public string UserId { get; set; }

    [Column("category")]
    public string Category { get; set; }

    [Column("limit_amount")]
    public decimal LimitAmount { get; set; }

    [Column("month")]
    public int Month { get; set; }

    [Column("year")]
    public int Year { get; set; }
}