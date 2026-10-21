using Backpack.Net.Converters;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Interfaces;
using CryptoExchange.Net.SharedApis;
using System.Text.Json.Serialization;

namespace Backpack.Net;

/// <summary>Backpack metadata. Official docs: https://docs.backpack.exchange/</summary>
public static class BackpackExchange
{
    #region Properties
    /// <summary>Native response and stream serialization metadata.</summary>
    internal static JsonSerializerContext SerializerContext { get; } = new BackpackSourceGenerationContext();

    /// <summary>Library exchange name.</summary>
    public static string ExchangeName => "Backpack";
    /// <summary>Native rate limits.</summary>
    public static BackpackRateLimiters RateLimiter { get; } = new();
    #endregion

    #region Methods
    /// <summary>Formats spot and linear perpetual symbols.</summary>
    public static string FormatSymbol(string baseAsset, string quoteAsset, TradingMode mode, DateTime? deliverTime = null)
        => mode switch { TradingMode.Spot => baseAsset.ToUpperInvariant() + "_" + quoteAsset.ToUpperInvariant(), TradingMode.PerpetualLinear => baseAsset.ToUpperInvariant() + "_" + quoteAsset.ToUpperInvariant() + "_PERP", _ => throw new NotSupportedException("Only spot and linear perpetual markets are supported.") };
    #endregion
}
