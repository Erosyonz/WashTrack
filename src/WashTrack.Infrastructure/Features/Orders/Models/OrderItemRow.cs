
using Postgrest.Attributes;
using Postgrest.Models;

namespace WashTrack.Infrastructure.Features.Orders.Models;

[Table("laundry_order_items")]
public class OrderItemRow : BaseModel
{
    [PrimaryKey("id", false)]
    public long Id { get; set; }

    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("service_id")]
    public int ServiceId { get; set; }

    [Column("quantity")]
    public decimal Quantity { get; set; }

    [Column("unit_price")]
    public decimal UnitPrice { get; set; }

    [Column("subtotal", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public decimal Subtotal { get; set; }

    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public DateTime CreatedAt { get; set; }
}
