using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack square-root initial or maintenance margin function.</summary>
public sealed class BackpackPositionImfFunction
{
    /// <summary>[<c>type</c>] Native function discriminator, currently sqrt.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    /// <summary>[<c>base</c>] Base margin fraction.</summary>
    [JsonPropertyName("base")]
    public decimal Base { get; set; }
    /// <summary>[<c>factor</c>] Square-root scaling factor.</summary>
    [JsonPropertyName("factor")]
    public decimal Factor { get; set; }
}
