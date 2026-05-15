namespace FeedOps.Api.Models;

public class AiAskResponse
{
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
    public string Source { get; set; } = "";
    public bool Blocked { get; set; }
    public string? BlockReason { get; set; }
    public bool UsedOllama { get; set; }
    public bool UsedFallback { get; set; }
}
