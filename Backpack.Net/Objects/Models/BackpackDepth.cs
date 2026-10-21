using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack Depth response.</summary>
public class BackpackDepth
{
    /// <summary>[<c>asks</c>] Ask levels, each containing price and base quantity.</summary>
    [JsonPropertyName("asks")]
    public decimal[][] Asks { get; set; } = [];

    /// <summary>[<c>bids</c>] Bid levels, each containing price and base quantity.</summary>
    [JsonPropertyName("bids")]
    public decimal[][] Bids { get; set; } = [];

    /// <summary>[<c>lastUpdateId</c>] Sequence of the snapshot's final change.</summary>
    [JsonPropertyName("lastUpdateId")]
    public string LastUpdateId { get; set; } = string.Empty;

    /// <summary>[<c>timestamp</c>] Matching-engine time, in Unix microseconds.</summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }
}
