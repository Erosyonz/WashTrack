namespace WashTrack.Domain;

public class ShopWorkload
{
    public int ActiveWashers { get; set; } = 4;
    public int ActiveDryers { get; set; } = 4;
    public int BaseTurnaroundMinutes { get; set; } = 150;
    public int OrdersInQueue { get; set; }
}
