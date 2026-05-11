using CryptoExchange.Net.Interfaces.Clients;
using System;

namespace Backpack.Net.Interfaces.Clients.SpotApi
{
    /// <summary>
    /// Backpack Spot API endpoints
    /// </summary>
    public interface IBackpackRestClientSpotApi : IRestApiClient<BackpackCredentials>, IDisposable
    {
        /// <summary>
        /// Endpoints related to retrieving market and system data
        /// </summary>
        public IBackpackRestClientSpotApiExchangeData ExchangeData { get; }
    }
}
