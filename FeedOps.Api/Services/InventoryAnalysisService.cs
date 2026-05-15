using FeedOps.Api.Models;

namespace FeedOps.Api.Services;

public class InventoryItemDto
{
    public string Material { get; set; } = "";
    public double CurrentStockTon { get; set; }
    public double MinStockTon { get; set; }
    public double DaysRemaining { get; set; }
    public string RiskLevel { get; set; } = "";
}

public class InventoryCriticalDto
{
    public List<InventoryItemDto> CriticalItems { get; set; } = [];
    public int TotalCriticalCount { get; set; }
    public int WarningCount { get; set; }
    public int HealthyCount { get; set; }
}

public class InventoryAnalysisService(CsvDataService csv)
{
    public InventoryCriticalDto GetCritical()
    {
        var records = csv.LoadInventory();

        var all = records.Select(r =>
        {
            double days = r.DailyUsageTon > 0
                ? Math.Round(r.CurrentStockTon / r.DailyUsageTon, 1)
                : 999;

            string risk = r.CurrentStockTon < r.MinStockTon
                ? "Critical"
                : days <= 5
                    ? "Warning"
                    : "Normal";

            return new InventoryItemDto
            {
                Material = r.Material,
                CurrentStockTon = r.CurrentStockTon,
                MinStockTon = r.MinStockTon,
                DaysRemaining = days,
                RiskLevel = risk
            };
        }).ToList();

        var nonNormal = all
            .Where(i => i.RiskLevel != "Normal")
            .OrderBy(i => i.RiskLevel == "Critical" ? 0 : 1)
            .ThenBy(i => i.DaysRemaining)
            .ToList();

        return new InventoryCriticalDto
        {
            CriticalItems = nonNormal,
            TotalCriticalCount = all.Count(i => i.RiskLevel == "Critical"),
            WarningCount = all.Count(i => i.RiskLevel == "Warning"),
            HealthyCount = all.Count(i => i.RiskLevel == "Normal")
        };
    }

    public string ToReadableSummary()
    {
        var result = GetCritical();
        var lines = new List<string>
        {
            $"Kritik stok sayısı: {result.TotalCriticalCount}, Uyarı: {result.WarningCount}, Normal: {result.HealthyCount}"
        };

        if (result.CriticalItems.Count == 0)
        {
            lines.Add("Tüm hammadde stokları normal seviyede.");
        }
        else
        {
            lines.Add("Dikkat gerektiren hammaddeler:");
            foreach (var item in result.CriticalItems)
                lines.Add($"  - {item.Material}: {item.CurrentStockTon} ton mevcut, {item.DaysRemaining} günlük stok kaldı. Risk: {item.RiskLevel}");
        }
        return string.Join("\n", lines);
    }
}
