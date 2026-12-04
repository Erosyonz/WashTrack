using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using WashTrack.Application;

namespace WashTrack.Infrastructure.Services;

public class GeminiSettings
{
    public string ApiKey { get; set; } = "";
    public string Model { get; set; } = "gemini-2.5-flash";
}

public class SupabaseFabricCareAdvisorService : IFabricCareAdvisorService
{
    private const string AdvisorInstructions =
        "You are a laundry-care assistant for staff at a laundry shop. " +
        "The staff member sends a photo of a garment, a fabric, a care label, or a stain. " +
        "Explain in simple, plain language. Do not use markdown or bullet symbols. " +
        "Use these headings written as plain text, each followed by short lines: " +
        "What I see, Best wash settings, Drying, Ironing, Watch out. " +
        "If the photo shows a care label, explain each symbol in plain words. " +
        "If the photo is unclear or not about laundry, say so and ask for a clearer photo. " +
        "You are making an educated guess from a photo, so say when you are unsure " +
        "and remind staff to check the garment's care label. Keep the answer under 200 words.";

    private const string FallbackAdvice =
        "Here is the full symbol guide instead. When unsure: wash cold and gentle, no bleach, low heat or air dry, cool iron.";

    private readonly Supabase.Client _db;
    private readonly IAuthService _auth;
    private readonly HttpClient _http;
    private readonly GeminiSettings _settings;

    public SupabaseFabricCareAdvisorService(
        Supabase.Client db,
        IAuthService auth,
        HttpClient http,
        GeminiSettings settings)
    {
        _db = db;
        _auth = auth;
        _http = http;
        _settings = settings;
    }

    
public async Task<FabricCareAnalysisDto> AnalyzeAsync(byte[] image, string fileName)
{
    var savedPath = await TrySavePhotoAsync(image, fileName);

    try
    {
        var explanation = await AskGeminiAsync(image, GetMediaType(fileName));

        return new FabricCareAnalysisDto(
            savedPath,
            new List<CareSymbolExplanation>(),
            explanation
        );
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Gemini error: {ex.Message}");

        return new FabricCareAnalysisDto(
            savedPath,
            CareGuide.All,
            $"{ex.Message} {FallbackAdvice}"
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected Gemini error: {ex}");

        return new FabricCareAnalysisDto(
            savedPath,
            CareGuide.All,
            $"The AI reader could not be reached right now. {FallbackAdvice}"
        );
    }
}


    // Saving the photo is a bonus. If it fails, the AI answer should still work.
    private async Task<string> TrySavePhotoAsync(byte[] image, string fileName)
    {
        try
        {
            // Folder per user, matches the storage policy.
            var path = $"{_auth.CurrentProfile!.Id}/{Guid.NewGuid()}{Path.GetExtension(fileName)}";
            await _db.Storage.From("care-labels").Upload(image, path);
            return path;
        }
        catch
        {
            return "";
        }
    }

    private static string GetMediaType(string fileName) =>
        Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".heic" => "image/heic",
            ".heif" => "image/heif",
            _ => "image/jpeg"
        };

    private async Task<string> AskGeminiAsync(byte[] image, string mediaType)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            throw new InvalidOperationException("The AI reader is not set up yet.");

        var body = new
        {
            system_instruction = new
            {
                parts = new object[] { new { text = AdvisorInstructions } }
            },
            contents = new object[]
            {
                new
                {
                    role = "user",
                    parts = new object[]
                    {
                        new
                        {
                            inline_data = new
                            {
                                mime_type = mediaType,
                                data = Convert.ToBase64String(image)
                            }
                        },
                        new { text = "Explain what this is and how to wash it." }
                    }
                }
            },
            generationConfig = new { maxOutputTokens = 2048 }
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"v1beta/models/{_settings.Model}:generateContent");
        request.Headers.Add("x-goog-api-key", _settings.ApiKey);
        request.Content = JsonContent.Create(body);

        using var response = await _http.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();

        if ((int)response.StatusCode == 429)
            throw new InvalidOperationException(
                "The free AI limit was reached for now. Please wait a minute and try again.");

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(
                $"The AI reader had a problem (code {(int)response.StatusCode}).");

        using var document = JsonDocument.Parse(json);

        if (!document.RootElement.TryGetProperty("candidates", out var candidates)
            || candidates.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(
                "The AI reader could not answer this photo. Try a clearer one.");
        }

        var answer = new StringBuilder();

        if (candidates[0].TryGetProperty("content", out var content)
            && content.TryGetProperty("parts", out var parts))
        {
            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var text))
                    answer.AppendLine(text.GetString());
            }
        }

        var result = answer.ToString().Trim();

        if (result.Length == 0)
            throw new InvalidOperationException("The AI reader did not return an answer.");

        return result;
    }
}