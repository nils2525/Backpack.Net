using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets
{
    /// <summary>
    /// Trade update payload pushed by the Backpack websocket <c>trade.&lt;symbol&gt;</c> stream
    /// (<see href="https://docs.backpack.exchange/#tag/Streams/Trade"/>).
    /// </summary>
    public record BackpackTradeUpdate
    {
        /// <summary>
        /// Event type (<c>trade</c>).
        /// </summary>
        [JsonPropertyName("e")]
        public string? EventType { get; set; }

        /// <summary>
        /// Event timestamp in microseconds.
        /// </summary>
        [JsonPropertyName("E")]
        public long? EventTimestamp { get; set; }

        /// <summary>
        /// Market symbol (e.g. <c>SOL_USDC</c>).
        /// </summary>
        [JsonPropertyName("s")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// Trade price.
        /// </summary>
        [JsonPropertyName("p")]
        public decimal? Price { get; set; }

        /// <summary>
        /// Trade quantity (base asset).
        /// </summary>
        [JsonPropertyName("q")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// Buyer order id.
        /// </summary>
        [JsonPropertyName("b")]
        public string? BuyerOrderId { get; set; }

        /// <summary>
        /// Seller order id.
        /// </summary>
        [JsonPropertyName("a")]
        public string? SellerOrderId { get; set; }

        /// <summary>
        /// Trade time in microseconds.
        /// </summary>
        [JsonPropertyName("T")]
        public long? TradeTime { get; set; }

        /// <summary>
        /// True when the buyer is the maker (i.e. the taker sold).
        /// </summary>
        [JsonPropertyName("m")]
        public bool? IsBuyerMaker { get; set; }

        /// <summary>
        /// Trade sequence id.
        /// </summary>
        [JsonPropertyName("t")]
        public long? TradeId { get; set; }
    }
}
