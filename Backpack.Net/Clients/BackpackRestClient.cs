using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Backpack.Net.Clients;

/// <inheritdoc cref="IBackpackRestClient" />
public sealed class BackpackRestClient : BaseRestClient<BackpackEnvironment, BackpackCredentials>, IBackpackRestClient
{
    #region Properties
    /// <inheritdoc />
    public IBackpackRestClientExchangeApi ExchangeApi { get; }
    #endregion

    #region Constructors
    /// <summary>Creates a configured native client.</summary>
    public BackpackRestClient(Action<BackpackRestOptions>? configure = null) : this(null, null, Options.Create(ApplyOptionsDelegate(configure))) { }
    /// <summary>Creates a native client with injected transport options.</summary>
    public BackpackRestClient(HttpClient? httpClient, ILoggerFactory? loggerFactory, IOptions<BackpackRestOptions> options) : base(loggerFactory, "Backpack")
    {
        Initialize(options.Value);
        ExchangeApi = AddApiClient(new BackpackRestClientExchangeApi(loggerFactory, httpClient, options.Value));
    }
    #endregion
}
