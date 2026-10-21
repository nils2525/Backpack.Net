using Backpack.Net.Clients.MessageHandlers;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using Backpack.Net.Objects.Sockets;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System.Net.WebSockets;

namespace Backpack.Net.Clients;

/// <inheritdoc cref="IBackpackSocketClientExchangeApi" />
internal sealed class BackpackSocketClientExchangeApi : SocketApiClient<BackpackEnvironment, BackpackAuthenticationProvider, BackpackCredentials>, IBackpackSocketClientExchangeApi
{
    #region Properties
    /// <inheritdoc />
    protected override ErrorMapping ErrorMapping => BackpackErrors.Errors;
    #endregion

    #region Constructors
    /// <summary>Creates the native public stream transport.</summary>
    internal BackpackSocketClientExchangeApi(ILoggerFactory? loggerFactory, BackpackSocketOptions options) : base(loggerFactory, "Backpack", options.Environment.SocketClientAddress, options, options.ExchangeOptions)
    {
        // Errors have no correlation ID. One batched subscription per connection prevents misattribution.
        ClientOptions.SocketSubscriptionsCombineTarget = 1;
        ClientOptions.MaxConcurrentResubscriptionsPerSocket = 1;
        // Server Ping frames are answered automatically by the native WebSocket transport.
        KeepAliveInterval = TimeSpan.FromSeconds(30);
    }
    #endregion

    #region Methods
    private Task<WebSocketResult<UpdateSubscription>> SubscribeAsync<T>(IEnumerable<string> symbols, string channel, Action<DataEvent<T>> handler, CancellationToken ct) where T : BackpackStreamUpdate
    {
        var streams = symbols.Select(symbol => channel + "." + symbol).Distinct(StringComparer.Ordinal).ToArray();
        if (streams.Length == 0 || streams.Length > 50)
            throw new ArgumentException("Subscribe to between 1 and 50 markets per request.", nameof(symbols));
        var subscription = new BackpackSubscription<T>(_logger, streams, (time, original, data) =>
        {
            UpdateTimeOffset(data.Data.EventTime);
            handler(new DataEvent<T>("Backpack", data.Data, time, original).WithSymbol(data.Data.Symbol).WithStreamId(data.Stream).WithDataTimestamp(data.Data.EventTime, GetTimeOffset()).WithUpdateType(SocketUpdateType.Update));
        });
        return base.SubscribeAsync(BaseAddress, subscription, ct);
    }
    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(SerializerOptions.WithConverters(BackpackExchange.SerializerContext));
    /// <inheritdoc />
    protected override BackpackAuthenticationProvider CreateAuthenticationProvider(BackpackCredentials credentials) => new(credentials);
    /// <inheritdoc />
    public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new BackpackSocketMessageHandler();
    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null) => BackpackExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);
    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTradeUpdate>> handler, CancellationToken ct = default) => SubscribeAsync(symbols, "trade", handler, ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTickerUpdate>> handler, CancellationToken ct = default) => SubscribeAsync(symbols, "ticker", handler, ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackBookTickerUpdate>> handler, CancellationToken ct = default) => SubscribeAsync(symbols, "bookTicker", handler, ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackMarkPriceUpdate>> handler, CancellationToken ct = default) => SubscribeAsync(symbols, "markPrice", handler, ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackKlineUpdate>> handler, CancellationToken ct = default) => SubscribeAsync(symbols, "kline.1m", handler, ct);
    #endregion
}
