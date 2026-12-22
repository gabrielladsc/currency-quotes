using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CurrencyQuotes.Infrastructure.History;

[BsonIgnoreExtraElements]
internal sealed class DailyQuoteDocument
{
    [BsonElement("currencyCode")]
    public required string CurrencyCode { get; init; }

    /// <summary>Stored as yyyy-MM-dd, which sorts and compares in calendar order.</summary>
    [BsonElement("date")]
    public required string Date { get; init; }

    [BsonElement("bid"), BsonRepresentation(BsonType.Decimal128)]
    public required decimal Bid { get; init; }

    [BsonElement("high"), BsonRepresentation(BsonType.Decimal128)]
    public required decimal High { get; init; }

    [BsonElement("low"), BsonRepresentation(BsonType.Decimal128)]
    public required decimal Low { get; init; }

    [BsonElement("quotedAt")]
    public required DateTime QuotedAt { get; init; }
}
