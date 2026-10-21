using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Subscription errors carry a null correlation ID.</summary>
internal sealed class BackpackSocketErrorEnvelope
{
    /// <summary>[<c>id</c>] Always null in observed subscription errors, even with a supplied request ID.</summary>
    [JsonPropertyName("id")]
    public long? Id { get; set; }
    /// <summary>[<c>error</c>] Native error.</summary>
    [JsonPropertyName("error")]
    public BackpackSocketError Error { get; set; } = null!;
}
