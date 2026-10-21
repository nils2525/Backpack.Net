using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Native subscription error details.</summary>
internal sealed class BackpackSocketError
{
    /// <summary>[<c>code</c>] Error code.</summary>
    [JsonPropertyName("code")]
    public int Code { get; set; }
    /// <summary>[<c>message</c>] Error message.</summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}
