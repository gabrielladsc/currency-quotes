using CurrencyQuotes.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyQuotes.Infrastructure.Persistence.Configurations;

internal sealed class FavoriteCurrencyConfiguration : IEntityTypeConfiguration<FavoriteCurrency>
{
    private const int CurrencyCodeMaxLength = 10;

    public void Configure(EntityTypeBuilder<FavoriteCurrency> builder)
    {
        builder.ToTable("favorite_currencies");
        builder.HasKey(favorite => new { favorite.UserId, favorite.CurrencyCode });
        builder.Property(favorite => favorite.UserId).HasColumnName("user_id");
        builder.Property(favorite => favorite.CurrencyCode).HasColumnName("currency_code").HasMaxLength(CurrencyCodeMaxLength);
        builder.Property(favorite => favorite.CreatedAt).HasColumnName("created_at");
        builder.HasOne<User>().WithMany().HasForeignKey(favorite => favorite.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
