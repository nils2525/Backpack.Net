using Backpack.Net.Converters;
using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Filters;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Interfaces;
using CryptoExchange.Net.SharedApis;
using System;
using System.Text.Json;

namespace Backpack.Net
{
    /// <summary>
    /// Backpack Exchange information and configuration
    /// </summary>
    public static class BackpackExchange
    {
        /// <summary>
        /// Platform metadata
        /// </summary>
        public static PlatformInfo Metadata { get; } = new PlatformInfo(
            "Backpack",
            "Backpack",
            string.Empty,
            "https://backpack.exchange/",
            ["https://docs.backpack.exchange/"],
            PlatformType.CryptoCurrencyExchange,
            CentralizationType.Centralized);

        /// <summary>
        /// Exchange name
        /// </summary>
        public static string ExchangeName => "Backpack";

        /// <summary>
        /// Display name
        /// </summary>
        public static string DisplayName => "Backpack";

        /// <summary>
        /// Url to the main website
        /// </summary>
        public static string Url { get; } = "https://backpack.exchange";

        /// <summary>
        /// Urls to the API documentation
        /// </summary>
        public static string[] ApiDocsUrl { get; } = ["https://docs.backpack.exchange/"];

        /// <summary>
        /// Type of exchange
        /// </summary>
        public static ExchangeType Type { get; } = ExchangeType.CEX;

        internal static JsonSerializerOptions _serializerContext = SerializerOptions.WithConverters(JsonSerializerContextCache.GetOrCreate<BackpackSourceGenerationContext>());

        /// <summary>
        /// Aliases for Backpack assets
        /// </summary>
        public static AssetAliasConfiguration AssetAliases { get; } = new AssetAliasConfiguration
        {
            Aliases = []
        };

        /// <summary>
        /// Format a base and quote asset to a Backpack recognized symbol. Backpack uses the <c>BASE_QUOTE</c> format with uppercase tickers.
        /// </summary>
        public static string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverTime = null)
        {
            baseAsset = AssetAliases.CommonToExchangeName(baseAsset.ToUpperInvariant()).ToUpperInvariant();
            quoteAsset = AssetAliases.CommonToExchangeName(quoteAsset.ToUpperInvariant()).ToUpperInvariant();

            return baseAsset + "_" + quoteAsset;
        }

        /// <summary>
        /// Rate limiter configuration for the Backpack API
        /// </summary>
        public static BackpackRateLimiters RateLimiter { get; } = new BackpackRateLimiters();
    }

    /// <summary>
    /// Rate limiter configuration for the Backpack API
    /// </summary>
    public class BackpackRateLimiters
    {
        /// <summary>
        /// Event for when a rate limit is triggered
        /// </summary>
        public event Action<RateLimitEvent>? RateLimitTriggered;

        /// <summary>
        /// Event when the rate limit is updated.
        /// </summary>
        public event Action<RateLimitUpdateEvent>? RateLimitUpdated;

        internal BackpackRateLimiters()
        {
            Initialize();
        }

        private void Initialize()
        {
            // Backpack does not publish exact REST or websocket numeric rate limits in the public API docs as of writing.
            // The defaults below leave generous headroom and gate per host / per connection so a runaway loop does not flood the server.
            BackpackRest = new RateLimitGate("Backpack REST")
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, new LimitItemTypeFilter(RateLimitItemType.Request), 100, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            BackpackSocket = new RateLimitGate("Backpack Socket")
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerConnection, new LimitItemTypeFilter(RateLimitItemType.Request), 10, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));

            BackpackRest.RateLimitTriggered += x => RateLimitTriggered?.Invoke(x);
            BackpackRest.RateLimitUpdated += x => RateLimitUpdated?.Invoke(x);
            BackpackSocket.RateLimitTriggered += x => RateLimitTriggered?.Invoke(x);
            BackpackSocket.RateLimitUpdated += x => RateLimitUpdated?.Invoke(x);
        }

        internal IRateLimitGate BackpackRest { get; private set; } = null!;
        internal IRateLimitGate BackpackSocket { get; private set; } = null!;
    }
}
