using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Native Backpack stream envelope.</summary>
public sealed class BackpackStreamEnvelope<T>
{
    /// <summary>[<c>stream</c>] Exact native stream name.</summary>
    [JsonPropertyName("stream")]
    public string Stream { get; set; } = string.Empty;
    /// <summary>[<c>data</c>] Stream payload.</summary>
    [JsonPropertyName("data")]
    public T Data { get; set; } = default!;
}
