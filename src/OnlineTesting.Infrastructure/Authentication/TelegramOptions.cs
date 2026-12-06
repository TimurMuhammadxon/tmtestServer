namespace OnlineTesting.Infrastructure.Authentication;

public class TelegramOptions
{
    public const string SectionName = "Telegram";

    public string BotToken { get; init; } = string.Empty;
    public int AuthDateExpirationHours { get; init; } = 24;

    /// <summary>
    /// Secret token echoed by Telegram in the "X-Telegram-Bot-Api-Secret-Token"
    /// header on every webhook call (set via setWebhook). Requests without a
    /// matching value are rejected.
    /// </summary>
    public string WebhookSecret { get; init; } = string.Empty;
}