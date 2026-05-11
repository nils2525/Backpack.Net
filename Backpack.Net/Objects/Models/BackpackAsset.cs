using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models
{
    /// <summary>
    /// A Backpack asset (token) with its supported deposit/withdrawal networks.
    /// </summary>
    public record BackpackAsset
    {
        /// <summary>
        /// Asset symbol (e.g. <c>SOL</c>).
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// Human-readable asset name.
        /// </summary>
        [JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Coingecko id mapped to this asset (when available).
        /// </summary>
        [JsonPropertyName("coingeckoId")]
        public string? CoingeckoId { get; set; }

        /// <summary>
        /// Per-network token configuration entries.
        /// </summary>
        [JsonPropertyName("tokens")]
        public BackpackAssetToken[] Tokens { get; set; } = [];
    }
}
