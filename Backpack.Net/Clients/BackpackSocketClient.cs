using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Backpack.Net.Clients;

/// <inheritdoc cref="IBackpackSocketClient" />
public sealed class BackpackSocketClient : BaseSocketClient<BackpackEnvironment, BackpackCredentials>, IBackpackSocketClient
{
    #region Properties
    /// <inheritdoc />
    public IBackpackSocketClientExchangeApi ExchangeApi { get; }
    #endregion

    #region Constructors
    /// <summary>Creates a configured native client.</summary>
    public BackpackSocketClient(Action<BackpackSocketOptions>? configure = null) : this(Options.Create(ApplyOptionsDelegate(configure)), null) { }
    /// <summary>Creates a native client with injected transport options.</summary>
    public BackpackSocketClient(IOptions<BackpackSocketOptions> options, ILoggerFactory? loggerFactory = null) : base(loggerFactory, "Backpack")
    {
        Initialize(options.Value);
        ExchangeApi = AddApiClient(new BackpackSocketClientExchangeApi(loggerFactory, options.Value));
    }
    #endregion
}
