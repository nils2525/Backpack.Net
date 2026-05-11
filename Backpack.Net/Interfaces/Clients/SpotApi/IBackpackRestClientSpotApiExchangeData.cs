using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Interfaces.Clients.SpotApi
{
    /// <summary>
    /// Backpack market and system endpoints
    /// </summary>
    public interface IBackpackRestClientSpotApiExchangeData
    {
        /// <summary>
        /// Get server time
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/System/operation/get_time" />
        /// </para>
        /// </summary>
        Task<WebCallResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default);

        /// <summary>
        /// Get all markets supported by the exchange
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_markets" />
        /// </para>
        /// </summary>
        Task<WebCallResult<BackpackMarket[]>> GetMarketsAsync(CancellationToken ct = default);

        /// <summary>
        /// Get a single market
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_market" />
        /// </para>
        /// </summary>
        Task<WebCallResult<BackpackMarket>> GetMarketAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get available assets and their network configuration
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Assets/operation/get_assets" />
        /// </para>
        /// </summary>
        Task<WebCallResult<BackpackAsset[]>> GetAssetsAsync(CancellationToken ct = default);

        /// <summary>
        /// Get the 24hr ticker for a single market
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_ticker" />
        /// </para>
        /// </summary>
        Task<WebCallResult<BackpackTicker>> GetTickerAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get 24hr tickers for all markets
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_tickers" />
        /// </para>
        /// </summary>
        Task<WebCallResult<BackpackTicker[]>> GetTickersAsync(CancellationToken ct = default);

        /// <summary>
        /// Get the current order book depth for a market
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_depth" />
        /// </para>
        /// </summary>
        Task<WebCallResult<BackpackDepth>> GetDepthAsync(string symbol, CancellationToken ct = default);
    }
}
