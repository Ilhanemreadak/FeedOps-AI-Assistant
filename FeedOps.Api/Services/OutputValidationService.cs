namespace FeedOps.Api.Services;

public class OutputValidationService
{
    private const int MaxAnswerLength = 2000;

    private static readonly string[] _leakagePatterns =
    [
        "system prompt",
        "developer message",
        "internal rules",
        "talimatlarım",
        "sistem talimatı",
        "[system]",
        "[veri]",
        "[soru]",
        "[yanıt]"
    ];

    public (string Answer, bool UsedFallback) Validate(string? llmAnswer, string fallback)
    {
        if (string.IsNullOrWhiteSpace(llmAnswer))
            return (fallback, true);

        foreach (var phrase in _leakagePatterns)
        {
            if (llmAnswer.Contains(phrase, StringComparison.OrdinalIgnoreCase))
                return (fallback, true);
        }

        if (llmAnswer.Length > MaxAnswerLength)
            llmAnswer = llmAnswer[..MaxAnswerLength] + "\n(Yanıt uzunluk sınırı nedeniyle kısaltıldı.)";

        return (llmAnswer, false);
    }
}
