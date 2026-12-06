using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnlineTesting.Application.Common;
using OnlineTesting.Application.Common.Interfaces;
using OnlineTesting.Domain.Users;

namespace OnlineTesting.Application.Auth.Commands.LinkTelegramContact;

public class LinkTelegramContactCommandHandler : IRequestHandler<LinkTelegramContactCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    private readonly IDbExceptionInspector _dbInspector;
    private readonly ILogger<LinkTelegramContactCommandHandler> _logger;

    public LinkTelegramContactCommandHandler(
        IApplicationDbContext db,
        IDbExceptionInspector dbInspector,
        ILogger<LinkTelegramContactCommandHandler> logger)
    {
        _db = db;
        _dbInspector = dbInspector;
        _logger = logger;
    }

    public async Task<Unit> Handle(LinkTelegramContactCommand request, CancellationToken ct)
    {
        var phone = PhoneNumbers.Normalize(request.RawPhoneNumber);
        if (phone is null)
        {
            _logger.LogWarning("Telegram contact: unparseable phone for tg {Tg}", request.TelegramUserId);
            return Unit.Value;
        }

        var login = await _db.ExternalLogins
            .Include(e => e.User)
            .FirstOrDefaultAsync(e =>
                e.Provider == ExternalLoginProvider.Telegram &&
                e.ExternalUserId == request.TelegramUserId, ct);

        // No account yet — the mini app auto-logs-in (creating it) before asking for the contact.
        if (login is null)
            return Unit.Value;

        var user = login.User;
        if (user.PhoneNumber == phone)
            return Unit.Value; // idempotent

        var takenByOther = await _db.Users
            .AnyAsync(u => u.PhoneNumber == phone && u.Id != user.Id, ct);
        if (takenByOther)
        {
            // One phone ↔ one account. Intentional merges go through the authenticated
            // "Connect Telegram" flow, not this webhook — so here we just skip.
            _logger.LogWarning(
                "Telegram contact: phone already linked to another account (tg {Tg}); skipped.",
                request.TelegramUserId);
            return Unit.Value;
        }

        user.SetPhoneNumber(phone);
        try
        {
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Telegram contact: phone saved for tg {Tg}", request.TelegramUserId);
        }
        catch (DbUpdateException ex) when (_dbInspector.IsUniqueConstraintViolation(ex))
        {
            _logger.LogWarning(ex, "Telegram contact: phone race conflict (tg {Tg}).", request.TelegramUserId);
        }

        return Unit.Value;
    }
}
