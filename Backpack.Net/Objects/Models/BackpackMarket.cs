using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack Market response.</summary>
public class BackpackMarket
{
    /// <summary>[<c>symbol</c>] Exchange-native identifier.</summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>[<c>baseSymbol</c>] Native base-asset code.</summary>
    [JsonPropertyName("baseSymbol")]
    public string BaseSymbol { get; set; } = string.Empty;

    /// <summary>[<c>quoteSymbol</c>] Native quote-asset code.</summary>
    [JsonPropertyName("quoteSymbol")]
    public string QuoteSymbol { get; set; } = string.Empty;

    /// <summary>[<c>marketType</c>] Product category.</summary>
    [JsonPropertyName("marketType")]
    public MarketType MarketType { get; set; }

    /// <summary>[<c>filters</c>] Price and quantity constraints.</summary>
    [JsonPropertyName("filters")]
    public BackpackOrderBookFilters Filters { get; set; } = null!;

    /// <summary>[<c>imfFunction</c>] Initial-margin calculation parameters.</summary>
    [JsonPropertyName("imfFunction")]
    public BackpackPositionImfFunction? ImfFunction { get; set; }

    /// <summary>[<c>mmfFunction</c>] Maintenance-margin calculation parameters.</summary>
    [JsonPropertyName("mmfFunction")]
    public BackpackPositionImfFunction? MmfFunction { get; set; }

    /// <summary>[<c>fundingInterval</c>] Funding period length, in milliseconds.</summary>
    [JsonPropertyName("fundingInterval")]
    public ulong? FundingInterval { get; set; }

    /// <summary>[<c>fundingRateUpperBound</c>] Ceiling for funding, expressed in basis points.</summary>
    [JsonPropertyName("fundingRateUpperBound")]
    public decimal? FundingRateUpperBound { get; set; }

    /// <summary>[<c>fundingRateLowerBound</c>] Floor for funding, expressed in basis points.</summary>
    [JsonPropertyName("fundingRateLowerBound")]
    public decimal? FundingRateLowerBound { get; set; }

    /// <summary>[<c>openInterestLimit</c>] Market-wide open-interest ceiling.</summary>
    [JsonPropertyName("openInterestLimit")]
    public decimal? OpenInterestLimit { get; set; }

    /// <summary>[<c>orderBookState</c>] Current book operating mode.</summary>
    [JsonPropertyName("orderBookState")]
    public OrderBookState OrderBookState { get; set; }

    /// <summary>[<c>createdAt</c>] UTC creation time.</summary>
    [JsonPropertyName("createdAt")]
    [JsonConverter(typeof(DateTimeConverter))]
    public DateTime CreatedAt { get; set; }

    /// <summary>[<c>visible</c>] Whether the venue displays this market.</summary>
    [JsonPropertyName("visible")]
    public bool Visible { get; set; }

    /// <summary>[<c>positionLimitWeight</c>] Risk coefficient for position limits.</summary>
    [JsonPropertyName("positionLimitWeight")]
    public decimal? PositionLimitWeight { get; set; }

    /// <summary>[<c>rwaMarketType</c>] Optional real-world-asset category.</summary>
    [JsonPropertyName("rwaMarketType")]
    public string? RwaMarketType { get; set; }
}
