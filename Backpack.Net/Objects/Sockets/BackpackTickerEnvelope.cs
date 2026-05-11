using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets
{
    /// <summary>
    /// Envelope wrapping a Backpack ticker stream push. The framework routes by the type identifier extracted from the
    /// <c>stream</c> field (<c>ticker.&lt;symbol&gt;</c>) and the symbol comes from the inner data payload.
    /// </summary>
    internal record BackpackTickerEnvelope
    {
        [JsonPropertyName("stream")]
        public string? Stream { get; set; }

        [JsonPropertyName("data")]
        public BackpackTickerUpdate Data { get; set; } = new BackpackTickerUpdate();
    }
}
