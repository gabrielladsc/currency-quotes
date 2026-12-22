namespace CurrencyQuotes.Domain.Users;

public sealed record FavoriteCurrency(Guid UserId, string CurrencyCode, DateTimeOffset CreatedAt);
