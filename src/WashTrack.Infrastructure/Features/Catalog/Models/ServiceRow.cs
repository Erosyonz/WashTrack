
using Postgrest.Attributes;
using Postgrest.Models;

namespace WashTrack.Infrastructure.Models;

[Table("laundry_services")]
public class ServiceRow : BaseModel
{
    [PrimaryKey("id", false)]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = "";

    [Column("price_per_unit")]
    public decimal PricePerUnit { get; set; }

    [Column("unit_label")]
    public string UnitLabel { get; set; } = "kg";

    [Column("is_active")]
    public bool IsActive { get; set; }
}
