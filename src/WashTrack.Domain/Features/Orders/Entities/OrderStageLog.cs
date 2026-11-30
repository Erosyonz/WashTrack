namespace WashTrack.Domain;

public class OrderStageLog
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public OrderStage Stage { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; }
}
