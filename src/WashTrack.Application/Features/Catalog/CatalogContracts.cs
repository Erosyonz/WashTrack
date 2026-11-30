using WashTrack.Domain;
namespace WashTrack.Application;

public interface ICatalogService
{
    Task<List<LaundryServiceItem>> ActiveServicesAsync();
    Task<List<TimeSlot>> OpenSlotsAsync();
    Task UpdateSlotCapacityAsync(int slotId, int maxBookings);
}
