namespace FeedOps.Api.Models;

public class AiAskResponse
{
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
    public string Source { get; set; } = "";
    public bool UsedAi { get; set; }
}
