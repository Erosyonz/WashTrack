namespace WashTrack.Domain;

public class TimeSlot
{
    public int Id { get; set; }
    public DateOnly SlotDate { get; set; }
    public string WindowLabel { get; set; } = "";
    public int MaxBookings { get; set; }
    public int CurrentBookings { get; set; }
    public bool IsFull => CurrentBookings >= MaxBookings;
}
