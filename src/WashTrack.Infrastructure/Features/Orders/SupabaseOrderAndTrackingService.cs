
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

    // Calculate preliminary order total.
    public decimal CalculateTotal(
        IEnumerable<OrderLineSelection> lines,
        IEnumerable<LaundryServiceItem> services)
    {
        return lines.Sum(line =>
            (services.FirstOrDefault(s => s.Id == line.ServiceId)?.PricePerUnit ?? 0)
            * line.Quantity);
    }

    // CONFIRM SHOP PICKUP
    public async Task MarkPickupCollectedAsync(
    int orderId,
    string pickedUpBy)
{
    if (string.IsNullOrWhiteSpace(pickedUpBy))
    {
        throw new ArgumentException(
            "Please enter the name of the person who collected the order.");
    }

    var order = await _db
        .From<OrderRow>()
        .Where(o => o.Id == orderId)
        .Single();

    if (order == null)
        throw new InvalidOperationException("Order not found.");

    if (!string.Equals(
        order.FulfillmentType,
        "Pickup",
        StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException(
            "This order is not a shop pickup order.");
    }

    if (order.CurrentStage != OrderStage.Ready.ToString())
    {
        throw new InvalidOperationException(
            "Only orders marked Ready can be picked up.");
    }

    var collectorName = pickedUpBy.Trim();

    // Automatically generate pickup date and time.
    var pickupTime = DateTimeOffset.UtcNow;

    order.PickedUpBy = collectorName;
    order.PickedUpAt = pickupTime;
    order.CurrentStage = OrderStage.Completed.ToString();

    // Save pickup information.
    await _db.From<OrderRow>().Update(order);

    // Record completion in order history.
    await _db.From<StageLogRow>().Insert(new StageLogRow
    {
        OrderId = orderId,
        Stage = OrderStage.Completed.ToString(),
        Note = $"Picked up by {collectorName}."
    });
}

    
// CREATE ORDER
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
                false, null, 0,
                "Invalid service selection or quantity.");
        }

        var isPickup = string.Equals(
            request.FulfillmentType?.Trim(),
            "Pickup",
            StringComparison.OrdinalIgnoreCase);

        var normalizedFulfillment =
            isPickup ? "Pickup" : "Delivery";

        // PAYMENT SCREENSHOT UPLOAD
        string? paymentProofUrl = null;

        if (request.Method == PaymentMethod.GCash)
        {
            if (request.PaymentProofBytes is not { Length: > 0 })
            {
                return new OrderCreationResult(
                    false, null, 0,
                    "Please upload your QR Ph payment screenshot.");
            }

            var contentType = request.PaymentProofContentType;

            if (contentType is not ("image/jpeg" or "image/png" or "image/webp"))
            {
                return new OrderCreationResult(
                    false, null, 0,
                    "Invalid payment screenshot format.");
            }

            var extension = contentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                _ => throw new InvalidOperationException(
                    "Unsupported payment screenshot format.")
            };

            // Unique filename for every uploaded screenshot.
            var storagePath =
                $"{me.Id}/{Guid.NewGuid()}{extension}";

            // Upload screenshot to Supabase Storage.
            var bucket = _db.Storage.From("payment-proofs");

            await bucket.Upload(
                request.PaymentProofBytes,
                storagePath,
                new Supabase.Storage.FileOptions
                {
                    ContentType = contentType,
                    CacheControl = "3600",
                    Upsert = false
                });

            // Generate the URL of the uploaded screenshot.
            paymentProofUrl = bucket.GetPublicUrl(storagePath);
        }

        // SEND SCREENSHOT URL TO DATABASE RPC
        var parameters = new Dictionary<string, object>
        {
            ["p_fulfillment_type"] = normalizedFulfillment,
            ["p_pickup_address"] = request.PickupAddress,
            ["p_instructions"] = request.Instructions!,
            ["p_payment_method"] = request.Method.ToString(),
            ["p_estimated_ready_at"] = request.EstimatedReadyAt!,
            ["p_payment_proof_url"] = paymentProofUrl!,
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
                false, null, 0,
                "The order could not be created.");
        }

        return new OrderCreationResult(
            true,
            createdOrder.OrderId,
            createdOrder.TotalAmount,
            null
        );
    }
    // catch (Exception ex)
    // {
    //     return new OrderCreationResult(
    //         false, null, 0, ex.Message);
    // }

    catch (Exception ex)
{
    Console.WriteLine("WASHTRACK ORDER ERROR:");
    Console.WriteLine(ex.ToString());

    return new OrderCreationResult(
        false,
        null,
        0,
        $"Order creation failed: {ex.Message}"
    );
}
}


    // MAP DATABASE ORDER TO DOMAIN MODEL
    private static LaundryOrder Map(OrderRow order) => new()
    {
        Id = order.Id,
        TrackingCode = order.TrackingCode,
        CustomerId = order.CustomerId,
        PickupAddress = order.PickupAddress,

        FulfillmentType =
            string.IsNullOrWhiteSpace(order.FulfillmentType)
                ? "Delivery"
                : order.FulfillmentType,

        CurrentStage = Enum.Parse<OrderStage>(order.CurrentStage),
        PaymentMethod = Enum.Parse<PaymentMethod>(order.PaymentMethod),
        PaymentStatus = Enum.Parse<PaymentStatus>(order.PaymentStatus),

        PaymentProofUrl = order.PaymentProofUrl,

        TotalAmount = order.TotalAmount,
        EstimatedReadyAt = order.EstimatedReadyAt,
        CreatedAt = order.CreatedAt,

        PickedUpBy = order.PickedUpBy,
        PickedUpAt = order.PickedUpAt,
        ReadyAt = order.ReadyAt,
    };

    // GET CUSTOMER ORDERS
    public async Task<List<LaundryOrder>> MyOrdersAsync()
    {
        var response = await _db
            .From<OrderRow>()
            .Order("id", Postgrest.Constants.Ordering.Descending)
            .Get();

        return response.Models.Select(Map).ToList();
    }

    // GET ALL ACCESSIBLE ORDERS
    public Task<List<LaundryOrder>> AllOrdersAsync()
    {
        return MyOrdersAsync();
    }

    // ORDER HISTORY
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

    // ADVANCE ORDER STATUS
    public async Task AdvanceAsync(int orderId, string? note)
    {
        var order = await _db
            .From<OrderRow>()
            .Where(o => o.Id == orderId)
            .Single();

        if (order == null)
            return;

        var current = Enum.Parse<OrderStage>(order.CurrentStage);

        var isPickup = string.Equals(
            order.FulfillmentType,
            "Pickup",
            StringComparison.OrdinalIgnoreCase);

        // Pickup orders must use the Confirm Pickup modal.
        if (current == OrderStage.Ready && isPickup)
            return;

        OrderStage? next = StageRules.Next(current);

        if (next == null)
            return;

        order.CurrentStage = next.ToString()!;

        if (next == OrderStage.Ready)
        {
            order.ReadyAt = DateTimeOffset.UtcNow;
        }


        await _db.From<OrderRow>().Update(order);

        await _db.From<StageLogRow>().Insert(new StageLogRow
        {
            OrderId = orderId,
            Stage = order.CurrentStage,
            Note = note
        });
    }

    // MARK COD PAYMENT AS COLLECTED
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

    // CREATE ORDER RPC RESULT
    private class CreateOrderRpcResult
    {
        [JsonProperty("order_id")]
        public int OrderId { get; set; }

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; }
    }


    // VERIFY QR PH PAYMENT
    public async Task VerifyPaymentAsync(int orderId)
    {
        var order = await _db
            .From<OrderRow>()
            .Where(o => o.Id == orderId)
            .Single();

        if (order == null)
        {
            throw new InvalidOperationException("Order not found.");
        }

        if (order.PaymentMethod != PaymentMethod.GCash.ToString())
        {
            throw new InvalidOperationException(
                "Only QR Ph payments can be verified here.");
        }

        if (string.IsNullOrWhiteSpace(order.PaymentProofUrl))
        {
            throw new InvalidOperationException(
                "This order has no uploaded payment screenshot.");
        }

        if (order.PaymentStatus == PaymentStatus.Paid.ToString())
        {
            throw new InvalidOperationException(
                "This payment has already been verified.");
        }

        if (order.PaymentStatus != PaymentStatus.Pending.ToString())
        {
            throw new InvalidOperationException(
                "This payment cannot be verified in its current status.");
        }

        // Mark payment as verified.
        order.PaymentStatus = PaymentStatus.Paid.ToString();

        // Save updated payment status to Supabase.
        await _db.From<OrderRow>().Update(order);
    }

}
