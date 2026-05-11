using Backpack.Net.Interfaces.Clients.SpotApi;
using CryptoExchange.Net.Interfaces.Clients;

namespace Backpack.Net.Interfaces.Clients
{
    /// <summary>
    /// Client for accessing the Backpack WebSocket API
    /// </summary>
    public interface IBackpackSocketClient : ISocketClient<BackpackCredentials>
    {
        /// <summary>
        /// Spot API endpoints
        /// </summary>
        public IBackpackSocketClientSpotApi SpotApi { get; }
    }
}
