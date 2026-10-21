using System.Text.Json.Serialization;
using Backpack.Net.Converters;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Common Backpack stream event fields.</summary>
public class BackpackStreamUpdate
{
    /// <summary>[<c>e</c>] Native event type.</summary>
    [JsonPropertyName("e")]
    public string EventType { get; set; } = string.Empty;
    /// <summary>[<c>E</c>] WebSocket server emission time, in microseconds.</summary>
    [JsonPropertyName("E")]
    [JsonConverter(typeof(MicrosecondTimestampConverter))]
    public DateTime EventTime { get; set; }
    /// <summary>[<c>s</c>] Native market symbol.</summary>
    [JsonPropertyName("s")]
    public string Symbol { get; set; } = string.Empty;
}
