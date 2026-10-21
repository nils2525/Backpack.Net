using Backpack.Net.Clients.MessageHandlers;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;

namespace Backpack.Net.Clients;

/// <inheritdoc cref="IBackpackRestClientExchangeApi" />
internal sealed class BackpackRestClientExchangeApi : RestApiClient<BackpackEnvironment, BackpackAuthenticationProvider, BackpackCredentials>, IBackpackRestClientExchangeApi
{
    #region Fields
    private static readonly RequestDefinitionCache Definitions = new();
    #endregion

    #region Properties
    /// <inheritdoc />
    protected override ErrorMapping ErrorMapping => BackpackErrors.Errors;

    /// <inheritdoc />
    protected override IRestMessageHandler MessageHandler { get; } = new BackpackRestMessageHandler();

    #endregion

    #region Constructors
    /// <summary>Creates the unified public REST API transport.</summary>
    internal BackpackRestClientExchangeApi(ILoggerFactory? loggerFactory, HttpClient? httpClient, BackpackRestOptions options) : base(loggerFactory, "Backpack", httpClient, options.Environment.RestClientAddress, options, options.ExchangeOptions) { }

    #endregion

    #region Methods
    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(SerializerOptions.WithConverters(BackpackExchange.SerializerContext));
    /// <inheritdoc />
    protected override BackpackAuthenticationProvider CreateAuthenticationProvider(BackpackCredentials credentials) => new(credentials);
    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null) => BackpackExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);
    /// <inheritdoc />
    public Task<HttpResult<BackpackMarketAsset[]>> GetAssetsAsync(CancellationToken ct = default)
    {
        var definition = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/assets", BackpackExchange.RateLimiter.Rest);
        return SendAsync<BackpackMarketAsset[]>(definition, null, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BackpackTrade[]>> GetRecentTradesAsync(string symbol, int limit = 1, CancellationToken ct = default)
    {
        if (limit is < 1 or > 1000)
            throw new ArgumentOutOfRangeException(nameof(limit), "Backpack returns between 1 and 1000 recent trades.");
        var definition = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/trades", BackpackExchange.RateLimiter.Rest);
        return SendAsync<BackpackTrade[]>(definition, new Parameters(new ParameterSerializationSettings()) { { "symbol", symbol }, { "limit", limit } }, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BackpackMarket[]>> GetMarketsAsync(CancellationToken ct = default)
    {
        var definition = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/markets", BackpackExchange.RateLimiter.Rest);
        return SendAsync<BackpackMarket[]>(definition, null, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BackpackTicker[]>> GetTickersAsync(CancellationToken ct = default)
    {
        var definition = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/tickers", BackpackExchange.RateLimiter.Rest);
        return SendAsync<BackpackTicker[]>(definition, null, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BackpackStatusAndMessage>> GetStatusAsync(CancellationToken ct = default)
    {
        var definition = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/status", BackpackExchange.RateLimiter.Rest);
        return SendAsync<BackpackStatusAndMessage>(definition, null, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BackpackDepth>> GetDepthAsync(string symbol, int limit = 5, CancellationToken ct = default)
    {
        var definition = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/depth", BackpackExchange.RateLimiter.Rest);
        return SendAsync<BackpackDepth>(definition, new Parameters(new ParameterSerializationSettings()) { { "symbol", symbol }, { "limit", limit } }, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BackpackTicker>> GetTickerAsync(string symbol, CancellationToken ct = default)
    {
        var definition = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/ticker", BackpackExchange.RateLimiter.Rest);
        return SendAsync<BackpackTicker>(definition, new Parameters(new ParameterSerializationSettings()) { { "symbol", symbol } }, ct);
    }

    #endregion
}
