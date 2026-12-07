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
        "In the meantime, here is the care symbol guide below. " +
        "If you are not sure, wash cold and gentle, do not use bleach, " +
        "dry on low heat or hang to dry, and iron on a cool setting.";

    private const int MaxPhotoBytes = 10 * 1024 * 1024; // 10 MB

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
            // These messages are already written in plain words for the user.
            return new FabricCareAnalysisDto(
                savedPath,
                CareGuide.All,
                $"{ex.Message} {FallbackAdvice}"
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GEMINI UNEXPECTED ERROR: {ex}");

            return new FabricCareAnalysisDto(
                savedPath,
                CareGuide.All,
                $"We could not reach the AI reader right now. Please try again in a minute. {FallbackAdvice}"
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
        catch (Exception ex)
        {
            Console.WriteLine($"PHOTO SAVE FAILED: {ex.Message}");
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
        {
            Console.WriteLine("GEMINI ERROR: ApiKey is empty.");
            throw new InvalidOperationException(
                "The AI reader is not set up yet. Please tell the shop owner.");
        }

        if (image.Length > MaxPhotoBytes)
            throw new InvalidOperationException(
                "This photo is too big. Please take a smaller photo and try again.");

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

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(
                FriendlyGeminiMessage((int)response.StatusCode, json));

        using var document = JsonDocument.Parse(json);

        if (!document.RootElement.TryGetProperty("candidates", out var candidates)
            || candidates.GetArrayLength() == 0)
        {
            Console.WriteLine($"GEMINI: no candidates returned. Body: {json}");
            throw new InvalidOperationException(
                "The AI reader could not answer this photo. Please try a clearer one.");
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
            throw new InvalidOperationException(
                "The AI reader did not give an answer. Please try again with a clearer photo.");

        return result;
    }

    // Prints Google's real reason in the server log (for you),
    // and returns a plain, friendly sentence (for the user).
    private static string FriendlyGeminiMessage(int statusCode, string json)
    {
        var googleStatus = "";
        var googleMessage = "";

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("error", out var error))
            {
                if (error.TryGetProperty("status", out var s))
                    googleStatus = s.GetString() ?? "";
                if (error.TryGetProperty("message", out var m))
                    googleMessage = m.GetString() ?? "";
            }
        }
        catch
        {
            googleMessage = json.Length > 300 ? json[..300] : json;
        }

        // This is the line to look for in the Render Logs tab.
        Console.WriteLine($"GEMINI ERROR {statusCode} ({googleStatus}): {googleMessage}");

        var lower = googleMessage.ToLowerInvariant();

        if (statusCode == 429)
            return "The AI reader is very busy right now. Please wait a minute and try again.";

        if (lower.Contains("api key") || statusCode == 401)
            return "The AI reader is not set up correctly yet. Please tell the shop owner.";

        if (lower.Contains("location"))
            return "The AI reader is not available from this location right now.";

        if (statusCode == 403)
            return "The AI reader is not allowed to open this right now. Please tell the shop owner.";

        if (lower.Contains("image") || lower.Contains("mime") || lower.Contains("media"))
            return "The AI reader could not open this photo. Please try a clear JPG or PNG photo.";

        if (statusCode == 413 || lower.Contains("too large") || lower.Contains("size"))
            return "This photo is too big. Please take a smaller photo and try again.";

        if (statusCode >= 500)
            return "The AI service is having a problem right now. Please try again in a minute.";

        return "The AI reader could not read this photo. Please try again with a clear photo.";
    }
}