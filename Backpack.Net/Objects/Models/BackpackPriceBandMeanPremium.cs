using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack PriceBandMeanPremium response.</summary>
public class BackpackPriceBandMeanPremium
{
    /// <summary>[<c>tolerancePct</c>] Permitted premium deviation.</summary>
    [JsonPropertyName("tolerancePct")]
    public decimal TolerancePct { get; set; }
}
