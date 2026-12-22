namespace CurrencyQuotes.Domain.Currencies;

/// <summary>The single list of currencies quoted against the Brazilian real.</summary>
public static class SupportedCurrencies
{
    public const string BaseCurrencyCode = "BRL";

    public static IReadOnlyList<Currency> All { get; } =
    [
        new("USD", "Dólar americano"),
        new("EUR", "Euro"),
        new("GBP", "Libra esterlina"),
        new("JPY", "Iene japonês"),
        new("CHF", "Franco suíço"),
        new("CAD", "Dólar canadense"),
        new("AUD", "Dólar australiano"),
        new("CNY", "Yuan chinês"),
        new("ARS", "Peso argentino"),
        new("MXN", "Peso mexicano"),
        new("BTC", "Bitcoin"),
        new("ETH", "Ethereum"),
    ];

    private static readonly Dictionary<string, Currency> CurrenciesByCode =
        All.ToDictionary(currency => currency.Code, StringComparer.OrdinalIgnoreCase);

    public static Currency? Find(string currencyCode) => CurrenciesByCode.GetValueOrDefault(currencyCode);
}
