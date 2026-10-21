using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack PriceFilter response.</summary>
public class BackpackPriceFilter
{
    /// <summary>[<c>minPrice</c>] Lowest permitted quoted price.</summary>
    [JsonPropertyName("minPrice")]
    public decimal MinPrice { get; set; }

    /// <summary>[<c>maxPrice</c>] Optional quoted-price ceiling.</summary>
    [JsonPropertyName("maxPrice")]
    public decimal? MaxPrice { get; set; }

    /// <summary>[<c>tickSize</c>] Price step in quote-currency units.</summary>
    [JsonPropertyName("tickSize")]
    public decimal TickSize { get; set; }

    /// <summary>[<c>maxMultiplier</c>] Upper price-band ratio.</summary>
    [JsonPropertyName("maxMultiplier")]
    public decimal? MaxMultiplier { get; set; }

    /// <summary>[<c>minMultiplier</c>] Lower price-band ratio.</summary>
    [JsonPropertyName("minMultiplier")]
    public decimal? MinMultiplier { get; set; }

    /// <summary>[<c>maxImpactMultiplier</c>] Upper ratio for market-buy impact.</summary>
    [JsonPropertyName("maxImpactMultiplier")]
    public decimal? MaxImpactMultiplier { get; set; }

    /// <summary>[<c>minImpactMultiplier</c>] Lower ratio for market-sell impact.</summary>
    [JsonPropertyName("minImpactMultiplier")]
    public decimal? MinImpactMultiplier { get; set; }

    /// <summary>[<c>meanMarkPriceBand</c>] Bands measured against the average mark.</summary>
    [JsonPropertyName("meanMarkPriceBand")]
    public BackpackPriceBandMarkPrice? MeanMarkPriceBand { get; set; }

    /// <summary>[<c>meanPremiumBand</c>] Allowed deviation from the average premium.</summary>
    [JsonPropertyName("meanPremiumBand")]
    public BackpackPriceBandMeanPremium? MeanPremiumBand { get; set; }

    /// <summary>[<c>discoveryBoundBand</c>] Band relative to the external oracle.</summary>
    [JsonPropertyName("discoveryBoundBand")]
    public BackpackPriceBandDiscoveryBound? DiscoveryBoundBand { get; set; }

    /// <summary>[<c>borrowEntryFeeMaxMultiplier</c>] Upper ratio for the spot-margin entry fee.</summary>
    [JsonPropertyName("borrowEntryFeeMaxMultiplier")]
    public decimal? BorrowEntryFeeMaxMultiplier { get; set; }

    /// <summary>[<c>borrowEntryFeeMinMultiplier</c>] Lower ratio for the spot-margin entry fee.</summary>
    [JsonPropertyName("borrowEntryFeeMinMultiplier")]
    public decimal? BorrowEntryFeeMinMultiplier { get; set; }

    /// <summary>[<c>maxPriceUpdateMultiplier</c>] Maximum upward ratio for successive oracle updates.</summary>
    [JsonPropertyName("maxPriceUpdateMultiplier")]
    public decimal? MaxPriceUpdateMultiplier { get; set; }

    /// <summary>[<c>minPriceUpdateMultiplier</c>] Minimum downward ratio for successive oracle updates.</summary>
    [JsonPropertyName("minPriceUpdateMultiplier")]
    public decimal? MinPriceUpdateMultiplier { get; set; }
}
