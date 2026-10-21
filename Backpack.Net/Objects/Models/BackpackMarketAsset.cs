using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack MarketAsset response.</summary>
public class BackpackMarketAsset
{
    /// <summary>[<c>symbol</c>] Exchange-native identifier.</summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>[<c>displayName</c>] Venue display label.</summary>
    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>[<c>coingeckoId</c>] Optional CoinGecko asset identifier.</summary>
    [JsonPropertyName("coingeckoId")]
    public string? CoingeckoId { get; set; }

    /// <summary>[<c>tokens</c>] Native network and token variants.</summary>
    [JsonPropertyName("tokens")]
    public BackpackToken[] Tokens { get; set; } = [];
}
