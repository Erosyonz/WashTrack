
using Newtonsoft.Json;
using WashTrack.Application;
using WashTrack.Domain;
using WashTrack.Infrastructure.Models;

namespace WashTrack.Infrastructure.Services;

public class SupabaseOrderAndTrackingService : IOrderService, ITrackingService
{
    private readonly Supabase.Client _db;
    private readonly IAuthService _auth;

    public SupabaseOrderAndTrackingService(
        Supabase.Client db,
        IAuthService auth)
    {
        _db = db;
        _auth = auth;
    }

    // Used by the booking UI for its preliminary total display.
    // The database recalculates the actual order total when submitting.
    public decimal CalculateTotal(
        IEnumerable<OrderLineSelection> lines,
        IEnumerable<LaundryServiceItem> services)
    {
        return lines.Sum(line =>
            (services.FirstOrDefault(s => s.Id == line.ServiceId)?.PricePerUnit ?? 0)
            * line.Quantity);
    }

    public async Task<OrderCreationResult> CreateOrderAsync(
        CreateOrderRequest request)
    {
        var me = _auth.CurrentProfile;

        if (me == null)
        {
            return new OrderCreationResult(
                false, null, 0, "Please sign in.");
        }

        try
        {
            if (request.Lines == null || request.Lines.Count == 0)
            {
                return new OrderCreationResult(
                    false, null, 0, "Pick at least one service.");
            }

            if (request.Lines.Any(line =>
                line.ServiceId <= 0 || line.Quantity <= 0))
            {
                return new OrderCreationResult(
                    false, null, 0, "Invalid service selection or quantity.");
            }

            var parameters = new Dictionary<string, object>
            {
                ["p_time_slot_id"] = request.TimeSlotId,
                ["p_pickup_address"] = request.PickupAddress,
                ["p_pin_latitude"] = request.PinLatitude!,
                ["p_pin_longitude"] = request.PinLongitude!,
                ["p_instructions"] = request.Instructions!,
                ["p_payment_method"] = request.Method.ToString(),
                ["p_estimated_ready_at"] = request.EstimatedReadyAt!,
                ["p_lines"] = request.Lines.Select(line => new
                {
                    service_id = line.ServiceId,
                    quantity = line.Quantity
                }).ToList()
            };

            var result = await _db.Rpc<List<CreateOrderRpcResult>>(
                "create_laundry_order",
                parameters
            );

            var createdOrder = result?.FirstOrDefault();

            if (createdOrder == null)
            {
                return new OrderCreationResult(
                    false, null, 0, "The order could not be created.");
            }

            return new OrderCreationResult(
                true,
                createdOrder.OrderId,
                createdOrder.TotalAmount,
                null
            );
        }
        catch (Exception ex)
        {
            return new OrderCreationResult(
                false, null, 0, ex.Message);
        }
    }

    private static LaundryOrder Map(OrderRow order) => new()
    {
        Id = order.Id,
        TrackingCode = order.TrackingCode,
        CustomerId = order.CustomerId,
        TimeSlotId = order.TimeSlotId,
        PickupAddress = order.PickupAddress,
        CurrentStage = Enum.Parse<OrderStage>(order.CurrentStage),
        PaymentMethod = Enum.Parse<PaymentMethod>(order.PaymentMethod),
        PaymentStatus = Enum.Parse<PaymentStatus>(order.PaymentStatus),
        TotalAmount = order.TotalAmount,
        EstimatedReadyAt = order.EstimatedReadyAt,
        CreatedAt = order.CreatedAt
    };

    // RLS determines which orders the signed-in user can retrieve.
    public async Task<List<LaundryOrder>> MyOrdersAsync()
    {
        var response = await _db
            .From<OrderRow>()
            .Order("id", Postgrest.Constants.Ordering.Descending)
            .Get();

        return response.Models.Select(Map).ToList();
    }

    public Task<List<LaundryOrder>> AllOrdersAsync()
    {
        return MyOrdersAsync();
    }

    public async Task<List<OrderStageLog>> HistoryAsync(int orderId)
    {
        var response = await _db
            .From<StageLogRow>()
            .Where(log => log.OrderId == orderId)
            .Order("changed_at", Postgrest.Constants.Ordering.Ascending)
            .Get();

        return response.Models.Select(log => new OrderStageLog
        {
            Id = log.Id,
            OrderId = log.OrderId,
            Stage = Enum.Parse<OrderStage>(log.Stage),
            Note = log.Note,
            ChangedAt = log.ChangedAt
        }).ToList();
    }

    public async Task AdvanceAsync(int orderId, string? note)
    {
        var order = await _db
            .From<OrderRow>()
            .Where(o => o.Id == orderId)
            .Single();

        if (order == null)
            return;

        var next = StageRules.Next(
            Enum.Parse<OrderStage>(order.CurrentStage));

        if (next == null)
            return;

        order.CurrentStage = next.ToString()!;

        await _db.From<OrderRow>().Update(order);

        await _db.From<StageLogRow>().Insert(new StageLogRow
        {
            OrderId = orderId,
            Stage = order.CurrentStage,
            Note = note
        });
    }

    public async Task MarkCodCollectedAsync(int orderId)
    {
        var order = await _db
            .From<OrderRow>()
            .Where(o => o.Id == orderId)
            .Single();

        if (order is { PaymentMethod: "COD" })
        {
            order.PaymentStatus = "CodCollected";

            await _db.From<OrderRow>().Update(order);
        }
    }

    // Maps the result returned by the PostgreSQL RPC function.
    private class CreateOrderRpcResult
    {
        [JsonProperty("order_id")]
        public int OrderId { get; set; }

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; }
    }
}
