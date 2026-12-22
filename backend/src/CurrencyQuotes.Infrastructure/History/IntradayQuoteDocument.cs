using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CurrencyQuotes.Infrastructure.History;

[BsonIgnoreExtraElements]
internal sealed class IntradayQuoteDocument
{
    [BsonElement("currencyCode")]
    public required string CurrencyCode { get; init; }

    [BsonElement("bid"), BsonRepresentation(BsonType.Decimal128)]
    public required decimal Bid { get; init; }

    [BsonElement("ask"), BsonRepresentation(BsonType.Decimal128)]
    public required decimal Ask { get; init; }

    [BsonElement("quotedAt")]
    public required DateTime QuotedAt { get; init; }
}
