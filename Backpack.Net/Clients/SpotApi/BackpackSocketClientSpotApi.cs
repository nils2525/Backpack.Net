using Backpack.Net.Clients.MessageHandlers;
using Backpack.Net.Interfaces.Clients.SpotApi;
using Backpack.Net.Objects.Options;
using Backpack.Net.Objects.Sockets;
using Backpack.Net.Objects.Sockets.Subscriptions;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.SpotApi
{
    /// <summary>
    /// Client providing access to the Backpack Spot websocket API
    /// </summary>
    internal partial class BackpackSocketClientSpotApi : SocketApiClient<BackpackEnvironment, BackpackAuthenticationProvider, BackpackCredentials>, IBackpackSocketClientSpotApi
    {
        #region Fields
        protected override ErrorMapping ErrorMapping => BackpackErrors.Errors;
        #endregion

        #region Constructors
        internal BackpackSocketClientSpotApi(ILogger logger, BackpackSocketOptions options)
            : base(logger, options.Environment.SocketClientSpotAddress, options, options.SpotOptions)
        {
            RateLimiter = BackpackExchange.RateLimiter.BackpackSocket;
        }
        #endregion

        #region Methods
        private static DateTime ConvertMicros(long? micros, DateTime fallback)
        {
            if (!micros.HasValue || micros.Value == 0)
                return fallback;

            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks(micros.Value * 10);
        }

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer()
            => new SystemTextJsonMessageSerializer(BackpackExchange._serializerContext);

        /// <inheritdoc />
        public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType)
            => new BackpackSocketMessageHandler();

        /// <inheritdoc />
        protected override BackpackAuthenticationProvider CreateAuthenticationProvider(BackpackCredentials credentials)
            => new BackpackAuthenticationProvider(credentials);

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
            => BackpackExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);

        /// <inheritdoc />
        public async Task<CallResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default)
        {
            var internalHandler = new Action<DateTime, string?, BackpackTickerEnvelope>((receiveTime, originalData, envelope) =>
            {
                var data = envelope.Data;
                var timestamp = ConvertMicros(data.EventTimestamp, receiveTime);
                onMessage(
                    new DataEvent<BackpackTickerUpdate>(BackpackExchange.ExchangeName, data, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(envelope.Stream ?? string.Empty)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset()));
            });

            var subscription = new BackpackSubscription<BackpackTickerEnvelope>(_logger, "ticker", symbol, internalHandler, false);
            return await SubscribeAsync(BaseAddress, subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<CallResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<BackpackTradeUpdate>> onMessage, CancellationToken ct = default)
        {
            var internalHandler = new Action<DateTime, string?, BackpackTradeEnvelope>((receiveTime, originalData, envelope) =>
            {
                var data = envelope.Data;
                var timestamp = ConvertMicros(data.TradeTime ?? data.EventTimestamp, receiveTime);
                onMessage(
                    new DataEvent<BackpackTradeUpdate>(BackpackExchange.ExchangeName, data, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(envelope.Stream ?? string.Empty)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset()));
            });

            var subscription = new BackpackSubscription<BackpackTradeEnvelope>(_logger, "trade", symbol, internalHandler, false);
            return await SubscribeAsync(BaseAddress, subscription, ct).ConfigureAwait(false);
        }
        #endregion
    }
}
