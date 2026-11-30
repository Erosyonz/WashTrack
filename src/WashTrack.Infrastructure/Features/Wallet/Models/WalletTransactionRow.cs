using Postgrest.Attributes;
using Postgrest.Models;
namespace WashTrack.Infrastructure.Models;

[Table("wallet_transactions")] public class WalletTransactionRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("wallet_id")] public int WalletId { get; set; } [Column("type")] public string Type { get; set; } = ""; [Column("provider")] public string? Provider { get; set; }
  [Column("amount")] public decimal Amount { get; set; } [Column("reference_code")] public string? ReferenceCode { get; set; } [Column("created_at")] public DateTime CreatedAt { get; set; } }
