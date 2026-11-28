using Postgrest.Attributes;
using Postgrest.Models;
namespace WashTrack.Infrastructure.Models;

[Table("shop_workload")] public class WorkloadRow : BaseModel
{ [PrimaryKey("id", true)] public int Id { get; set; } [Column("active_washers")] public int ActiveWashers { get; set; } [Column("active_dryers")] public int ActiveDryers { get; set; }
  [Column("active_orders_in_queue", ignoreOnUpdate: true)] public int ActiveOrdersInQueue { get; set; } [Column("base_turnaround_minutes")] public int BaseTurnaroundMinutes { get; set; } }

[Table("wallets")] public class WalletRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("user_id")] public Guid UserId { get; set; } [Column("balance")] public decimal Balance { get; set; } }

[Table("wallet_transactions")] public class WalletTransactionRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("wallet_id")] public int WalletId { get; set; } [Column("type")] public string Type { get; set; } = ""; [Column("provider")] public string? Provider { get; set; }
  [Column("amount")] public decimal Amount { get; set; } [Column("reference_code")] public string? ReferenceCode { get; set; } [Column("created_at")] public DateTime CreatedAt { get; set; } }

[Table("time_slots")] public class SlotRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("slot_date")] public DateTime SlotDate { get; set; } [Column("window_label")] public string WindowLabel { get; set; } = "";
  [Column("max_bookings")] public int MaxBookings { get; set; } [Column("current_bookings")] public int CurrentBookings { get; set; } }
