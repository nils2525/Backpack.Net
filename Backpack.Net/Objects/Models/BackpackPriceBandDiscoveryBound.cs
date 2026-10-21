using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack PriceBandDiscoveryBound response.</summary>
public class BackpackPriceBandDiscoveryBound
{
    /// <summary>[<c>maxMultiplier</c>] Upper price-band ratio.</summary>
    [JsonPropertyName("maxMultiplier")]
    public decimal MaxMultiplier { get; set; }

    /// <summary>[<c>minMultiplier</c>] Lower price-band ratio.</summary>
    [JsonPropertyName("minMultiplier")]
    public decimal MinMultiplier { get; set; }
}
