using CryptoExchange.Net.Interfaces.Clients;

namespace Backpack.Net.Interfaces.Clients;

/// <summary>Backpack native Rest client.</summary>
public interface IBackpackRestClient : IRestClient<BackpackCredentials>
{
    /// <summary>Unified spot and perpetual API.</summary>
    IBackpackRestClientExchangeApi ExchangeApi { get; }
}
