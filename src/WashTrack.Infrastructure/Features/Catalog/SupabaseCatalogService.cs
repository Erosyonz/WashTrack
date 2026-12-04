
using WashTrack.Application;
using WashTrack.Domain;
using WashTrack.Infrastructure.Models;

namespace WashTrack.Infrastructure.Services;

public class SupabaseCatalogService : ICatalogService
{
    private readonly Supabase.Client _db;

    public SupabaseCatalogService(Supabase.Client db)
    {
        _db = db;
    }

    public async Task<List<LaundryServiceItem>> ActiveServicesAsync()
    {
        var response = await _db
            .From<ServiceRow>()
            .Where(s => s.IsActive == true)
            .Get();

        return response.Models
            .Select(s => new LaundryServiceItem
            {
                Id = s.Id,
                Name = s.Name,
                PricePerUnit = s.PricePerUnit,
                UnitLabel = s.UnitLabel,
                IsActive = s.IsActive
            })
            .ToList();
    }

    public async Task UpdateSlotCapacityAsync(int slotId, int maxBookings)
    {
        var slot = await _db
            .From<SlotRow>()
            .Where(s => s.Id == slotId)
            .Single();

        if (slot == null)
            return;

        slot.MaxBookings = maxBookings;

        await _db.From<SlotRow>().Update(slot);
    }
}
