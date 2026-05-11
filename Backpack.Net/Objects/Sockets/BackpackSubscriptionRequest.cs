using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets
{
    /// <summary>
    /// Backpack websocket subscribe/unsubscribe payload (<see href="https://docs.backpack.exchange/#tag/Streams"/>).
    /// </summary>
    internal record BackpackSubscriptionRequest
    {
        [JsonPropertyName("method")]
        public string Method { get; set; } = string.Empty;

        [JsonPropertyName("params")]
        public string[] Params { get; set; } = [];

        [JsonPropertyName("signature")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[]? Signature { get; set; }
    }
}
