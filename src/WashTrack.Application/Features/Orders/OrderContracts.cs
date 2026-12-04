
using WashTrack.Domain;

namespace WashTrack.Application;

public record OrderLineSelection(
    int ServiceId,
    decimal Quantity
);

public record CreateOrderRequest(
    string PickupAddress,
    string? Instructions,
    List<OrderLineSelection> Lines,
    PaymentMethod Method,
    string? PaymentReference,
    DateTime? EstimatedReadyAt,
    string FulfillmentType = "Delivery",
    byte[]? PaymentProofBytes = null,
    string? PaymentProofFileName = null,
    string? PaymentProofContentType = null
);

public record OrderCreationResult(
    bool Success,
    int? OrderId,
    decimal TotalAmount,
    string? Error
);

public interface IOrderService
{
    Task<OrderCreationResult> CreateOrderAsync(
        CreateOrderRequest request
    );
    
    Task<List<LaundryOrder>> MyOrdersAsync();

    Task<List<LaundryOrder>> AllOrdersAsync();

    Task MarkPickupCollectedAsync(
        int orderId,
        string pickedUpBy
    );

    // Admin verifies a customer's QR Ph payment.
    Task VerifyPaymentAsync(int orderId);

    decimal CalculateTotal(
        IEnumerable<OrderLineSelection> lines,
        IEnumerable<LaundryServiceItem> services
    );
}

public static class StageRules
{
    public static OrderStage? Next(OrderStage stage) =>
        stage == OrderStage.Completed ? null : stage + 1;

    public static bool IsInQueue(OrderStage stage) =>
        stage is OrderStage.PickedUp
            or OrderStage.Washing
            or OrderStage.Drying
            or OrderStage.Folding;
}
