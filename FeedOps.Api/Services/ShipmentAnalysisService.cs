using FeedOps.Api.Models;

namespace FeedOps.Api.Services;

public class DelayedShipmentDto
{
    public string Dealer { get; set; } = "";
    public string City { get; set; } = "";
    public string PlannedDelivery { get; set; } = "";
    public string ActualDelivery { get; set; } = "";
}

public class ShipmentDelaysDto
{
    public List<DelayedShipmentDto> DelayedShipments { get; set; } = [];
    public int DelayCount { get; set; }
    public double DelayPercent { get; set; }
    public List<string> DelayedCities { get; set; } = [];
    public List<string> DelayedDealers { get; set; } = [];
}

public class ShipmentAnalysisService(CsvDataService csv)
{
    public ShipmentDelaysDto GetDelays()
    {
        var records = csv.LoadShipments();
        var delayed = records.Where(r => r.Status == "Delayed").ToList();

        return new ShipmentDelaysDto
        {
            DelayedShipments = delayed.Select(r => new DelayedShipmentDto
            {
                Dealer = r.Dealer,
                City = r.City,
                PlannedDelivery = r.PlannedDelivery,
                ActualDelivery = r.ActualDelivery
            }).ToList(),
            DelayCount = delayed.Count,
            DelayPercent = records.Count > 0
                ? Math.Round((double)delayed.Count / records.Count * 100, 1)
                : 0,
            DelayedCities = delayed.Select(r => r.City).Distinct().ToList(),
            DelayedDealers = delayed.Select(r => r.Dealer).Distinct().ToList()
        };
    }

    public string ToReadableSummary()
    {
        var result = GetDelays();
        if (result.DelayCount == 0)
            return "Bugün tüm sevkiyatlar zamanında tamamlandı. Herhangi bir gecikme bulunmuyor.";

        var lines = new List<string>
        {
            $"Toplam {result.DelayCount} sevkiyat gecikti (%{result.DelayPercent}).",
            $"Geciken şehirler: {string.Join(", ", result.DelayedCities)}",
            $"Geciken bayiler: {string.Join(", ", result.DelayedDealers)}"
        };
        return string.Join("\n", lines);
    }
}
