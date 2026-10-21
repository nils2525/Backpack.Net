using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack StatusAndMessage response.</summary>
public class BackpackStatusAndMessage
{
    /// <summary>[<c>status</c>] Native availability state.</summary>
    [JsonPropertyName("status")]
    public Status Status { get; set; }

    /// <summary>[<c>message</c>] Optional status detail.</summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
