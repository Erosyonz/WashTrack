using Postgrest.Attributes;
using Postgrest.Models;
namespace WashTrack.Infrastructure.Models;

[Table("order_stage_logs")] public class StageLogRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("order_id")] public int OrderId { get; set; } [Column("stage")] public string Stage { get; set; } = ""; [Column("note")] public string? Note { get; set; } [Column("changed_at", ignoreOnInsert: true)] public DateTime ChangedAt { get; set; } }
