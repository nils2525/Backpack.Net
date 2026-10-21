using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack OrderBookFilters response.</summary>
public class BackpackOrderBookFilters
{
    /// <summary>[<c>price</c>] price.</summary>
    [JsonPropertyName("price")]
    public BackpackPriceFilter Price { get; set; } = null!;

    /// <summary>[<c>quantity</c>] quantity.</summary>
    [JsonPropertyName("quantity")]
    public BackpackQuantityFilter Quantity { get; set; } = null!;
}
