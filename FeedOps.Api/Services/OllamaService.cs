using System.Text;
using System.Text.Json;

namespace FeedOps.Api.Services;

public class OllamaService
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;
    private readonly string _model;

    public OllamaService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _baseUrl = config["Ollama:BaseUrl"] ?? "http://localhost:11434";
        _model = config["Ollama:Model"] ?? "llama3.1";
        int timeout = int.TryParse(config["Ollama:TimeoutSeconds"], out var t) ? t : 10;
        _http.Timeout = TimeSpan.FromSeconds(timeout);
    }

    public async Task<string?> AskAsync(string context, string question)
    {
        var prompt = $"""
            Aşağıdaki operasyonel veri özetine dayanarak soruyu kısa ve iş dostu bir Türkçeyle yanıtla.
            Teknik jargon kullanma. Sadece özet ve öneri ver.

            Veri:
            {context}

            Soru: {question}
            """;

        var body = JsonSerializer.Serialize(new
        {
            model = _model,
            prompt,
            stream = false
        });

        try
        {
            var response = await _http.PostAsync(
                $"{_baseUrl}/api/generate",
                new StringContent(body, Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("response").GetString();
        }
        catch
        {
            return null;
        }
    }
}
