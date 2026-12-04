
namespace WashTrack.Domain;

public class LaundryOrder
{
    public int Id { get; set; }
    public string TrackingCode { get; set; } = "";
    public Guid CustomerId { get; set; }
    public string PickupAddress { get; set; } = "";
    public OrderStage CurrentStage { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime? EstimatedReadyAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public string FulfillmentType { get; set; } = "Delivery";

    // Shop pickup information
    public string? PickedUpBy { get; set; }
    public DateTimeOffset? PickedUpAt { get; set; }
    public DateTimeOffset? ReadyAt { get; set; }

    public string? PaymentProofUrl { get; set; }
}
