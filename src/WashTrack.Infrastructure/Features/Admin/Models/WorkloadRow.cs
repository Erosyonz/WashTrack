using Postgrest.Attributes;
using Postgrest.Models;
namespace WashTrack.Infrastructure.Models;

[Table("shop_workload")] public class WorkloadRow : BaseModel
{ [PrimaryKey("id", true)] public int Id { get; set; } [Column("active_washers")] public int ActiveWashers { get; set; } [Column("active_dryers")] public int ActiveDryers { get; set; }
  [Column("active_orders_in_queue", ignoreOnUpdate: true)] public int ActiveOrdersInQueue { get; set; } [Column("base_turnaround_minutes")] public int BaseTurnaroundMinutes { get; set; } }
