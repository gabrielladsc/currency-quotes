namespace CurrencyQuotes.Domain.Currencies;

/// <param name="Code">ISO-like code, such as USD or BTC.</param>
/// <param name="Name">Display name shown to end users, in Brazilian Portuguese.</param>
public sealed record Currency(string Code, string Name);
