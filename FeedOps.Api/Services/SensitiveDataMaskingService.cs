using System.Text.RegularExpressions;

namespace FeedOps.Api.Services;

public class SensitiveDataMaskingService
{
    private static readonly Regex EmailPattern =
        new(@"\b[\w.+\-]+@[\w\-]+\.\w{2,}\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex IdPattern =
        new(@"\b\d{11}\b", RegexOptions.Compiled);

    private static readonly Regex PhonePattern =
        new(@"\+90\d{10}\b", RegexOptions.Compiled);

    private static readonly Regex SecretPattern =
        new(@"[A-Za-z0-9+/]{32,}", RegexOptions.Compiled);

    public string Mask(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        // Order matters: ID before phone to avoid 11-digit overlap
        var result = EmailPattern.Replace(input, "[EMAIL_MASKED]");
        result = IdPattern.Replace(result, "[ID_MASKED]");
        result = PhonePattern.Replace(result, "[PHONE_MASKED]");
        result = SecretPattern.Replace(result, "[SECRET_MASKED]");
        return result;
    }
}
