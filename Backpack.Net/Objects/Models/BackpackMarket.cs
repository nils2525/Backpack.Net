using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models
{
    /// <summary>
    /// A Backpack market (trading pair) definition.
    /// </summary>
    public record BackpackMarket
    {
        /// <summary>
        /// Market symbol (e.g. <c>SOL_USDC</c>).
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// Base asset (e.g. <c>SOL</c>).
        /// </summary>
        [JsonPropertyName("baseSymbol")]
        public string BaseSymbol { get; set; } = string.Empty;

        /// <summary>
        /// Quote asset (e.g. <c>USDC</c>).
        /// </summary>
        [JsonPropertyName("quoteSymbol")]
        public string QuoteSymbol { get; set; } = string.Empty;

        /// <summary>
        /// Market type (<c>SPOT</c>, <c>PERP</c>, <c>IPERP</c>, <c>DATED</c>, <c>PREDICTION</c>, <c>RFQ</c>).
        /// </summary>
        [JsonPropertyName("marketType")]
        public string MarketType { get; set; } = string.Empty;

        /// <summary>
        /// Tick-size filters for this market.
        /// </summary>
        [JsonPropertyName("filters")]
        public BackpackMarketFilters? Filters { get; set; }

        /// <summary>
        /// Order book state (e.g. <c>Open</c>, <c>Closed</c>, <c>PostOnly</c>, <c>LimitOnly</c>).
        /// </summary>
        [JsonPropertyName("orderBookState")]
        public string? OrderBookState { get; set; }

        /// <summary>
        /// Creation timestamp (ISO 8601).
        /// </summary>
        [JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }
    }
}
