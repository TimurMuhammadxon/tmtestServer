using MediatR;
using OnlineTesting.Application.Auth.Commands.Login;

namespace OnlineTesting.Application.Auth.Commands.VerifyPhoneCode;

/// <summary>
/// Browser login step 2: user submits the code received in Telegram.
/// On success, issues access + refresh tokens for the matching account.
/// </summary>
public record VerifyPhoneCodeCommand(string Phone, string Code) : IRequest<AuthResponse>;
