using System.Text.Json.Serialization;
using Backpack.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Native Backpack BookTickerUpdate. See https://docs.backpack.exchange/#tag/Streams.</summary>
public sealed class BackpackBookTickerUpdate : BackpackStreamUpdate
{
    /// <summary>[<c>a</c>] Best ask; null when no ask exists.</summary>
    [JsonPropertyName("a")]
    public decimal? AskPrice { get; set; }

    /// <summary>[<c>A</c>] Best ask quantity; null when no ask exists.</summary>
    [JsonPropertyName("A")]
    public decimal? AskQuantity { get; set; }

    /// <summary>[<c>b</c>] Best bid; null when no bid exists.</summary>
    [JsonPropertyName("b")]
    public decimal? BidPrice { get; set; }

    /// <summary>[<c>B</c>] Best bid quantity; null when no bid exists.</summary>
    [JsonPropertyName("B")]
    public decimal? BidQuantity { get; set; }

    /// <summary>[<c>u</c>] Update identifier; the wire supports numeric and decimal-string forms.</summary>
    [JsonPropertyName("u")]
    public long UpdateId { get; set; }

    /// <summary>[<c>T</c>] Matching engine time, in microseconds.</summary>
    [JsonPropertyName("T")]
    [JsonConverter(typeof(MicrosecondTimestampConverter))]
    public DateTime EngineTime { get; set; }
}
