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

