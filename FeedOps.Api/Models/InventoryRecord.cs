namespace FeedOps.Api.Models;

public class InventoryRecord
{
    public string Material { get; set; } = "";
    public double CurrentStockTon { get; set; }
    public double MinStockTon { get; set; }
    public double DailyUsageTon { get; set; }
}
