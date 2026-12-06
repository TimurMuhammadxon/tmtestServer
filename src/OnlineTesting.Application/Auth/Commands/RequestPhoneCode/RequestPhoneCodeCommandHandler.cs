using System.Security.Cryptography;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineTesting.Application.Common;
using OnlineTesting.Application.Common.Interfaces;
using OnlineTesting.Domain.Users;

namespace OnlineTesting.Application.Auth.Commands.RequestPhoneCode;

public class RequestPhoneCodeCommandHandler : IRequestHandler<RequestPhoneCodeCommand, Unit>
{
    private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);

    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ITelegramNotifier _notifier;

    public RequestPhoneCodeCommandHandler(
        IApplicationDbContext db, IPasswordHasher hasher, ITelegramNotifier notifier)
    {
        _db = db;
        _hasher = hasher;
        _notifier = notifier;
    }

    public async Task<Unit> Handle(RequestPhoneCodeCommand request, CancellationToken ct)
    {
        var phone = PhoneNumbers.Normalize(request.Phone);
        if (phone is null)
            return Unit.Value; // no leak

        var user = await _db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phone, ct);
        if (user is null || !user.IsActive)
            return Unit.Value;

        // Where to deliver the code — the user's Telegram chat.
        var chatId = await _db.ExternalLogins
            .Where(e => e.Provider == ExternalLoginProvider.Telegram
                     && e.UserId == user.Id && !e.TelegramBlocked)
            .Select(e => e.ExternalUserId)
            .FirstOrDefaultAsync(ct);
        if (chatId is null)
            return Unit.Value; // no Telegram link → nothing to send to

        var now = DateTime.UtcNow;

        // Throttle: a code was already sent very recently — don't spam.
        var sentRecently = await _db.PhoneLoginCodes
            .AnyAsync(c => c.UserId == user.Id && c.CreatedAt > now - ResendCooldown, ct);
        if (sentRecently)
            return Unit.Value;

        // Invalidate previous outstanding codes for this user.
        var old = await _db.PhoneLoginCodes
            .Where(c => c.UserId == user.Id && c.ConsumedAt == null)
            .ToListAsync(ct);
        if (old.Count > 0)
            _db.PhoneLoginCodes.RemoveRange(old);

        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var hash = await _hasher.HashAsync(code, ct);

        _db.PhoneLoginCodes.Add(PhoneLoginCode.Issue(user.Id, hash, now.Add(CodeLifetime)));
        await _db.SaveChangesAsync(ct);

        await _notifier.SendMessageAsync(chatId,
            $"PravaDrive — kirish kodi: {code}\n{(int)CodeLifetime.TotalMinutes} daqiqa amal qiladi. Hech kimga bermang.",
            ct);

        return Unit.Value;
    }
}
