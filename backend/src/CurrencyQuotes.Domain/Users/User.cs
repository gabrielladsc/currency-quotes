namespace CurrencyQuotes.Domain.Users;

public sealed class User
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;

    private User(Guid id, string name, string email, string passwordHash, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    /// <summary>Always normalized, so that uniqueness does not depend on how it was typed.</summary>
    public string Email { get; private set; }

    public string PasswordHash { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public static User Create(string name, string email, string passwordHash, DateTimeOffset createdAt) =>
        new(Guid.CreateVersion7(), name.Trim(), NormalizeEmail(email), passwordHash, createdAt);

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
