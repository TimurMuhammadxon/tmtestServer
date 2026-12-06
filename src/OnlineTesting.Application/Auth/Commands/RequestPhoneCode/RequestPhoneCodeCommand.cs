using MediatR;

namespace OnlineTesting.Application.Auth.Commands.RequestPhoneCode;

/// <summary>
/// Browser login step 1: user enters a phone number; if it maps to an account
/// with a Telegram link, a one-time code is sent to that Telegram chat.
/// Always succeeds from the caller's view (no account enumeration).
/// </summary>
public record RequestPhoneCodeCommand(string Phone) : IRequest<Unit>;
