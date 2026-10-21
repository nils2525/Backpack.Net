using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack QuantityFilter response.</summary>
public class BackpackQuantityFilter
{
    /// <summary>[<c>minQuantity</c>] Smallest permitted base-asset order quantity.</summary>
    [JsonPropertyName("minQuantity")]
    public decimal MinQuantity { get; set; }

    /// <summary>[<c>maxQuantity</c>] Optional base-asset quantity ceiling.</summary>
    [JsonPropertyName("maxQuantity")]
    public decimal? MaxQuantity { get; set; }

    /// <summary>[<c>stepSize</c>] Quantity increment in base-asset units.</summary>
    [JsonPropertyName("stepSize")]
    public decimal StepSize { get; set; }
}
