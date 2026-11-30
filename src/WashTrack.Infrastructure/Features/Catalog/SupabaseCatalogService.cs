using WashTrack.Application;
using WashTrack.Domain;
using WashTrack.Infrastructure.Models;

namespace WashTrack.Infrastructure.Services;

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
