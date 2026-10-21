using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Backpack.Net.Objects.Models;

/// <summary>Native public trade returned by the recent-trades endpoint.</summary>
public sealed class BackpackTrade
{
    /// <summary>[<c>id</c>] Symbol-local trade identifier.</summary>
    [JsonPropertyName("id")]
    public long? Id { get; set; }

    /// <summary>[<c>price</c>] Price in quote units per base asset.</summary>
    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    /// <summary>[<c>quantity</c>] Base-asset quantity.</summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }

    /// <summary>[<c>quoteQuantity</c>] Quote-asset quantity.</summary>
    [JsonPropertyName("quoteQuantity")]
    public decimal QuoteQuantity { get; set; }

    /// <summary>[<c>timestamp</c>] Trade timestamp in milliseconds since the Unix epoch.</summary>
    [JsonPropertyName("timestamp")]
    [JsonConverter(typeof(DateTimeConverter))]
    public DateTime Timestamp { get; set; }

    /// <summary>[<c>isBuyerMaker</c>] Whether the buyer provided liquidity.</summary>
    [JsonPropertyName("isBuyerMaker")]
    public bool IsBuyerMaker { get; set; }
}
