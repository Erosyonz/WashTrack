using WashTrack.Domain;
namespace WashTrack.Application;

public record CareSymbolExplanation(string Symbol, string Meaning);
public record FabricCareAnalysisDto(string ImagePath, List<CareSymbolExplanation> Symbols, string Summary);
public interface IFabricCareAdvisorService
{
    Task<FabricCareAnalysisDto> AnalyzeAsync(byte[] image, string fileName);
}
