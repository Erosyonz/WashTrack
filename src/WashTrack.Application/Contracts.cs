using WashTrack.Domain;
namespace WashTrack.Application;

public record OrderLineSelection(int ServiceId, decimal Quantity);
public record CreateOrderRequest(int TimeSlotId, string PickupAddress, double? PinLatitude, double? PinLongitude, string? Instructions,
    List<OrderLineSelection> Lines, PaymentMethod Method, string? PaymentReference, DateTime? EstimatedReadyAt);
public record ReadyTimeEstimateDto(DateTime ReadyAt, string Level, string Explanation);   // Level: Low / Moderate / High
public record CareSymbolExplanation(string Symbol, string Meaning);
public record FabricCareAnalysisDto(string ImagePath, List<CareSymbolExplanation> Symbols, string Summary);

public interface IAuthService { Task<string?> SignInAsync(string email, string password); Task<string?> SignUpAsync(string fullName, string email, string password); Task SignOutAsync(); UserProfile? CurrentProfile { get; } }
public interface IOrderService { Task<string?> CreateOrderAsync(CreateOrderRequest request); Task<List<LaundryOrder>> MyOrdersAsync(); Task<List<LaundryOrder>> AllOrdersAsync(); decimal CalculateTotal(IEnumerable<OrderLineSelection> lines, IEnumerable<LaundryServiceItem> services); }
public interface ITrackingService { Task<List<OrderStageLog>> HistoryAsync(int orderId); Task AdvanceAsync(int orderId, string? note); Task MarkCodCollectedAsync(int orderId); }
public interface IWorkloadEstimatorService { Task<ReadyTimeEstimateDto> EstimateAsync(int extraMinutes = 0); Task<ShopWorkload> GetWorkloadAsync(); Task SaveWorkloadAsync(ShopWorkload workload); }
public interface IPaymentWalletService { Task<WalletAccount?> MyWalletAsync(); Task<List<WalletTransaction>> MyTransactionsAsync(); Task<string?> TopUpAsync(decimal amount, string provider, string reference); }
public interface IFabricCareAdvisorService { Task<FabricCareAnalysisDto> AnalyzeAsync(byte[] image, string fileName); }

public static class StageRules
{
    public static OrderStage? Next(OrderStage s) => s == OrderStage.Completed ? null : s + 1;
    public static bool IsInQueue(OrderStage s) => s is OrderStage.PickedUp or OrderStage.Washing or OrderStage.Drying or OrderStage.Folding;
}

public interface ICatalogService
{
    Task<List<LaundryServiceItem>> ActiveServicesAsync();
    Task<List<TimeSlot>> OpenSlotsAsync();
    Task UpdateSlotCapacityAsync(int slotId, int maxBookings);
}
