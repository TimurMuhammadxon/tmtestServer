namespace OnlineTesting.Application.Common.Interfaces;

/// <summary>Sends a plain text message to a Telegram chat via the bot.</summary>
public interface ITelegramNotifier
{
    Task<bool> SendMessageAsync(string chatId, string text, CancellationToken ct = default);
}
