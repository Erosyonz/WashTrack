using Postgrest.Attributes;
using Postgrest.Models;
namespace WashTrack.Infrastructure.Models;

[Table("laundry_orders")] public class OrderRow : BaseModel
{
    [Column("fulfillment_type")] public string FulfillmentType { get; set; } = "Delivery";
    [PrimaryKey("id", false)] public int Id { get; set; }
    [Column("tracking_code", ignoreOnInsert: true)] public string TrackingCode { get; set; } = "";
    [Column("customer_id")] public Guid CustomerId { get; set; }
    [Column("pickup_address")] public string PickupAddress { get; set; } = "";
    [Column("special_instructions")] public string? SpecialInstructions { get; set; }
    [Column("current_stage")] public string CurrentStage { get; set; } = "PickedUp";
    [Column("payment_method")] public string PaymentMethod { get; set; } = "";
    [Column("payment_status")] public string PaymentStatus { get; set; } = "Pending";
    [Column("payment_reference")] public string? PaymentReference { get; set; }
    [Column("total_amount")] public decimal TotalAmount { get; set; }
    [Column("estimated_ready_at")] public DateTime? EstimatedReadyAt { get; set; }
    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime CreatedAt { get; set; }
    
    [Column("picked_up_by")]
    public string? PickedUpBy { get; set; }

    [Column("picked_up_at")]
    public DateTimeOffset? PickedUpAt { get; set; }

    [Column("ready_at")]
    public DateTimeOffset? ReadyAt { get; set; }

    [Column("payment_proof_url")]
    public string? PaymentProofUrl { get; set; }
}
