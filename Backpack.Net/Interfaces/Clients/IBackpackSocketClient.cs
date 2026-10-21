using CryptoExchange.Net.Interfaces.Clients;

namespace Backpack.Net.Interfaces.Clients;

/// <summary>Backpack native Socket client.</summary>
public interface IBackpackSocketClient : ISocketClient<BackpackCredentials>
{
    /// <summary>Unified spot and perpetual API.</summary>
    IBackpackSocketClientExchangeApi ExchangeApi { get; }
}
