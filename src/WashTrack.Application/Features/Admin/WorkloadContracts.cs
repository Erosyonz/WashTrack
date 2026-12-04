using WashTrack.Domain;
namespace WashTrack.Application;

public record ReadyTimeEstimateDto(DateTime ReadyAt, string Level, string Explanation);
public interface IWorkloadEstimatorService
{
    Task<ReadyTimeEstimateDto> EstimateAsync(int extraMinutes = 0);
    Task<ShopWorkload> GetWorkloadAsync();
    Task SaveWorkloadAsync(ShopWorkload workload);
}
