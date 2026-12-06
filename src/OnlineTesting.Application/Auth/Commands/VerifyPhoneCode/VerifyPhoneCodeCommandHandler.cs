using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineTesting.Application.Auth.Commands.Login;
using OnlineTesting.Application.Common;
using OnlineTesting.Application.Common.Exceptions;
using OnlineTesting.Application.Common.Interfaces;
using OnlineTesting.Domain.Users;

namespace OnlineTesting.Application.Auth.Commands.VerifyPhoneCode;

public class VerifyPhoneCodeCommandHandler : IRequestHandler<VerifyPhoneCodeCommand, AuthResponse>
{
    private const string InvalidMessage = "Invalid or expired code.";
    private const int MaxAttempts = 5;

    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;
    private readonly IRefreshTokenService _refresh;
    private readonly IRequestContext _requestContext;

    public VerifyPhoneCodeCommandHandler(
        IApplicationDbContext db,
        IPasswordHasher hasher,
        IJwtService jwt,
        IRefreshTokenService refresh,
        IRequestContext requestContext)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
        _refresh = refresh;
        _requestContext = requestContext;
    }

    public async Task<AuthResponse> Handle(VerifyPhoneCodeCommand request, CancellationToken ct)
    {
        var phone = PhoneNumbers.Normalize(request.Phone)
            ?? throw new UnauthorizedException(InvalidMessage);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phone, ct);
        if (user is null || !user.IsActive)
            throw new UnauthorizedException(InvalidMessage);

        var now = DateTime.UtcNow;
        var entry = await _db.PhoneLoginCodes
            .Where(c => c.UserId == user.Id && c.ConsumedAt == null && c.ExpiresAt > now)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(ct);

        if (entry is null)
            throw new UnauthorizedException(InvalidMessage);

        if (entry.Attempts >= MaxAttempts)
            throw new UnauthorizedException(InvalidMessage);

        entry.RegisterAttempt();

        var valid = await _hasher.VerifyAsync(request.Code, entry.CodeHash, ct);
        if (!valid)
        {
            await _db.SaveChangesAsync(ct); // persist the attempt count
            throw new UnauthorizedException(InvalidMessage);
        }

        entry.Consume();

        var accessToken = _jwt.GenerateAccessToken(user);

        var oldTokens = await _db.RefreshTokens
            .Where(t => t.UserId == user.Id && t.RevokedAt == null)
            .ToListAsync(ct);
        foreach (var old in oldTokens)
            old.Revoke();

        var (raw, hash) = _refresh.Generate();
        var token = RefreshToken.Issue(
            user.Id, hash, DateTime.UtcNow.Add(_refresh.Lifetime), _requestContext.IpAddress);
        _db.RefreshTokens.Add(token);

        await _db.SaveChangesAsync(ct);

        return new AuthResponse(accessToken, raw, _jwt.AccessTokenExpirationSeconds);
    }
}
