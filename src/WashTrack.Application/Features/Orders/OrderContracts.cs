
using WashTrack.Domain;

namespace WashTrack.Application;

public record OrderLineSelection(
    int ServiceId,
    decimal Quantity
);

public record CreateOrderRequest(
    int TimeSlotId,
    string PickupAddress,
    double? PinLatitude,
    double? PinLongitude,
    string? Instructions,
    List<OrderLineSelection> Lines,
    PaymentMethod Method,
    string? PaymentReference,
    DateTime? EstimatedReadyAt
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
