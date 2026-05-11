using Backpack.Net.Interfaces.Clients.SpotApi;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.SpotApi
{
    /// <inheritdoc />
    internal class BackpackRestClientSpotApiExchangeData : IBackpackRestClientSpotApiExchangeData
    {
        private readonly BackpackRestClientSpotApi _baseClient;
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();

        internal BackpackRestClientSpotApiExchangeData(BackpackRestClientSpotApi baseClient)
        {
            _baseClient = baseClient;
        }

        /// <inheritdoc />
        public async Task<WebCallResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, "/api/v1/time", BackpackExchange.RateLimiter.BackpackRest, 1, false);
            var result = await _baseClient.SendAsync<long>(request, null, ct).ConfigureAwait(false);
            if (!result.Success)
                return result.As<DateTime>(default);

            return result.As(DateTimeOffset.FromUnixTimeMilliseconds(result.Data).UtcDateTime);
        }

        /// <inheritdoc />
        public Task<WebCallResult<BackpackMarket[]>> GetMarketsAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, "/api/v1/markets", BackpackExchange.RateLimiter.BackpackRest, 1, false);
            return _baseClient.SendAsync<BackpackMarket[]>(request, null, ct);
        }

        /// <inheritdoc />
        public Task<WebCallResult<BackpackMarket>> GetMarketAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new ParameterCollection
            {
                { "symbol", symbol }
            };
            var request = _definitions.GetOrCreate(HttpMethod.Get, "/api/v1/market", BackpackExchange.RateLimiter.BackpackRest, 1, false);
            return _baseClient.SendAsync<BackpackMarket>(request, parameters, ct);
        }

        /// <inheritdoc />
        public Task<WebCallResult<BackpackAsset[]>> GetAssetsAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, "/api/v1/assets", BackpackExchange.RateLimiter.BackpackRest, 1, false);
            return _baseClient.SendAsync<BackpackAsset[]>(request, null, ct);
        }

        /// <inheritdoc />
        public Task<WebCallResult<BackpackTicker>> GetTickerAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new ParameterCollection
            {
                { "symbol", symbol }
            };
            var request = _definitions.GetOrCreate(HttpMethod.Get, "/api/v1/ticker", BackpackExchange.RateLimiter.BackpackRest, 1, false);
            return _baseClient.SendAsync<BackpackTicker>(request, parameters, ct);
        }

        /// <inheritdoc />
        public Task<WebCallResult<BackpackTicker[]>> GetTickersAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, "/api/v1/tickers", BackpackExchange.RateLimiter.BackpackRest, 1, false);
            return _baseClient.SendAsync<BackpackTicker[]>(request, null, ct);
        }

        /// <inheritdoc />
        public Task<WebCallResult<BackpackDepth>> GetDepthAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new ParameterCollection
            {
                { "symbol", symbol }
            };
            var request = _definitions.GetOrCreate(HttpMethod.Get, "/api/v1/depth", BackpackExchange.RateLimiter.BackpackRest, 1, false);
            return _baseClient.SendAsync<BackpackDepth>(request, parameters, ct);
        }
    }
}
