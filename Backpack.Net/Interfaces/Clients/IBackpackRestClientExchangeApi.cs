using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;

namespace Backpack.Net.Interfaces.Clients;

/// <summary>Native Backpack public REST endpoints for spot and perpetual markets.</summary>
public interface IBackpackRestClientExchangeApi : IRestApiClient<BackpackCredentials>
{
    /// <summary>Gets the latest public trades. <see href="https://docs.backpack.exchange/#tag/Trades/operation/get_recent_trades" /></summary>
    Task<HttpResult<BackpackTrade[]>> GetRecentTradesAsync(string symbol, int limit = 1, CancellationToken ct = default);

    /// <summary>Assets. <see href="https://docs.backpack.exchange/#tag/Assets/operation/get_assets" /></summary>
    Task<HttpResult<BackpackMarketAsset[]>> GetAssetsAsync(CancellationToken ct = default);

    /// <summary>Markets. <see href="https://docs.backpack.exchange/#tag/Markets/operation/get_markets" /></summary>
    Task<HttpResult<BackpackMarket[]>> GetMarketsAsync(CancellationToken ct = default);

    /// <summary>Tickers. <see href="https://docs.backpack.exchange/#tag/Markets/operation/get_tickers" /></summary>
    Task<HttpResult<BackpackTicker[]>> GetTickersAsync(CancellationToken ct = default);

    /// <summary>Status. <see href="https://docs.backpack.exchange/#tag/System/operation/get_status" /></summary>
    Task<HttpResult<BackpackStatusAndMessage>> GetStatusAsync(CancellationToken ct = default);

    /// <summary>Depth. <see href="https://docs.backpack.exchange/#tag/Markets/operation/get_depth" /></summary>
    Task<HttpResult<BackpackDepth>> GetDepthAsync(string symbol, int limit = 5, CancellationToken ct = default);

    /// <summary>Gets a rolling ticker. HTTP 204 denotes no observations in the window. <see href="https://docs.backpack.exchange/#tag/Markets/operation/get_ticker" /></summary>
    Task<HttpResult<BackpackTicker>> GetTickerAsync(string symbol, CancellationToken ct = default);

}
