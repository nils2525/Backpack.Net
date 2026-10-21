using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack Ticker response.</summary>
public class BackpackTicker
{
    /// <summary>[<c>symbol</c>] Exchange-native identifier.</summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>[<c>firstPrice</c>] Opening observation for the rolling window.</summary>
    [JsonPropertyName("firstPrice")]
    public decimal FirstPrice { get; set; }

    /// <summary>[<c>lastPrice</c>] Most recent execution price.</summary>
    [JsonPropertyName("lastPrice")]
    public decimal LastPrice { get; set; }

    /// <summary>[<c>priceChange</c>] Absolute change over the window.</summary>
    [JsonPropertyName("priceChange")]
    public decimal PriceChange { get; set; }

    /// <summary>[<c>priceChangePercent</c>] Relative change over the window.</summary>
    [JsonPropertyName("priceChangePercent")]
    public decimal PriceChangePercent { get; set; }

    /// <summary>[<c>high</c>] Window maximum.</summary>
    [JsonPropertyName("high")]
    public decimal High { get; set; }

    /// <summary>[<c>low</c>] Window minimum.</summary>
    [JsonPropertyName("low")]
    public decimal Low { get; set; }

    /// <summary>[<c>volume</c>] Rolling base-asset turnover.</summary>
    [JsonPropertyName("volume")]
    public decimal Volume { get; set; }

    /// <summary>[<c>quoteVolume</c>] Rolling quote-asset turnover.</summary>
    [JsonPropertyName("quoteVolume")]
    public decimal QuoteVolume { get; set; }

    /// <summary>[<c>trades</c>] Execution count for the window.</summary>
    [JsonPropertyName("trades")]
    public string Trades { get; set; } = string.Empty;
}
