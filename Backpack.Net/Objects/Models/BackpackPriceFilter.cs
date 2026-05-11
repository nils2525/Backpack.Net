using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models
{
    /// <summary>
    /// Price filter for a Backpack market.
    /// </summary>
    public record BackpackPriceFilter
    {
        /// <summary>
        /// Minimum price.
        /// </summary>
        [JsonPropertyName("minPrice")]
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price.
        /// </summary>
        [JsonPropertyName("maxPrice")]
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// Tick size for price.
        /// </summary>
        [JsonPropertyName("tickSize")]
        public decimal? TickSize { get; set; }
    }
}
