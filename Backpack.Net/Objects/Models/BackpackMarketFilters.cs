using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models
{
    /// <summary>
    /// Trading filters for a Backpack market.
    /// </summary>
    public record BackpackMarketFilters
    {
        /// <summary>
        /// Price filter (tick size + min/max price).
        /// </summary>
        [JsonPropertyName("price")]
        public BackpackPriceFilter? Price { get; set; }

        /// <summary>
        /// Quantity filter (step size + min/max quantity).
        /// </summary>
        [JsonPropertyName("quantity")]
        public BackpackQuantityFilter? Quantity { get; set; }
    }
}
