using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>Native Backpack OrderBookState values.</summary>
[JsonConverter(typeof(EnumConverter<OrderBookState>))]
public enum OrderBookState
{
    /// <summary>[<c>Open</c>] Open.</summary>
    [Map("Open")]
    Open,
    /// <summary>[<c>Closed</c>] Closed.</summary>
    [Map("Closed")]
    Closed,
    /// <summary>[<c>CancelOnly</c>] CancelOnly.</summary>
    [Map("CancelOnly")]
    CancelOnly,
    /// <summary>[<c>LimitOnly</c>] LimitOnly.</summary>
    [Map("LimitOnly")]
    LimitOnly,
    /// <summary>[<c>PostOnly</c>] PostOnly.</summary>
    [Map("PostOnly")]
    PostOnly,
}
