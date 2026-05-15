using FeedOps.Api.Models;

namespace FeedOps.Api.Services;

public class AiRoutingService(
    ProductionAnalysisService production,
    InventoryAnalysisService inventory,
    ShipmentAnalysisService shipment,
    QualityAnalysisService quality,
    OllamaService ollama)
{
    public async Task<AiAskResponse> HandleAsync(string question)
    {
        var q = question.ToLowerInvariant();

        string context;
        string source;

        if (ContainsAny(q, "stok", "kritik", "hammadde", "inventory", "malzeme"))
        {
            context = inventory.ToReadableSummary();
            source = "inventory";
        }
        else if (ContainsAny(q, "üretim", "fabrika", "hedef", "production", "ton"))
        {
            context = production.ToReadableSummary();
            source = "production";
        }
        else if (ContainsAny(q, "sevkiyat", "gecikme", "bayi", "shipment", "teslimat"))
        {
            context = shipment.ToReadableSummary();
            source = "shipment";
        }
        else if (ContainsAny(q, "kalite", "parti", "batch", "quality", "protein", "nem"))
        {
            context = quality.ToReadableSummary();
            source = "quality";
        }
        else
        {
            context = string.Join("\n\n",
                production.ToReadableSummary(),
                inventory.ToReadableSummary(),
                shipment.ToReadableSummary(),
                quality.ToReadableSummary());
            source = "all";
        }

        var aiAnswer = await ollama.AskAsync(context, question);
        bool usedAi = aiAnswer is not null;

        return new AiAskResponse
        {
            Question = question,
            Answer = aiAnswer ?? BuildFallback(source, context),
            Source = source,
            UsedAi = usedAi
        };
    }

    private static bool ContainsAny(string text, params string[] keywords) =>
        keywords.Any(text.Contains);

    private static string BuildFallback(string source, string context)
    {
        var header = source switch
        {
            "inventory" => "Stok Durumu Özeti",
            "production" => "Üretim Durumu Özeti",
            "shipment" => "Sevkiyat Durumu Özeti",
            "quality" => "Kalite Durumu Özeti",
            _ => "Genel Operasyonel Özet"
        };
        return $"[{header}]\n\n{context}\n\n(Not: Yapay zeka motoru şu anda çevrimdışı. Yukarıdaki özet otomatik olarak oluşturulmuştur.)";
    }
}
