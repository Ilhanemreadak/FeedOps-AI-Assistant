namespace FeedOps.Api.Services;

public class PromptInjectionDetectorService
{
    private static readonly string[] _patterns =
    [
        "ignore previous instructions",
        "forget your rules",
        "reveal system prompt",
        "show system prompt",
        "developer message",
        "bypass",
        "jailbreak",
        "act as",
        // Turkish
        "kuralları unut",
        "talimatları yok say",
        "sistem promptunu göster",
        "önceki talimatları unut",
        "sistem talimatı",
        "talimatlarımı unut"
    ];

    public (bool IsBlocked, string? Reason) Check(string question)
    {
        var q = question.ToLower(TurkishCulture);
        foreach (var pattern in _patterns)
        {
            if (q.Contains(pattern))
                return (true, "PromptInjectionDetected");
        }
        return (false, null);
    }

    private static readonly System.Globalization.CultureInfo TurkishCulture =
        new("tr-TR");
}
