using System.Text.Json.Serialization;
using Backpack.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Native Backpack KlineUpdate. See https://docs.backpack.exchange/#tag/Streams.</summary>
public sealed class BackpackKlineUpdate : BackpackStreamUpdate
{
    /// <summary>[<c>t</c>] UTC candle start.</summary>
    [JsonPropertyName("t")]
    [JsonConverter(typeof(DateTimeConverter))]
    public DateTime StartTime { get; set; }

    /// <summary>[<c>T</c>] UTC candle end.</summary>
    [JsonPropertyName("T")]
    [JsonConverter(typeof(DateTimeConverter))]
    public DateTime EndTime { get; set; }

    /// <summary>[<c>o</c>] Open price; null for a minute without trades.</summary>
    [JsonPropertyName("o")]
    public decimal? OpenPrice { get; set; }

    /// <summary>[<c>c</c>] Close price; null for a minute without trades.</summary>
    [JsonPropertyName("c")]
    public decimal? ClosePrice { get; set; }

    /// <summary>[<c>h</c>] High price; null for a minute without trades.</summary>
    [JsonPropertyName("h")]
    public decimal? HighPrice { get; set; }

    /// <summary>[<c>l</c>] Low price; null for a minute without trades.</summary>
    [JsonPropertyName("l")]
    public decimal? LowPrice { get; set; }

    /// <summary>[<c>v</c>] Base volume; null for a minute without trades.</summary>
    [JsonPropertyName("v")]
    public decimal? BaseVolume { get; set; }

    /// <summary>[<c>n</c>] Trade count.</summary>
    [JsonPropertyName("n")]
    public long Trades { get; set; }

    /// <summary>[<c>X</c>] Whether the candle has closed.</summary>
    [JsonPropertyName("X")]
    public bool IsClosed { get; set; }
}
