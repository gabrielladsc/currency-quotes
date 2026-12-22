using CurrencyQuotes.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CurrencyQuotes.Infrastructure.History;

internal sealed class HistoryCollections(IMongoClient mongoClient, IOptions<MongoOptions> options)
{
    private readonly IMongoDatabase _database = mongoClient.GetDatabase(options.Value.Database);

    public IMongoCollection<IntradayQuoteDocument> Intraday =>
        _database.GetCollection<IntradayQuoteDocument>("intraday_quotes");

    public IMongoCollection<DailyQuoteDocument> Daily =>
        _database.GetCollection<DailyQuoteDocument>("daily_quotes");
}
