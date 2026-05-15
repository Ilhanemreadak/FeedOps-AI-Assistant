namespace FeedOps.Api.Services;

public class AiAuditLogService(
    ILogger<AiAuditLogService> logger,
    SensitiveDataMaskingService masking)
{
    public void Log(
        string question,
        string source,
        bool blocked,
        string? blockReason,
        bool usedOllama,
        bool usedFallback,
        long elapsedMs)
    {
        var masked = masking.Mask(question);
        var preview = masked.Length > 80 ? masked[..80] + "..." : masked;

        logger.LogInformation(
            "[AI_AUDIT] ts={Timestamp} route={Source} qLen={QLen} preview=\"{Preview}\" blocked={Blocked} blockReason={BlockReason} usedOllama={UsedOllama} usedFallback={UsedFallback} elapsedMs={ElapsedMs}",
            DateTime.UtcNow.ToString("O"),
            source,
            question.Length,
            preview,
            blocked,
            blockReason ?? "-",
            usedOllama,
            usedFallback,
            elapsedMs);
    }
}
