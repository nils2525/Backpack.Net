using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets
{
    /// <summary>
    /// Envelope wrapping a Backpack trade stream push. The framework routes by the type identifier extracted from the
    /// <c>stream</c> field (<c>trade.&lt;symbol&gt;</c>) and the symbol comes from the inner data payload.
    /// </summary>
    internal record BackpackTradeEnvelope
    {
        [JsonPropertyName("stream")]
        public string? Stream { get; set; }

        [JsonPropertyName("data")]
        public BackpackTradeUpdate Data { get; set; } = new BackpackTradeUpdate();
    }
}
