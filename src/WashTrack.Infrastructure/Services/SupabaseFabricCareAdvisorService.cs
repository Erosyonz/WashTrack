using WashTrack.Application;

namespace WashTrack.Infrastructure.Services;

public class SupabaseFabricCareAdvisorService : IFabricCareAdvisorService
{
    private readonly Supabase.Client _db; private readonly IAuthService _auth;
    public SupabaseFabricCareAdvisorService(Supabase.Client db, IAuthService auth) { _db = db; _auth = auth; }

    public async Task<FabricCareAnalysisDto> AnalyzeAsync(byte[] image, string fileName)
    {
        string path = $"{_auth.CurrentProfile!.Id}/{Guid.NewGuid()}{Path.GetExtension(fileName)}";   // folder per user, matches the storage policy
        await _db.Storage.From("care-labels").Upload(image, path);
        // AI vision hook: send `image` to your vision API here and turn its answer into symbol explanations.
        // Built-in decoder below keeps the screen working without an API key.
        return new FabricCareAnalysisDto(path, CareGuide.All,
            "Photo saved. Without the AI reader, here is the full symbol guide. When unsure: wash cold and gentle, no bleach, low heat or air dry, cool iron.");
    }
}
