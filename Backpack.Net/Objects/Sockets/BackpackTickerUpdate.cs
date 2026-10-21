using System.Text.Json.Serialization;
using Backpack.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Native Backpack TickerUpdate. See https://docs.backpack.exchange/#tag/Streams.</summary>
public sealed class BackpackTickerUpdate : BackpackStreamUpdate
{
    /// <summary>[<c>o</c>] First price.</summary>
    [JsonPropertyName("o")]
    public decimal OpenPrice { get; set; }

    /// <summary>[<c>c</c>] Last price.</summary>
    [JsonPropertyName("c")]
    public decimal LastPrice { get; set; }

    /// <summary>[<c>h</c>] High price.</summary>
    [JsonPropertyName("h")]
    public decimal HighPrice { get; set; }

    /// <summary>[<c>l</c>] Low price.</summary>
    [JsonPropertyName("l")]
    public decimal LowPrice { get; set; }

    /// <summary>[<c>v</c>] Base asset volume.</summary>
    [JsonPropertyName("v")]
    public decimal BaseVolume { get; set; }

    /// <summary>[<c>V</c>] Quote asset volume.</summary>
    [JsonPropertyName("V")]
    public decimal QuoteVolume { get; set; }

    /// <summary>[<c>n</c>] Trade count.</summary>
    [JsonPropertyName("n")]
    public long Trades { get; set; }
}
