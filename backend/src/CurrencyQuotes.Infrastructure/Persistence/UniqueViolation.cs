using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CurrencyQuotes.Infrastructure.Persistence;

internal static class UniqueViolation
{
    public static bool IsCauseOf(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
