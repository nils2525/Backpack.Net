using Backpack.Net.Objects.Sockets;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Interfaces.Clients.SpotApi
{
    /// <summary>
    /// Backpack Spot streams
    /// </summary>
    public interface IBackpackSocketClientSpotApi : ISocketApiClient<BackpackCredentials>, IDisposable
    {
        /// <summary>
        /// Subscribe to ticker updates for a single market
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Ticker" /><br />
        /// Endpoint:<br />
        /// wss://ws.backpack.exchange/
        /// </para>
        /// </summary>
        Task<CallResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to trade updates for a single market
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Trade" /><br />
        /// Endpoint:<br />
        /// wss://ws.backpack.exchange/
        /// </para>
        /// </summary>
        Task<CallResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<BackpackTradeUpdate>> onMessage, CancellationToken ct = default);
    }
}
