using Postgrest.Attributes;
using Postgrest.Models;
namespace WashTrack.Infrastructure.Models;

[Table("wallets")] public class WalletRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("user_id")] public Guid UserId { get; set; } [Column("balance")] public decimal Balance { get; set; } }
