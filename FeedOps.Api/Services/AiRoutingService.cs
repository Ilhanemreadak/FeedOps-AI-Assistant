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

    private static readonly string[] _capabilityKeywords =
    [
        "ne yapabilirsin", "yeteneklerin", "nasıl yardımcı",
        "hangi soruları", "yardım", "help", "capabilities",
        "what can you do", "bu sistem ne", "nasıl çalış",
        "örnek soru", "ne işe yarar", "hakkında bilgi ver"
    ];

    private static readonly string[] _inventoryKeywords =
    [
        "stok", "kritik", "hammadde", "inventory", "malzeme",
        "soya", "mısır", "arpa", "buğday", "premix",
        "satınalma", "tüketim", "gün kaldı", "balık unu",
        "kepek", "melas", "kanola", "pamuk", "mineral", "vitamin"
    ];

    private static readonly string[] _productionKeywords =
    [
        "üretim", "fabrika", "hedef", "production", "ton",
        "planlanan", "gerçekleşen", "performans", "sapma",
        "duruş", "downtime", "piliç", "buzağı", "kuzu",
        "büyükbaş", "küçükbaş", "kanatlı", "civciv", "etlik"
    ];

    private static readonly string[] _shipmentKeywords =
    [
        "sevkiyat", "gecikme", "bayi", "shipment", "teslimat",
        "şehir", "dealer", "delayed", "zamanında", "on time",
        "teslim", "lojistik", "nakliye"
    ];

    private static readonly string[] _qualityKeywords =
    [
        "kalite", "parti", "batch", "quality", "protein",
        "nem", "moisture", "uyarı", "riskli", "warning",
        "test", "analiz", "numune"
    ];

    private static readonly string[] _summaryKeywords =
    [
        "özet", "summary", "durum", "rapor", "risk",
        "aksiyon", "genel", "yönetici", "öncelikli",
        "operasyon", "bugün", "nedir", "neler", "nasıl",
        "hangi", "var mı", "kaç", "tüm", "genel"
    ];

    private const string CapabilityAnswer =
        """
        Ben üretim, stok, sevkiyat ve kalite operasyonları için tasarlanmış bir yapay zeka operasyon asistanıyım.

        Yapabileceklerim:
        • Kritik hammadde stoklarını listeleme ve günlük tüketim hesabı
        • Üretim hedef sapmalarını fabrika ve ürün bazında özetleme
        • Geciken sevkiyatları bayi ve şehir bazında raporlama
        • Kalite uyarılarını parti ve ürün bazında açıklama
        • Genel operasyon özeti ve yönetici raporu çıkarma

        Örnek sorular:
        "Bugün kritik stok var mı?" · "Üretim hedefinin altında kalan fabrikalar?" · "Geciken sevkiyatlar?" · "Kalite uyarısı olan partiler?" · "Genel operasyon özeti ver"

        Bu demo lokal CSV verileriyle çalışmaktadır. Production ortamında Amazon S3, RDS, Bedrock, Lambda/EKS ve CloudWatch gibi AWS servisleriyle ölçeklenebilir.
        """;

    public async Task<AiAskResponse> HandleAsync(string question)
    {
        var sw = Stopwatch.StartNew();
        var qLower = question.ToLower(TurkishCulture);

        // 1. Capability check (before injection/domain — never blocked)
        if (_capabilityKeywords.Any(qLower.Contains))
        {
            auditLog.Log(question, "Capabilities", false, null, false, false, sw.ElapsedMilliseconds);
            return new AiAskResponse
            {
                Question = masking.Mask(question),
                Answer = CapabilityAnswer,
                Source = "Capabilities",
                Blocked = false,
                BlockReason = null,
                UsedOllama = false,
                UsedFallback = false
            };
        }

        // 2. Injection check
        var (isBlocked, blockReason) = injectionDetector.Check(question);
        if (isBlocked)
        {
            auditLog.Log(question, "SecurityValidation", true, blockReason, false, false, sw.ElapsedMilliseconds);
            return Blocked(question, "Bu istek güvenlik nedeniyle işlenemiyor.", "SecurityValidation", blockReason!);
        }

        // 3. Domain check — all operational keywords combined
        bool inDomain = _inventoryKeywords.Any(qLower.Contains)
            || _productionKeywords.Any(qLower.Contains)
            || _shipmentKeywords.Any(qLower.Contains)
            || _qualityKeywords.Any(qLower.Contains)
            || _summaryKeywords.Any(qLower.Contains);

        if (!inDomain)
        {
            auditLog.Log(question, "DomainValidation", true, "OutOfDomain", false, false, sw.ElapsedMilliseconds);
            return Blocked(question,
                "Bu asistan yalnızca üretim, stok, sevkiyat ve kalite operasyonlarıyla ilgili soruları yanıtlar.",
                "DomainValidation", "OutOfDomain");
        }

        // 4. Route to analysis context
        string context;
        string source;

        if (_inventoryKeywords.Any(qLower.Contains))
        {
            context = inventory.ToReadableSummary();
            source = "inventory";
        }
        else if (_productionKeywords.Any(qLower.Contains))
        {
            context = production.ToReadableSummary();
            source = "production";
        }
        else if (_shipmentKeywords.Any(qLower.Contains))
        {
            context = shipment.ToReadableSummary();
            source = "shipment";
        }
        else if (_qualityKeywords.Any(qLower.Contains))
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

        // 5. Ollama
        var llmAnswer = await ollama.AskAsync(context, question);
        bool usedOllama = llmAnswer is not null;

        // 6. Output validation
        var fallback = BuildFallback(source, context);
        var (finalAnswer, usedFallback) = outputValidator.Validate(llmAnswer, fallback);

        // 7. Audit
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

    private static string BuildFallback(string source, string context)
    {
        var header = source switch
        {
            "inventory"  => "Stok Durumu Özeti",
            "production" => "Üretim Durumu Özeti",
            "shipment"   => "Sevkiyat Durumu Özeti",
            "quality"    => "Kalite Durumu Özeti",
            _            => "Genel Operasyonel Özet"
        };
        return $"[{header}]\n\n{context}\n\n(Not: Yapay zeka motoru şu anda çevrimdışı. Yukarıdaki özet otomatik olarak oluşturulmuştur.)";
    }
}
