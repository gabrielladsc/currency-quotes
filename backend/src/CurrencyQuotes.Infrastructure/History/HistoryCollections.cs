using MongoDB.Driver;

namespace CurrencyQuotes.Infrastructure.History;

internal sealed class HistoryCollections(IMongoClient mongoClient)
{
    private const string DatabaseName = "currency_quotes";

    private readonly IMongoDatabase _database = mongoClient.GetDatabase(DatabaseName);

    public IMongoCollection<IntradayQuoteDocument> Intraday =>
        _database.GetCollection<IntradayQuoteDocument>("intraday_quotes");

    public IMongoCollection<DailyQuoteDocument> Daily =>
        _database.GetCollection<DailyQuoteDocument>("daily_quotes");
}
