namespace FeedOps.Api.Models;

public class ShipmentRecord
{
    public string Date { get; set; } = "";
    public string Dealer { get; set; } = "";
    public string City { get; set; } = "";
    public string PlannedDelivery { get; set; } = "";
    public string ActualDelivery { get; set; } = "";
    public string Status { get; set; } = "";
}
