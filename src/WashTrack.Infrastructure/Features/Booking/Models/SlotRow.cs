using Postgrest.Attributes;
using Postgrest.Models;
namespace WashTrack.Infrastructure.Models;

[Table("time_slots")] public class SlotRow : BaseModel
{ [PrimaryKey("id", false)] public int Id { get; set; } [Column("slot_date")] public DateTime SlotDate { get; set; } [Column("window_label")] public string WindowLabel { get; set; } = "";
  [Column("max_bookings")] public int MaxBookings { get; set; } [Column("current_bookings")] public int CurrentBookings { get; set; } }
