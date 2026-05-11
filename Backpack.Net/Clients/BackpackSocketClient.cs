using Backpack.Net.Clients.SpotApi;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Interfaces.Clients.SpotApi;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;

namespace Backpack.Net.Clients
{
    /// <inheritdoc cref="IBackpackSocketClient" />
    public class BackpackSocketClient : BaseSocketClient<BackpackEnvironment, BackpackCredentials>, IBackpackSocketClient
    {
        #region Properties
        /// <inheritdoc />
        public IBackpackSocketClientSpotApi SpotApi { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Create a new instance of BackpackSocketClient
        /// </summary>
        public BackpackSocketClient(Action<BackpackSocketOptions>? optionsDelegate = null)
            : this(Options.Create(ApplyOptionsDelegate(optionsDelegate)), null)
        {
        }

        /// <summary>
        /// Create a new instance of BackpackSocketClient
        /// </summary>
        public BackpackSocketClient(IOptions<BackpackSocketOptions> options, ILoggerFactory? loggerFactory = null)
            : base(loggerFactory, "Backpack")
        {
            Initialize(options.Value);
            SpotApi = AddApiClient(new BackpackSocketClientSpotApi(_logger, options.Value));
        }
        #endregion

        #region Methods
        /// <summary>
        /// Set the default options to be used when creating new clients
        /// </summary>
        public static void SetDefaultOptions(Action<BackpackSocketOptions> optionsDelegate)
        {
            BackpackSocketOptions.Default = ApplyOptionsDelegate(optionsDelegate);
        }
        #endregion
    }
}
