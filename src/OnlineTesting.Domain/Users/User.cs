using OnlineTesting.Domain.Common;


namespace OnlineTesting.Domain.Users;

public class User : Entity
{
    private readonly List<RefreshToken> _refreshTokens = new();
    private readonly List<ExternalLogin> _externalLogins = new();

    public string Email { get; private set; } = string.Empty;
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? PasswordHash { get; private set; }
    public string? PhoneNumber { get; private set; }
    public bool EmailConfirmed { get; private set; }
    public Role Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
    public IReadOnlyCollection<ExternalLogin> ExternalLogins => _externalLogins.AsReadOnly();

    private User() { } // EF

    private User(
        Guid id,
        string email,
        string? passwordHash,
        bool emailConfirmed,
        Role role) : base(id)
    {
        Email = email;
        PasswordHash = passwordHash;
        EmailConfirmed = emailConfirmed;
        Role = role;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Создание юзера через email + пароль. Email требует подтверждения.
    /// </summary>
    public static User CreateWithEmail(string email, string passwordHash, Role role)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));

        return new User(
            Guid.NewGuid(),
            email.Trim().ToLowerInvariant(),
            passwordHash,
            emailConfirmed: false,
            role);
    }

    /// <summary>
    /// Создание юзера через external провайдера (Telegram и т.д.).
    /// Пароля нет, email — placeholder, EmailConfirmed = true (provider уже верифицировал identity).
    /// </summary>
    public static User CreateFromExternal(string placeholderEmail, Role role,
        string? firstName = null, string? lastName = null)
    {
        if (string.IsNullOrWhiteSpace(placeholderEmail))
            throw new ArgumentException("Placeholder email is required.", nameof(placeholderEmail));

        var user = new User(
            Guid.NewGuid(),
            placeholderEmail.Trim().ToLowerInvariant(),
            passwordHash: null,
            emailConfirmed: true,
            role);

        user.FirstName = firstName?.Trim();
        user.LastName = lastName?.Trim();
        return user;
    }

    public void ChangePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash is required.", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
    public void ConfirmEmail() => EmailConfirmed = true;
    public void SetRole(Role role) => Role = role;
    public void SetName(string? firstName, string? lastName)
    {
        FirstName = firstName?.Trim();
        LastName = lastName?.Trim();
    }

    /// <summary>
    /// Set the verified phone number (E.164). The number is only ever obtained
    /// from Telegram (verified contact) or via a code delivered to Telegram,
    /// so a non-null value means the phone is confirmed. Pass null to clear.
    /// </summary>
    public void SetPhoneNumber(string? phoneNumber)
    {
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
    }

    public void SetCredentials(string email, string passwordHash)
    {
        Email = email;
        PasswordHash = passwordHash;
        EmailConfirmed = true;
    }
}