namespace FeedOps.Api.Models;

public class ProductionRecord
{
    public string Date { get; set; } = "";
    public string Factory { get; set; } = "";
    public string Product { get; set; } = "";
    public double PlannedTon { get; set; }
    public double ActualTon { get; set; }
    public int DowntimeMin { get; set; }
}
