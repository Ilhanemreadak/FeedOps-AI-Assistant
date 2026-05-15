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
    public int OnTimeCount { get; set; }
    public double DelayPercent { get; set; }
    public List<string> DelayedCities { get; set; } = [];
    public List<string> DelayedDealers { get; set; } = [];
    public string? MostDelayedCity { get; set; }
}

public class ShipmentAnalysisService(CsvDataService csv)
{
    public ShipmentDelaysDto GetDelays()
    {
        var records = csv.LoadShipments();
        var delayed = records.Where(r => r.Status == "Delayed").ToList();
        var onTime = records.Where(r => r.Status == "On Time").ToList();

        var mostDelayedCity = delayed
            .GroupBy(r => r.City)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault();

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
            OnTimeCount = onTime.Count,
            DelayPercent = records.Count > 0
                ? Math.Round((double)delayed.Count / records.Count * 100, 1)
                : 0,
            DelayedCities = delayed.Select(r => r.City).Distinct().ToList(),
            DelayedDealers = delayed.Select(r => r.Dealer).Distinct().ToList(),
            MostDelayedCity = mostDelayedCity
        };
    }

    public string ToReadableSummary()
    {
        var result = GetDelays();
        var lines = new List<string>
        {
            $"Zamanında: {result.OnTimeCount} sevkiyat, Gecikmeli: {result.DelayCount} sevkiyat (%{result.DelayPercent})"
        };

        if (result.DelayCount == 0)
        {
            lines.Add("Bugün tüm sevkiyatlar zamanında tamamlandı.");
        }
        else
        {
            lines.Add($"En çok gecikme yaşanan şehir: {result.MostDelayedCity}");
            lines.Add($"Geciken şehirler: {string.Join(", ", result.DelayedCities)}");
            lines.Add($"Geciken bayiler: {string.Join(", ", result.DelayedDealers)}");
        }
        return string.Join("\n", lines);
    }
}
