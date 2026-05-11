using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;
using System;

namespace Backpack.Net.Objects.Sockets.Subscriptions
{
    /// <summary>
    /// Generic Backpack websocket subscription. Routes messages of type <typeparamref name="T"/> using the topic filter
    /// captured by the message handler (symbol from <c>stream</c>).
    /// </summary>
    internal class BackpackSubscription<T> : Subscription
    {
        private readonly Action<DateTime, string?, T> _handler;
        private readonly string _streamType;
        private readonly string _symbol;

        public BackpackSubscription(ILogger logger, string streamType, string symbol, Action<DateTime, string?, T> handler, bool auth)
            : base(logger, auth)
        {
            _handler = handler;
            _streamType = streamType;
            _symbol = symbol;

            MessageRouter = MessageRouter.CreateWithTopicFilter<T>(streamType, symbol, DoHandleMessage);
        }

        protected override Query? GetSubQuery(SocketConnection connection)
        {
            return new BackpackQuery(new BackpackSubscriptionRequest
            {
                Method = "SUBSCRIBE",
                Params = [BuildStreamName()]
            }, Authenticated);
        }

        protected override Query? GetUnsubQuery(SocketConnection connection)
        {
            return new BackpackQuery(new BackpackSubscriptionRequest
            {
                Method = "UNSUBSCRIBE",
                Params = [BuildStreamName()]
            }, Authenticated);
        }

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, T message)
        {
            _handler.Invoke(receiveTime, originalData, message);
            return new CallResult(null);
        }

        private string BuildStreamName() => $"{_streamType}.{_symbol}";
    }
}
