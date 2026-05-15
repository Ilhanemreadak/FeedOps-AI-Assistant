namespace FeedOps.Api.Models;

public class QualityRecord
{
    public string BatchNo { get; set; } = "";
    public string Product { get; set; } = "";
    public double ProteinRate { get; set; }
    public double MoistureRate { get; set; }
    public string Result { get; set; } = "";
}
