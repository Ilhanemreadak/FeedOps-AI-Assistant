using FeedOps.Api.Models;

namespace FeedOps.Api.Services;

public class QualityWarningItemDto
{
    public string BatchNo { get; set; } = "";
    public string Product { get; set; } = "";
    public double ProteinRate { get; set; }
    public double MoistureRate { get; set; }
    public string Explanation { get; set; } = "";
}

public class QualityWarningsDto
{
    public List<QualityWarningItemDto> Warnings { get; set; } = [];
    public int WarningCount { get; set; }
    public List<string> AffectedProducts { get; set; } = [];
}

public class QualityAnalysisService(CsvDataService csv)
{
    public QualityWarningsDto GetWarnings()
    {
        var records = csv.LoadQuality();
        var warnings = records.Where(r => r.Result == "Warning").ToList();

        return new QualityWarningsDto
        {
            Warnings = warnings.Select(r => new QualityWarningItemDto
            {
                BatchNo = r.BatchNo,
                Product = r.Product,
                ProteinRate = r.ProteinRate,
                MoistureRate = r.MoistureRate,
                Explanation = BuildExplanation(r)
            }).ToList(),
            WarningCount = warnings.Count,
            AffectedProducts = warnings.Select(r => r.Product).Distinct().ToList()
        };
    }

    private static string BuildExplanation(QualityRecord r)
    {
        var issues = new List<string>();
        if (r.ProteinRate < 16)
            issues.Add($"protein oranı düşük (%{r.ProteinRate})");
        if (r.MoistureRate > 14)
            issues.Add($"nem oranı yüksek (%{r.MoistureRate})");
        return issues.Count > 0
            ? string.Join(", ", issues)
            : "kalite parametresi eşik değeri dışında";
    }

    public string ToReadableSummary()
    {
        var result = GetWarnings();
        if (result.WarningCount == 0)
            return "Bugün tüm kalite testleri başarıyla geçti. Herhangi bir uyarı bulunmuyor.";

        var lines = new List<string>
        {
            $"Toplam {result.WarningCount} parti kalite uyarısı aldı.",
            $"Etkilenen ürünler: {string.Join(", ", result.AffectedProducts)}"
        };
        foreach (var w in result.Warnings)
            lines.Add($"  - Parti {w.BatchNo} ({w.Product}): {w.Explanation}");

        return string.Join("\n", lines);
    }
}
