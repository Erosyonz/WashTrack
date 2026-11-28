using WashTrack.Application;
using WashTrack.Domain;
using WashTrack.Infrastructure.Models;

namespace WashTrack.Infrastructure.Services;

public class SupabaseWorkloadEstimatorService : IWorkloadEstimatorService
{
    private readonly Supabase.Client _db;
    public SupabaseWorkloadEstimatorService(Supabase.Client db) => _db = db;

    public async Task<ShopWorkload> GetWorkloadAsync()
    {
        var r = await _db.From<WorkloadRow>().Where(w => w.Id == 1).Single();
        return new ShopWorkload { ActiveWashers = r!.ActiveWashers, ActiveDryers = r.ActiveDryers, BaseTurnaroundMinutes = r.BaseTurnaroundMinutes, OrdersInQueue = r.ActiveOrdersInQueue };
    }
    public async Task SaveWorkloadAsync(ShopWorkload w)
    {
        var r = await _db.From<WorkloadRow>().Where(x => x.Id == 1).Single();
        r!.ActiveWashers = w.ActiveWashers; r.ActiveDryers = w.ActiveDryers; r.BaseTurnaroundMinutes = w.BaseTurnaroundMinutes;
        await _db.From<WorkloadRow>().Update(r);   // admin-only by RLS
    }
    public async Task<ReadyTimeEstimateDto> EstimateAsync(int extraMinutes = 0)
    {
        var w = await GetWorkloadAsync();
        int machines = Math.Max(1, Math.Min(w.ActiveWashers, w.ActiveDryers));
        int roundsAhead = (int)Math.Ceiling(w.OrdersInQueue / (double)machines);   // each full round of machines adds about an hour
        var readyAt = DateTime.Now.AddMinutes(w.BaseTurnaroundMinutes + roundsAhead * 60 + extraMinutes);
        string level = w.OrdersInQueue <= 3 ? "Low" : w.OrdersInQueue <= 8 ? "Moderate" : "High";
        string day = readyAt.Date == DateTime.Today ? "Today" : readyAt.ToString("ddd, MMM d");
        return new(readyAt, level, $"{level} shop workload: {w.OrdersInQueue} active batches ahead, {machines} machine pairs running. Estimated ready by {day}, {readyAt:h:mm tt}.");
    }
}

public class SupabasePaymentWalletService : IPaymentWalletService
{
    private readonly Supabase.Client _db; private readonly IAuthService _auth;
    public SupabasePaymentWalletService(Supabase.Client db, IAuthService auth) { _db = db; _auth = auth; }

    public async Task<WalletAccount?> MyWalletAsync()
    {
        var me = _auth.CurrentProfile; if (me == null) return null;
        var r = await _db.From<WalletRow>().Where(w => w.UserId == me.Id).Single();
        return r == null ? null : new WalletAccount { Id = r.Id, UserId = r.UserId, Balance = r.Balance };
    }
    public async Task<List<WalletTransaction>> MyTransactionsAsync()
    {
        var wallet = await MyWalletAsync(); if (wallet == null) return new();
        var rows = await _db.From<WalletTransactionRow>().Where(t => t.WalletId == wallet.Id).Order("created_at", Postgrest.Constants.Ordering.Descending).Get();
        return rows.Models.Select(t => new WalletTransaction { Id = t.Id, Type = t.Type, Provider = t.Provider, Amount = t.Amount, ReferenceCode = t.ReferenceCode, CreatedAt = t.CreatedAt }).ToList();
    }
    public async Task<string?> TopUpAsync(decimal amount, string provider, string reference)
    {
        if (amount <= 0) return "Enter an amount above zero.";
        if (string.IsNullOrWhiteSpace(reference)) return "Enter the payment reference number.";
        try { await _db.Rpc("wallet_apply", new Dictionary<string, object> { ["p_amount"] = amount, ["p_type"] = "TopUp", ["p_provider"] = provider, ["p_ref"] = reference }); return null; }
        catch (Exception ex) { return ex.Message; }
    }
}

public class SupabaseCatalogService : ICatalogService
{
    private readonly Supabase.Client _db;
    public SupabaseCatalogService(Supabase.Client db) => _db = db;
    public async Task<List<LaundryServiceItem>> ActiveServicesAsync() =>
        (await _db.From<ServiceRow>().Where(s => s.IsActive == true).Get()).Models
        .Select(s => new LaundryServiceItem { Id = s.Id, Name = s.Name, PricePerUnit = s.PricePerUnit, UnitLabel = s.UnitLabel, IsActive = s.IsActive }).ToList();
    public async Task<List<TimeSlot>> OpenSlotsAsync() =>
        (await _db.From<SlotRow>().Where(s => s.SlotDate >= DateTime.Today).Order("slot_date", Postgrest.Constants.Ordering.Ascending).Get()).Models
        .Select(s => new TimeSlot { Id = s.Id, SlotDate = DateOnly.FromDateTime(s.SlotDate), WindowLabel = s.WindowLabel, MaxBookings = s.MaxBookings, CurrentBookings = s.CurrentBookings }).ToList();
    public async Task UpdateSlotCapacityAsync(int slotId, int maxBookings)
    {
        var r = await _db.From<SlotRow>().Where(s => s.Id == slotId).Single(); if (r == null) return;
        r.MaxBookings = maxBookings; await _db.From<SlotRow>().Update(r);   // admin-only by RLS
    }
}
