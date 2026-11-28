using Postgrest.Attributes;
using Postgrest.Models;
namespace WashTrack.Infrastructure.Models;

[Table("profiles")] public class ProfileRow : BaseModel
{ [PrimaryKey("id", false)] public Guid Id { get; set; } [Column("full_name")] public string FullName { get; set; } = ""; [Column("email")] public string Email { get; set; } = ""; [Column("role")] public string Role { get; set; } = "User"; [Column("default_address")] public string? DefaultAddress { get; set; } }

[Table("laundry_orders")] public class OrderRow : BaseModel
{
    [PrimaryKey("id", false)] public int Id { get; set; }
    [Column("tracking_code", ignoreOnInsert: true)] public string TrackingCode { get; set; } = "";
    [Column("customer_id")] public Guid CustomerId { get; set; }
    [Column("time_slot_id")] public int? TimeSlotId { get; set; }
    [Column("pickup_address")] public string PickupAddress { get; set; } = "";
    [Column("pin_latitude")] public double? PinLatitude { get; set; }
    [Column("pin_longitude")] public double? PinLongitude { get; set; }
    [Column("special_instructions")] public string? SpecialInstructions { get; set; }
    [Column("current_stage")] public string CurrentStage { get; set; } = "PickedUp";
    [Column("payment_method")] public string PaymentMethod { get; set; } = "";
    [Column("payment_status")] public string PaymentStatus { get; set; } = "Pending";
    [Column("payment_reference")] public string? PaymentReference { get; set; }
    [Column("total_amount")] public decimal TotalAmount { get; set; }
    [Column("estimated_ready_at")] public DateTime? EstimatedReadyAt { get; set; }
    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime CreatedAt { get; set; }
}

[Table("order_stage_logs")] public class StageLogRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("order_id")] public int OrderId { get; set; } [Column("stage")] public string Stage { get; set; } = ""; [Column("note")] public string? Note { get; set; } [Column("changed_at", ignoreOnInsert: true)] public DateTime ChangedAt { get; set; } }

[Table("laundry_services")] public class ServiceRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("name")] public string Name { get; set; } = ""; [Column("price_per_unit")] public decimal PricePerUnit { get; set; } [Column("unit_label")] public string UnitLabel { get; set; } = "kg"; [Column("is_active")] public bool IsActive { get; set; } }
