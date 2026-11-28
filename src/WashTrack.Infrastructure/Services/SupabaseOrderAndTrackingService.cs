using WashTrack.Application;
using WashTrack.Domain;
using WashTrack.Infrastructure.Models;

namespace WashTrack.Infrastructure.Services;

public class SupabaseOrderAndTrackingService : IOrderService, ITrackingService
{
    private readonly Supabase.Client _db;
    private readonly IAuthService _auth;
    public SupabaseOrderAndTrackingService(Supabase.Client db, IAuthService auth) { _db = db; _auth = auth; }

    public decimal CalculateTotal(IEnumerable<OrderLineSelection> lines, IEnumerable<LaundryServiceItem> services) =>
        lines.Sum(l => (services.FirstOrDefault(s => s.Id == l.ServiceId)?.PricePerUnit ?? 0) * l.Quantity);

    public async Task<string?> CreateOrderAsync(CreateOrderRequest r)
    {
        var me = _auth.CurrentProfile; if (me == null) return "Please sign in.";
        var services = (await _db.From<ServiceRow>().Get()).Models
            .Select(s => new LaundryServiceItem { Id = s.Id, PricePerUnit = s.PricePerUnit }).ToList();
        decimal total = CalculateTotal(r.Lines, services);
        if (total <= 0) return "Pick at least one service.";
        try
        {
            string status = r.Method switch { PaymentMethod.COD => "CodUncollected", PaymentMethod.Wallet => "Paid", _ => "Pending" };
            if (r.Method == PaymentMethod.Wallet)   // wallet_apply refuses if the balance is too low
                await _db.Rpc("wallet_apply", new Dictionary<string, object> { ["p_amount"] = total, ["p_type"] = "Payment", ["p_provider"] = "Wallet", ["p_ref"] = "order" });
            await _db.From<OrderRow>().Insert(new OrderRow
            {
                CustomerId = me.Id, TimeSlotId = r.TimeSlotId, PickupAddress = r.PickupAddress, PinLatitude = r.PinLatitude, PinLongitude = r.PinLongitude,
                SpecialInstructions = r.Instructions, PaymentMethod = r.Method.ToString(), PaymentStatus = status, PaymentReference = r.PaymentReference,
                TotalAmount = total, EstimatedReadyAt = r.EstimatedReadyAt
            });
            return null;
        }
        catch (Exception ex) { return ex.Message; }   // e.g. "That time slot is full"
    }

    private static LaundryOrder Map(OrderRow o) => new()
    {
        Id = o.Id, TrackingCode = o.TrackingCode, CustomerId = o.CustomerId, TimeSlotId = o.TimeSlotId, PickupAddress = o.PickupAddress,
        CurrentStage = Enum.Parse<OrderStage>(o.CurrentStage), PaymentMethod = Enum.Parse<PaymentMethod>(o.PaymentMethod),
        PaymentStatus = Enum.Parse<PaymentStatus>(o.PaymentStatus), TotalAmount = o.TotalAmount, EstimatedReadyAt = o.EstimatedReadyAt, CreatedAt = o.CreatedAt
    };
    // RLS already limits users to their own orders and lets admins see all, so one query serves both.
    public async Task<List<LaundryOrder>> MyOrdersAsync() => (await _db.From<OrderRow>().Order("id", Postgrest.Constants.Ordering.Descending).Get()).Models.Select(Map).ToList();
    public Task<List<LaundryOrder>> AllOrdersAsync() => MyOrdersAsync();

    public async Task<List<OrderStageLog>> HistoryAsync(int orderId) =>
        (await _db.From<StageLogRow>().Where(l => l.OrderId == orderId).Order("changed_at", Postgrest.Constants.Ordering.Ascending).Get()).Models
        .Select(l => new OrderStageLog { Id = l.Id, OrderId = l.OrderId, Stage = Enum.Parse<OrderStage>(l.Stage), Note = l.Note, ChangedAt = l.ChangedAt }).ToList();

    public async Task AdvanceAsync(int orderId, string? note)
    {
        var order = await _db.From<OrderRow>().Where(o => o.Id == orderId).Single(); if (order == null) return;
        var next = StageRules.Next(Enum.Parse<OrderStage>(order.CurrentStage)); if (next == null) return;
        order.CurrentStage = next.ToString()!;
        await _db.From<OrderRow>().Update(order);   // admin-only by RLS
        await _db.From<StageLogRow>().Insert(new StageLogRow { OrderId = orderId, Stage = order.CurrentStage, Note = note });
    }
    public async Task MarkCodCollectedAsync(int orderId)
    {
        var order = await _db.From<OrderRow>().Where(o => o.Id == orderId).Single();
        if (order is { PaymentMethod: "COD" }) { order.PaymentStatus = "CodCollected"; await _db.From<OrderRow>().Update(order); }
    }
}
