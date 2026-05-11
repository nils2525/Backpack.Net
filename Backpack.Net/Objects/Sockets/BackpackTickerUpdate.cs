using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets
{
    /// <summary>
    /// Ticker update payload pushed by the Backpack websocket <c>ticker.&lt;symbol&gt;</c> stream
    /// (<see href="https://docs.backpack.exchange/#tag/Streams/Ticker"/>).
    /// </summary>
    public record BackpackTickerUpdate
    {
        /// <summary>
        /// Event type (<c>ticker</c>).
        /// </summary>
        [JsonPropertyName("e")]
        public string? EventType { get; set; }

        /// <summary>
        /// Event timestamp (microseconds).
        /// </summary>
        [JsonPropertyName("E")]
        public long? EventTimestamp { get; set; }

        /// <summary>
        /// Market symbol (e.g. <c>SOL_USDC</c>).
        /// </summary>
        [JsonPropertyName("s")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// 24h opening price.
        /// </summary>
        [JsonPropertyName("o")]
        public decimal? OpenPrice { get; set; }

        /// <summary>
        /// Latest price.
        /// </summary>
        [JsonPropertyName("c")]
        public decimal? LastPrice { get; set; }

        /// <summary>
        /// 24h high price.
        /// </summary>
        [JsonPropertyName("h")]
        public decimal? HighPrice { get; set; }

        /// <summary>
        /// 24h low price.
        /// </summary>
        [JsonPropertyName("l")]
        public decimal? LowPrice { get; set; }

        /// <summary>
        /// 24h base-asset volume.
        /// </summary>
        [JsonPropertyName("v")]
        public decimal? Volume { get; set; }

        /// <summary>
        /// 24h quote-asset volume.
        /// </summary>
        [JsonPropertyName("V")]
        public decimal? QuoteVolume { get; set; }

        /// <summary>
        /// 24h trade count.
        /// </summary>
        [JsonPropertyName("n")]
        public long? TradeCount { get; set; }
    }
}
