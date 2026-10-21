using System.Text.Json.Serialization;
using Backpack.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Native Backpack MarkPriceUpdate. See https://docs.backpack.exchange/#tag/Streams.</summary>
public sealed class BackpackMarkPriceUpdate : BackpackStreamUpdate
{
    /// <summary>[<c>p</c>] Mark price.</summary>
    [JsonPropertyName("p")]
    public decimal MarkPrice { get; set; }

    /// <summary>[<c>f</c>] Estimated funding rate as a decimal fraction. Omitted for prediction markets.</summary>
    [JsonPropertyName("f")]
    public decimal? FundingRate { get; set; }

    /// <summary>[<c>i</c>] Index price. Omitted for prediction markets.</summary>
    [JsonPropertyName("i")]
    public decimal? IndexPrice { get; set; }

    /// <summary>[<c>n</c>] Next funding time in milliseconds. Omitted for prediction markets.</summary>
    [JsonPropertyName("n")]
    public long? NextFundingTimestamp { get; set; }

    /// <summary>[<c>T</c>] Matching engine time, in microseconds.</summary>
    [JsonPropertyName("T")]
    [JsonConverter(typeof(MicrosecondTimestampConverter))]
    public DateTime EngineTime { get; set; }
}
