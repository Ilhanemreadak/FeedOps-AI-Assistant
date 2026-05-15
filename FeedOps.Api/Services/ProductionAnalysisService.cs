using FeedOps.Api.Models;

namespace FeedOps.Api.Services;

public class ProductionSummaryDto
{
    public double TotalPlannedTon { get; set; }
    public double TotalActualTon { get; set; }
    public double DifferenceTon { get; set; }
    public double AchievementPercent { get; set; }
    public List<FactoryStatusDto> FactoriesBelowTarget { get; set; } = [];
    public string HighestDowntimeFactory { get; set; } = "";
    public int HighestDowntimeMin { get; set; }
}

public class FactoryStatusDto
{
    public string Factory { get; set; } = "";
    public string Product { get; set; } = "";
    public double PlannedTon { get; set; }
    public double ActualTon { get; set; }
    public double ShortfallTon { get; set; }
}

public class ProductionAnalysisService(CsvDataService csv)
{
    public ProductionSummaryDto GetSummary()
    {
        var records = csv.LoadProduction();

        double planned = records.Sum(r => r.PlannedTon);
        double actual = records.Sum(r => r.ActualTon);

        var below = records
            .Where(r => r.ActualTon < r.PlannedTon)
            .Select(r => new FactoryStatusDto
            {
                Factory = r.Factory,
                Product = r.Product,
                PlannedTon = r.PlannedTon,
                ActualTon = r.ActualTon,
                ShortfallTon = r.PlannedTon - r.ActualTon
            }).ToList();

        var worst = records.MaxBy(r => r.DowntimeMin)!;

        return new ProductionSummaryDto
        {
            TotalPlannedTon = planned,
            TotalActualTon = actual,
            DifferenceTon = actual - planned,
            AchievementPercent = Math.Round(actual / planned * 100, 1),
            FactoriesBelowTarget = below,
            HighestDowntimeFactory = worst.Factory,
            HighestDowntimeMin = worst.DowntimeMin
        };
    }

    public string ToReadableSummary()
    {
        var s = GetSummary();
        var lines = new List<string>
        {
            $"Toplam planlanan üretim: {s.TotalPlannedTon} ton",
            $"Gerçekleşen üretim: {s.TotalActualTon} ton",
            $"Başarı oranı: %{s.AchievementPercent}",
            $"En uzun duruş: {s.HighestDowntimeFactory} ({s.HighestDowntimeMin} dk)"
        };
        if (s.FactoriesBelowTarget.Count > 0)
        {
            lines.Add("Hedefin altında kalan fabrikalar:");
            foreach (var f in s.FactoriesBelowTarget)
                lines.Add($"  - {f.Factory}: {f.ActualTon}/{f.PlannedTon} ton (eksik: {f.ShortfallTon} ton)");
        }
        else
        {
            lines.Add("Tüm fabrikalar hedefe ulaştı.");
        }
        return string.Join("\n", lines);
    }
}
