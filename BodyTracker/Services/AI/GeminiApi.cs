using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace BodyTracker.Services.AI;

public static class GeminiApi
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(120)
    };

    private const string ModelName = "gemini-2.5-flash";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private static readonly Regex InvisibleCharacters = new(
        @"[\u200B-\u200D\u2060\uFEFF]",
        RegexOptions.Compiled);

    private static readonly Regex RepeatedWhitespace = new(
        @"[^\S\r\n]+",
        RegexOptions.Compiled);

    private static readonly Regex RepeatedNewlines = new(
        @"\n{3,}",
        RegexOptions.Compiled);

    /// <summary>
    /// Analysiert Produktdaten token-optimiert, recherchiert via Google-Suche und liefert JSON.
    /// </summary>
    //public static async Task<string> GetCronometerJsonFromProductAsync(
    //    ProductNutritionInput product,
    //    CancellationToken cancellationToken = default)
    //{
    //    ArgumentNullException.ThrowIfNull(product);

    //    if (string.IsNullOrWhiteSpace(product.ProductName) ||
    //        string.IsNullOrWhiteSpace(product.Manufacturer))
    //    {
    //        throw new ArgumentException(
    //            "Produktname und Hersteller müssen angegeben werden.",
    //            nameof(product));
    //    }

    //    string productName = CleanText(product.ProductName);
    //    string manufacturer = CleanText(product.Manufacturer);
    //    string ingredients = CleanText(product.Ingredients);
    //    string nutritionText = CleanText(product.NutritionText);

    //    if (ingredients.Length == 0 && nutritionText.Length == 0)
    //    {
    //        throw new ArgumentException(
    //            "Bitte Zutaten oder Nährwertangaben eingeben.",
    //            nameof(product));
    //    }

    //    string apiKey =
    //        Environment.GetEnvironmentVariable("GEMINI_API_KEY")
    //        ?? throw new InvalidOperationException(
    //            "Die Umgebungsvariable GEMINI_API_KEY fehlt.");

    //    string endpoint =
    //        $"https://generativelanguage.googleapis.com/v1beta/" +
    //        $"models/{ModelName}:generateContent";

    //    // Token-optimierter System-Prompt (stark komprimiert)
    //    const string instructions = """
    //        Extrahiere strukturierte Cronometer-Daten als JSON. Nutze Google-Suche für Recherche.
    //        Regeln:
    //        - Keine Annahmen/Erfindungen. Unbekannte numerische Werte = null.
    //        - Zahlen als numerische Typen (keine Strings). Energie in kJ/kcal, Cholesterin in mg, Rest in g bzw. Standardeinheit.
    //        - basis: "100g", "100ml" oder "unbekannt".
    //        - Antworte NUR als valides JSON in exakt dieser Struktur:
    //        {
    //          "productName": "string", "manufacturer": "string", "ingredients": "string", "basis": "string",
    //          "nutrition": {"energyKj":null,"energyKcal":null,"fat":null,"saturatedFat":null,"monounsaturatedFat":null,"polyunsaturatedFat":null,"carbohydrates":null,"sugar":null,"fiber":null,"protein":null,"salt":null,"cholesterolMg":null,"water":null},
    //          "vitamins": {}, "minerals": {}, "aminoAcids": {}, "allergens": [],
    //          "sources": [{"title": "string", "url": "string", "fields": ["string"]}],
    //          "warnings": [], "missingFields": []
    //        }
    //        """;

    //    var input = new
    //    {
    //        productName,
    //        manufacturer,
    //        ingredients,
    //        nutritionText
    //    };

    //    string inputJson = JsonSerializer.Serialize(input);

    //    var requestBody = new
    //    {
    //        systemInstruction = new
    //        {
    //            parts = new[] { new { text = instructions } }
    //        },
    //        contents = new[]
    //        {
    //            new
    //            {
    //                role = "user",
    //                parts = new[] { new { text = inputJson } }
    //            }
    //        },
    //        tools = new object[]
    //        {
    //            new { google_search = new { } }
    //        },
    //        generationConfig = new
    //        {
    //            responseMimeType = "application/json",
    //            temperature = 0
    //        }
    //    };

    //    using var request = new HttpRequestMessage(
    //        HttpMethod.Post, endpoint);

    //    request.Headers.Add("x-goog-api-key", apiKey);

    //    request.Content = new StringContent(
    //        JsonSerializer.Serialize(requestBody),
    //        Encoding.UTF8,
    //        "application/json");

    //    using HttpResponseMessage response =
    //        await HttpClient.SendAsync(request, cancellationToken);

    //    string responseContent =
    //        await response.Content.ReadAsStringAsync(cancellationToken);

    //    if (!response.IsSuccessStatusCode)
    //    {
    //        throw new HttpRequestException(
    //            $"Gemini-API-Fehler ({(int)response.StatusCode}): {responseContent}");
    //    }

    //    using JsonDocument document =
    //        JsonDocument.Parse(responseContent);

    //    JsonElement root = document.RootElement;

    //    if (!root.TryGetProperty("candidates", out JsonElement candidates) ||
    //        candidates.GetArrayLength() == 0)
    //    {
    //        throw new InvalidOperationException(
    //            "Gemini hat kein Ergebnis zurückgegeben.");
    //    }

    //    JsonElement candidate = candidates[0];

    //    if (candidate.TryGetProperty("finishReason", out JsonElement finishReason) &&
    //        finishReason.GetString() == "MAX_TOKENS")
    //    {
    //        throw new InvalidOperationException(
    //            "Die Gemini-Antwort wurde abgeschnitten.");
    //    }

    //    JsonElement parts = candidate
    //        .GetProperty("content")
    //        .GetProperty("parts");

    //    string jsonText = string.Join(
    //        "",
    //        parts.EnumerateArray()
    //            .Where(p => p.TryGetProperty("text", out _))
    //            .Select(p => p.GetProperty("text").GetString() ?? ""));

    //    if (string.IsNullOrWhiteSpace(jsonText))
    //    {
    //        throw new InvalidOperationException(
    //            "Gemini hat keinen JSON-Text geliefert.");
    //    }

    //    using JsonDocument resultDocument =
    //        JsonDocument.Parse(jsonText);

    //    var sources = new System.Collections.Generic.List<object>();

    //    if (candidate.TryGetProperty("groundingMetadata", out JsonElement grounding) &&
    //        grounding.TryGetProperty("groundingChunks", out JsonElement chunks))
    //    {
    //        foreach (JsonElement chunk in chunks.EnumerateArray())
    //        {
    //            if (!chunk.TryGetProperty("web", out JsonElement web))
    //                continue;

    //            string url = web.TryGetProperty("uri", out JsonElement u) ? u.GetString() ?? "" : "";
    //            string title = web.TryGetProperty("title", out JsonElement t) ? t.GetString() ?? "" : "";

    //            if (Uri.TryCreate(url, UriKind.Absolute, out Uri? parsedUri) &&
    //                (parsedUri.Scheme == Uri.UriSchemeHttp ||
    //                 parsedUri.Scheme == Uri.UriSchemeHttps))
    //            {
    //                sources.Add(new { title, url });
    //            }
    //        }
    //    }

    //    var finalResult = new
    //    {
    //        product = resultDocument.RootElement.Clone(),
    //        researchSources = sources
    //    };

    //    return JsonSerializer.Serialize(finalResult, JsonOptions);
    //}

    private static string CleanText(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        string text = input.Normalize(NormalizationForm.FormC);

        text = InvisibleCharacters.Replace(text, "");

        text = text.Replace("\r\n", "\n")
                   .Replace('\r', '\n')
                   .Replace('\u0085', '\n')
                   .Replace('\u2028', '\n')
                   .Replace('\u2029', '\n')
                   .Replace('\u00A0', ' ')
                   .Replace('\u202F', ' ');

        text = new string(text.Where(c =>
            !char.IsControl(c) || c == '\n' || c == '\t').ToArray());

        text = string.Join(
            "\n",
            text.Split('\n')
                .Select(line =>
                    RepeatedWhitespace.Replace(line, " ").Trim())
                .Where(line => line.Length > 0));

        return RepeatedNewlines.Replace(text, "\n\n").Trim();
    }
}