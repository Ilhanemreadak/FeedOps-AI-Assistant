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
    public int TotalBatches { get; set; }
    public double WarningRate { get; set; }
    public List<string> AffectedProducts { get; set; } = [];
    public List<string> RepeatedWarningProducts { get; set; } = [];
}

public class QualityAnalysisService(CsvDataService csv)
{
    public QualityWarningsDto GetWarnings()
    {
        var records = csv.LoadQuality();
        var warnings = records.Where(r => r.Result == "Warning").ToList();

        var repeatedProducts = warnings
            .GroupBy(r => r.Product)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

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
            TotalBatches = records.Count,
            WarningRate = records.Count > 0
                ? Math.Round((double)warnings.Count / records.Count * 100, 1)
                : 0,
            AffectedProducts = warnings.Select(r => r.Product).Distinct().ToList(),
            RepeatedWarningProducts = repeatedProducts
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
        var lines = new List<string>
        {
            $"Toplam {result.TotalBatches} parti test edildi, {result.WarningCount} uyarı (%{result.WarningRate})"
        };

        if (result.WarningCount == 0)
        {
            lines.Add("Tüm kalite testleri başarıyla geçti.");
        }
        else
        {
            lines.Add($"Uyarı alan ürünler: {string.Join(", ", result.AffectedProducts)}");
            if (result.RepeatedWarningProducts.Count > 0)
                lines.Add($"Tekrarlayan uyarı: {string.Join(", ", result.RepeatedWarningProducts)}");
            foreach (var w in result.Warnings)
                lines.Add($"  - Parti {w.BatchNo} ({w.Product}): {w.Explanation}");
        }
        return string.Join("\n", lines);
    }
}
