using OnlineTesting.Domain.Common;

namespace OnlineTesting.Domain.Users;

/// <summary>
/// One-time code for browser login by phone. Delivered to the user's Telegram
/// chat (no SMS). The plaintext code is never stored — only its hash.
/// </summary>
public sealed class PhoneLoginCode : Entity
{
    public Guid UserId { get; private set; }
    public string CodeHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public int Attempts { get; private set; }
    public DateTime? ConsumedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public User User { get; private set; } = null!;

    private PhoneLoginCode() { } // EF

    private PhoneLoginCode(Guid id, Guid userId, string codeHash, DateTime expiresAt) : base(id)
    {
        UserId = userId;
        CodeHash = codeHash;
        ExpiresAt = expiresAt;
        Attempts = 0;
        CreatedAt = DateTime.UtcNow;
    }

    public static PhoneLoginCode Issue(Guid userId, string codeHash, DateTime expiresAt)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(codeHash))
            throw new ArgumentException("Code hash is required.", nameof(codeHash));

        return new PhoneLoginCode(Guid.NewGuid(), userId, codeHash, expiresAt);
    }

    public bool IsConsumed => ConsumedAt is not null;
    public bool IsExpired(DateTime now) => now >= ExpiresAt;

    public void RegisterAttempt() => Attempts++;
    public void Consume() => ConsumedAt = DateTime.UtcNow;
}
