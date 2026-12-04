using WashTrack.Domain;
namespace WashTrack.Application;

public interface ITrackingService
{
    Task<List<OrderStageLog>> HistoryAsync(int orderId);
    Task AdvanceAsync(int orderId, string? note);
    Task MarkCodCollectedAsync(int orderId);
}
