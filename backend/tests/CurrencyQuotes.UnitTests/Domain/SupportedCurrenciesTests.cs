using CurrencyQuotes.Domain.Currencies;

namespace CurrencyQuotes.UnitTests.Domain;

public sealed class SupportedCurrenciesTests
{
    [Fact]
    public void All_HasAtLeastTenUniqueCurrencies()
    {
        var codes = SupportedCurrencies.All.Select(currency => currency.Code).ToList();

        Assert.True(codes.Count >= 10);
        Assert.Equal(codes.Count, codes.Distinct().Count());
    }

    [Theory]
    [InlineData("usd", "USD")]
    [InlineData("XXX", null)]
    public void Find_IgnoresCaseAndReturnsNullForUnknownCodes(string currencyCode, string? expectedCode) =>
        Assert.Equal(expectedCode, SupportedCurrencies.Find(currencyCode)?.Code);
}
