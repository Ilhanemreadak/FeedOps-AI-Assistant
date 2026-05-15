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
}

public class InventoryAnalysisService(CsvDataService csv)
{
    public InventoryCriticalDto GetCritical()
    {
        var records = csv.LoadInventory();

        var items = records.Select(r =>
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
        })
        .Where(i => i.RiskLevel != "Normal")
        .OrderByDescending(i => i.RiskLevel == "Critical")
        .ToList();

        return new InventoryCriticalDto
        {
            CriticalItems = items,
            TotalCriticalCount = items.Count(i => i.RiskLevel == "Critical")
        };
    }

    public string ToReadableSummary()
    {
        var result = GetCritical();
        if (result.CriticalItems.Count == 0)
            return "Tüm hammadde stokları normal seviyede. Kritik bir durum bulunmuyor.";

        var lines = new List<string>
        {
            $"Dikkat gerektiren hammadde sayısı: {result.CriticalItems.Count} ({result.TotalCriticalCount} kritik)"
        };
        foreach (var item in result.CriticalItems)
            lines.Add($"  - {item.Material}: {item.CurrentStockTon} ton mevcut, {item.DaysRemaining} günlük stok kaldı. Risk: {item.RiskLevel}");

        return string.Join("\n", lines);
    }
}
