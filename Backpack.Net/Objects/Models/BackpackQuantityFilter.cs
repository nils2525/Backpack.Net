using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models
{
    /// <summary>
    /// Quantity filter for a Backpack market.
    /// </summary>
    public record BackpackQuantityFilter
    {
        /// <summary>
        /// Minimum order quantity.
        /// </summary>
        [JsonPropertyName("minQuantity")]
        public decimal? MinQuantity { get; set; }

        /// <summary>
        /// Maximum order quantity.
        /// </summary>
        [JsonPropertyName("maxQuantity")]
        public decimal? MaxQuantity { get; set; }

        /// <summary>
        /// Step size for quantity (lot size).
        /// </summary>
        [JsonPropertyName("stepSize")]
        public decimal? StepSize { get; set; }
    }
}
