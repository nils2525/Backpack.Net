using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models
{
    /// <summary>
    /// Order book depth snapshot for a Backpack market.
    /// </summary>
    public record BackpackDepth
    {
        /// <summary>
        /// Bid side as <c>[price, quantity]</c> string pairs, sorted high to low.
        /// </summary>
        [JsonPropertyName("bids")]
        public string[][] Bids { get; set; } = [];

        /// <summary>
        /// Ask side as <c>[price, quantity]</c> string pairs, sorted low to high.
        /// </summary>
        [JsonPropertyName("asks")]
        public string[][] Asks { get; set; } = [];

        /// <summary>
        /// Last update id (monotonic).
        /// </summary>
        [JsonPropertyName("lastUpdateId")]
        public string? LastUpdateId { get; set; }

        /// <summary>
        /// Server timestamp in microseconds.
        /// </summary>
        [JsonPropertyName("timestamp")]
        public long? Timestamp { get; set; }
    }
}
