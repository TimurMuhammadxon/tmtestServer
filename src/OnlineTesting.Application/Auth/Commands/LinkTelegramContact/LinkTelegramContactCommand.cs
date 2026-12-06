using MediatR;

namespace OnlineTesting.Application.Auth.Commands.LinkTelegramContact;

/// <summary>
/// Raised from the Telegram webhook when a user shares their own contact.
/// Stores the verified phone number on the account linked to that Telegram id.
/// </summary>
public record LinkTelegramContactCommand(string TelegramUserId, string RawPhoneNumber) : IRequest<Unit>;
