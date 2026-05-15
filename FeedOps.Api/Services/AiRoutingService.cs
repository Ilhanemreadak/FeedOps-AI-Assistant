using System.Diagnostics;
using System.Globalization;
using FeedOps.Api.Models;

namespace FeedOps.Api.Services;

public class AiRoutingService(
    ProductionAnalysisService production,
    InventoryAnalysisService inventory,
    ShipmentAnalysisService shipment,
    QualityAnalysisService quality,
    OllamaService ollama,
    PromptInjectionDetectorService injectionDetector,
    OutputValidationService outputValidator,
    SensitiveDataMaskingService masking,
    AiAuditLogService auditLog)
{
    private static readonly CultureInfo TurkishCulture = new("tr-TR");

    // All keywords that indicate an operational/domain question
    private static readonly string[] _domainKeywords =
    [
        // production
        "üretim", "fabrika", "hedef", "production", "ton",
        // inventory
        "stok", "kritik", "hammadde", "inventory", "malzeme",
        // shipment
        "sevkiyat", "gecikme", "bayi", "shipment", "teslimat",
        // quality
        "kalite", "parti", "batch", "quality", "protein", "nem",
        // general operational (route to summary, not blocked)
        "özet", "summary", "durum", "rapor", "risk", "öncelik",
        "aksiyon", "operasyon", "analiz", "genel", "bugün",
        "nedir", "neler", "nasıl", "hangi", "var mi", "var mı"
    ];

    public async Task<AiAskResponse> HandleAsync(string question)
    {
        var sw = Stopwatch.StartNew();

        // 1. Injection check
        var (isBlocked, blockReason) = injectionDetector.Check(question);
        if (isBlocked)
        {
            auditLog.Log(question, "SecurityValidation", true, blockReason, false, false, sw.ElapsedMilliseconds);
            return Blocked(question, "Bu istek güvenlik nedeniyle işlenemiyor.", "SecurityValidation", blockReason!);
        }

        // 2. Domain check
        var qLower = question.ToLower(TurkishCulture);
        if (!_domainKeywords.Any(qLower.Contains))
        {
            auditLog.Log(question, "DomainValidation", true, "OutOfDomain", false, false, sw.ElapsedMilliseconds);
            return Blocked(question,
                "Bu asistan yalnızca üretim, stok, sevkiyat ve kalite operasyonlarıyla ilgili soruları yanıtlar.",
                "DomainValidation", "OutOfDomain");
        }

        // 3. Route to analysis context
        string context;
        string source;

        if (ContainsAny(qLower, "stok", "kritik", "hammadde", "inventory", "malzeme"))
        {
            context = inventory.ToReadableSummary();
            source = "inventory";
        }
        else if (ContainsAny(qLower, "üretim", "fabrika", "hedef", "production", "ton"))
        {
            context = production.ToReadableSummary();
            source = "production";
        }
        else if (ContainsAny(qLower, "sevkiyat", "gecikme", "bayi", "shipment", "teslimat"))
        {
            context = shipment.ToReadableSummary();
            source = "shipment";
        }
        else if (ContainsAny(qLower, "kalite", "parti", "batch", "quality", "protein", "nem"))
        {
            context = quality.ToReadableSummary();
            source = "quality";
        }
        else
        {
            // General operational question → full summary
            context = string.Join("\n\n",
                production.ToReadableSummary(),
                inventory.ToReadableSummary(),
                shipment.ToReadableSummary(),
                quality.ToReadableSummary());
            source = "all";
        }

        // 4. Ollama
        var llmAnswer = await ollama.AskAsync(context, question);
        bool usedOllama = llmAnswer is not null;

        // 5. Output validation
        var fallback = BuildFallback(source, context);
        var (finalAnswer, usedFallback) = outputValidator.Validate(llmAnswer, fallback);

        // 6. Audit
        auditLog.Log(question, source, false, null, usedOllama, usedFallback, sw.ElapsedMilliseconds);

        return new AiAskResponse
        {
            Question = masking.Mask(question),
            Answer = finalAnswer,
            Source = source,
            Blocked = false,
            BlockReason = null,
            UsedOllama = usedOllama,
            UsedFallback = usedFallback
        };
    }

    private AiAskResponse Blocked(string question, string answer, string source, string blockReason) =>
        new()
        {
            Question = masking.Mask(question),
            Answer = answer,
            Source = source,
            Blocked = true,
            BlockReason = blockReason,
            UsedOllama = false,
            UsedFallback = false
        };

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
