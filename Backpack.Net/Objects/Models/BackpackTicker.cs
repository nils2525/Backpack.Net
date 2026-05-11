using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models
{
    /// <summary>
    /// 24h ticker statistics for a Backpack market.
    /// </summary>
    public record BackpackTicker
    {
        /// <summary>
        /// Market symbol (e.g. <c>SOL_USDC</c>).
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// Open price 24h ago.
        /// </summary>
        [JsonPropertyName("firstPrice")]
        public decimal? FirstPrice { get; set; }

        /// <summary>
        /// Latest trade price.
        /// </summary>
        [JsonPropertyName("lastPrice")]
        public decimal? LastPrice { get; set; }

        /// <summary>
        /// Absolute price change over 24h (lastPrice - firstPrice).
        /// </summary>
        [JsonPropertyName("priceChange")]
        public decimal? PriceChange { get; set; }

        /// <summary>
        /// Percentage price change over 24h.
        /// </summary>
        [JsonPropertyName("priceChangePercent")]
        public decimal? PriceChangePercent { get; set; }

        /// <summary>
        /// 24h high price.
        /// </summary>
        [JsonPropertyName("high")]
        public decimal? High { get; set; }

        /// <summary>
        /// 24h low price.
        /// </summary>
        [JsonPropertyName("low")]
        public decimal? Low { get; set; }

        /// <summary>
        /// 24h base-asset trading volume.
        /// </summary>
        [JsonPropertyName("volume")]
        public decimal? Volume { get; set; }

        /// <summary>
        /// 24h quote-asset trading volume.
        /// </summary>
        [JsonPropertyName("quoteVolume")]
        public decimal? QuoteVolume { get; set; }

        /// <summary>
        /// Total number of trades in the last 24h.
        /// </summary>
        [JsonPropertyName("trades")]
        public string? Trades { get; set; }
    }
}
