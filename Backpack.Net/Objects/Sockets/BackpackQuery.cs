using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace Backpack.Net.Objects.Sockets;

/// <summary>Waits for uncorrelated subscription errors before assuming successful registration.</summary>
internal sealed class BackpackQuery : Query<object>
{
    /// <summary>Creates an error-aware public stream request.</summary>
    internal BackpackQuery(BackpackSubscriptionRequest request) : base(request, false, 1)
    {
        // Public probes on 2026-10-21 return only errors, with id:null; there is no success acknowledgement.
        RequestTimeout = TimeSpan.FromSeconds(1);
        TimeoutBehavior = TimeoutBehavior.Succeed;
        MessageRouter = MessageRouter.CreateForQuery<BackpackSocketErrorEnvelope, object>("error", (connection, time, original, data) =>
            CallResult.Fail<object>(new ServerError(data.Error.Code, new ErrorInfo(ErrorType.Unknown, false, data.Error.Message))));
    }
}
