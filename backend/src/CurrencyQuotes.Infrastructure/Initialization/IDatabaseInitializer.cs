namespace CurrencyQuotes.Infrastructure.Initialization;

/// <summary>Prepares a database schema. Runs in migration mode and is safe to repeat.</summary>
public interface IDatabaseInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken);
}
