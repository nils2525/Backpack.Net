using System.Text.Json.Serialization;
using Backpack.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Native Backpack TradeUpdate. See https://docs.backpack.exchange/#tag/Streams.</summary>
public sealed class BackpackTradeUpdate : BackpackStreamUpdate
{
    /// <summary>[<c>p</c>] Trade price.</summary>
    [JsonPropertyName("p")]
    public decimal Price { get; set; }

    /// <summary>[<c>q</c>] Quantity in base units.</summary>
    [JsonPropertyName("q")]
    public decimal Quantity { get; set; }

    /// <summary>[<c>b</c>] Buyer order identifier.</summary>
    [JsonPropertyName("b")]
    public long BuyerOrderId { get; set; }

    /// <summary>[<c>a</c>] Seller order identifier.</summary>
    [JsonPropertyName("a")]
    public long SellerOrderId { get; set; }

    /// <summary>[<c>t</c>] Symbol-local sequential trade identifier.</summary>
    [JsonPropertyName("t")]
    public long TradeId { get; set; }

    /// <summary>[<c>T</c>] Matching engine time, in microseconds.</summary>
    [JsonPropertyName("T")]
    [JsonConverter(typeof(MicrosecondTimestampConverter))]
    public DateTime EngineTime { get; set; }

    /// <summary>[<c>m</c>] True when the buyer provided liquidity.</summary>
    [JsonPropertyName("m")]
    public bool BuyerIsMaker { get; set; }
}
