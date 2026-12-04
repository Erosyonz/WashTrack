namespace WashTrack.Domain;

public enum PaymentStatus
{
    Pending,
    Verified,
    Paid,
    CodUncollected,
    CodCollected,
    Refunded
}