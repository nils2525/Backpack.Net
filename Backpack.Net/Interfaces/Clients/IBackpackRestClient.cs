using Backpack.Net.Interfaces.Clients.SpotApi;
using CryptoExchange.Net.Interfaces.Clients;

namespace Backpack.Net.Interfaces.Clients
{
    /// <summary>
    /// Client for accessing the Backpack REST API
    /// </summary>
    public interface IBackpackRestClient : IRestClient<BackpackCredentials>
    {
        /// <summary>
        /// Spot API endpoints
        /// </summary>
        public IBackpackRestClientSpotApi SpotApi { get; }
    }
}
