using Backpack.Net.Clients.SpotApi;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Interfaces.Clients.SpotApi;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;

namespace Backpack.Net.Clients
{
    /// <inheritdoc cref="IBackpackRestClient" />
    public class BackpackRestClient : BaseRestClient<BackpackEnvironment, BackpackCredentials>, IBackpackRestClient
    {
        #region Properties
        /// <inheritdoc />
        public IBackpackRestClientSpotApi SpotApi { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Create a new instance of the BackpackRestClient
        /// </summary>
        public BackpackRestClient(Action<BackpackRestOptions>? optionsDelegate = null)
            : this(null, null, Options.Create(ApplyOptionsDelegate(optionsDelegate)))
        {
        }

        /// <summary>
        /// Create a new instance of the BackpackRestClient
        /// </summary>
        public BackpackRestClient(HttpClient? httpClient, ILoggerFactory? loggerFactory, IOptions<BackpackRestOptions> options)
            : base(loggerFactory, "Backpack")
        {
            Initialize(options.Value);
            SpotApi = AddApiClient(new BackpackRestClientSpotApi(this, _logger, httpClient, options.Value));
        }
        #endregion

        #region Methods
        /// <summary>
        /// Set the default options to be used when creating new clients
        /// </summary>
        public static void SetDefaultOptions(Action<BackpackRestOptions> optionsDelegate)
        {
            BackpackRestOptions.Default = ApplyOptionsDelegate(optionsDelegate);
        }
        #endregion
    }
}
