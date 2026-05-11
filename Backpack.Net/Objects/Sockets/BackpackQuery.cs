using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace Backpack.Net.Objects.Sockets
{
    /// <summary>
    /// Fire-and-forget subscribe/unsubscribe query. Backpack does not echo a correlation id back, so this query does
    /// not expect a response - the framework treats it as immediately confirmed once written to the socket.
    /// </summary>
    internal class BackpackQuery : Query<object>
    {
        public BackpackQuery(BackpackSubscriptionRequest request, bool authenticated, int weight = 1)
            : base(request, authenticated, weight)
        {
            ExpectsResponse = false;
            MessageRouter = MessageRouter.Create();
        }
    }
}
