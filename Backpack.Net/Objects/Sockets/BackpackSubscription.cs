using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Owns one explicit native stream batch and its resubscription requests.</summary>
internal sealed class BackpackSubscription<T> : Subscription where T : BackpackStreamUpdate
{
    #region Fields
    private readonly string[] _streams;
    #endregion

    #region Constructors
    /// <summary>Creates a batch with exact stream routing.</summary>
    internal BackpackSubscription(ILogger logger, string[] streams, Action<DateTime, string?, BackpackStreamEnvelope<T>> handler) : base(logger, false)
    {
        _streams = streams;
        IndividualSubscriptionCount = streams.Length;
        MessageRouter = MessageRouter.CreateForEvent<BackpackStreamEnvelope<T>>(streams, (connection, time, original, message) =>
        {
            handler(time, original, message);
            return CallResult.Ok();
        });
    }
    #endregion

    #region Methods
    /// <inheritdoc />
    protected override Query GetSubQuery(SocketConnection connection) => new BackpackQuery(new BackpackSubscriptionRequest { Method = "SUBSCRIBE", Streams = _streams });
    /// <inheritdoc />
    protected override Query GetUnsubQuery(SocketConnection connection) => new BackpackQuery(new BackpackSubscriptionRequest { Method = "UNSUBSCRIBE", Streams = _streams });
    #endregion
}
