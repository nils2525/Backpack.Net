using System.Text.Json;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets
{
    /// <summary>
    /// Common envelope wrapping a Backpack websocket stream message (<see href="https://docs.backpack.exchange/#tag/Streams"/>).
    /// </summary>
    internal record BackpackStreamEnvelope
    {
        /// <summary>
        /// Stream name (e.g. <c>ticker.SOL_USDC</c>).
        /// </summary>
        [JsonPropertyName("stream")]
        public string? Stream { get; set; }

        /// <summary>
        /// Stream data payload.
        /// </summary>
        [JsonPropertyName("data")]
        public JsonElement Data { get; set; }
    }
}
