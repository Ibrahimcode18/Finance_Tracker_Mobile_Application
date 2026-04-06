using Postgrest.Attributes;
using Postgrest.Models;

namespace FinanceTrackerApp.Models;

[Table("users")]
public class UserModel : BaseModel
{
    [PrimaryKey("id", false)]
    public string Id {get; set;}

    [Column("first_name")]
    public string FirstName {get; set;}

    [Column("last_name")]
    public string LastName {get; set;}

}