using CurrencyQuotes.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace CurrencyQuotes.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<FavoriteCurrency> FavoriteCurrencies => Set<FavoriteCurrency>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
