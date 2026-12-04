
namespace WashTrack.Domain;

public class LaundryServiceItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal PricePerUnit { get; set; }
    public string UnitLabel { get; set; } = "kg";
    public int EstimatedMinutes { get; set; }
    public bool IsActive { get; set; }
}
