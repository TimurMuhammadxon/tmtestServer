using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using OnlineTesting.Application.Common.Interfaces;
using OnlineTesting.Infrastructure.Authentication;

namespace OnlineTesting.Infrastructure.Telegram;

public class TelegramNotifier : ITelegramNotifier
{
    private readonly HttpClient _http;
    private readonly string _botToken;

    public TelegramNotifier(IHttpClientFactory httpClientFactory, IOptions<TelegramOptions> options)
    {
        _http = httpClientFactory.CreateClient();
        _botToken = options.Value.BotToken;
    }

    public async Task<bool> SendMessageAsync(string chatId, string text, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_botToken))
            return false;

        var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";
        try
        {
            var response = await _http.PostAsJsonAsync(url, new { chat_id = chatId, text }, ct);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
