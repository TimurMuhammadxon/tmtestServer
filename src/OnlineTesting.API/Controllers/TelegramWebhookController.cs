using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OnlineTesting.Application.Auth.Commands.LinkTelegramContact;
using OnlineTesting.Infrastructure.Authentication;

namespace OnlineTesting.API.Controllers;

[ApiController]
[Route("telegram")]
public class TelegramWebhookController : ControllerBase
{
    private const string SecretHeader = "X-Telegram-Bot-Api-Secret-Token";

    private readonly ISender _mediator;
    private readonly TelegramOptions _options;

    public TelegramWebhookController(ISender mediator, IOptions<TelegramOptions> options)
    {
        _mediator = mediator;
        _options = options.Value;
    }

    [HttpPost("webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> Webhook([FromBody] TelegramUpdateDto update, CancellationToken ct)
    {
        // Fail closed: reject unless the configured secret matches Telegram's header.
        var provided = Request.Headers[SecretHeader].ToString();
        if (string.IsNullOrEmpty(_options.WebhookSecret) || !SecretMatches(provided, _options.WebhookSecret))
            return Unauthorized();

        var message = update.Message;
        var contact = message?.Contact;
        var from = message?.From;

        // Only accept a contact the user shared about THEMSELVES (Telegram-verified ownership).
        if (contact?.PhoneNumber is not null && from is not null && contact.UserId == from.Id)
        {
            await _mediator.Send(
                new LinkTelegramContactCommand(from.Id.ToString(), contact.PhoneNumber), ct);
        }

        // Always 200 so Telegram does not retry the update indefinitely.
        return Ok();
    }

    private static bool SecretMatches(string provided, string expected)
    {
        var a = Encoding.UTF8.GetBytes(provided);
        var b = Encoding.UTF8.GetBytes(expected);
        return CryptographicOperations.FixedTimeEquals(a, b); // false on length mismatch, no throw
    }

    public record TelegramUpdateDto(
        [property: JsonPropertyName("message")] TelegramMessageDto? Message);

    public record TelegramMessageDto(
        [property: JsonPropertyName("from")] TelegramFromDto? From,
        [property: JsonPropertyName("contact")] TelegramContactDto? Contact);

    public record TelegramFromDto(
        [property: JsonPropertyName("id")] long Id);

    public record TelegramContactDto(
        [property: JsonPropertyName("phone_number")] string? PhoneNumber,
        [property: JsonPropertyName("user_id")] long? UserId);
}
