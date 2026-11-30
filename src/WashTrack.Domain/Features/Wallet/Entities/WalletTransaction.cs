namespace WashTrack.Domain;

public class WalletTransaction
{
    public int Id { get; set; }
    public string Type { get; set; } = "";
    public string? Provider { get; set; }
    public decimal Amount { get; set; }
    public string? ReferenceCode { get; set; }
    public DateTime CreatedAt { get; set; }
}
