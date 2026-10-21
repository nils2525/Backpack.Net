using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Native public subscribe or unsubscribe request.</summary>
internal sealed class BackpackSubscriptionRequest
{
    /// <summary>[<c>method</c>] Subscription action.</summary>
    [JsonPropertyName("method")]
    public string Method { get; set; } = string.Empty;
    /// <summary>[<c>params</c>] Exact stream identifiers.</summary>
    [JsonPropertyName("params")]
    public string[] Streams { get; set; } = [];
}
