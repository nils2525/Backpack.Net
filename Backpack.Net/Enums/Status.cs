using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>Native Backpack Status values.</summary>
[JsonConverter(typeof(EnumConverter<Status>))]
public enum Status
{
    /// <summary>[<c>Ok</c>] Ok.</summary>
    [Map("Ok")]
    Ok,
    /// <summary>[<c>Maintenance</c>] Maintenance.</summary>
    [Map("Maintenance")]
    Maintenance,
}
