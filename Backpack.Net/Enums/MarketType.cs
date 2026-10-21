using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>Native Backpack MarketType values.</summary>
[JsonConverter(typeof(EnumConverter<MarketType>))]
public enum MarketType
{
    /// <summary>[<c>SPOT</c>] SPOT.</summary>
    [Map("SPOT")]
    Spot,
    /// <summary>[<c>PERP</c>] PERP.</summary>
    [Map("PERP")]
    Perp,
    /// <summary>[<c>IPERP</c>] IPERP.</summary>
    [Map("IPERP")]
    Iperp,
    /// <summary>[<c>DATED</c>] DATED.</summary>
    [Map("DATED")]
    Dated,
    /// <summary>[<c>PREDICTION</c>] PREDICTION.</summary>
    [Map("PREDICTION")]
    Prediction,
    /// <summary>[<c>RFQ</c>] RFQ.</summary>
    [Map("RFQ")]
    Rfq,
}
