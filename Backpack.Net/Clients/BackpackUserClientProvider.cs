using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using CryptoExchange.Net.Clients;

namespace Backpack.Net.Clients
{
    /// <inheritdoc />
    public class BackpackUserClientProvider : UserClientProvider<
        IBackpackRestClient,
        IBackpackSocketClient,
        BackpackRestOptions,
        BackpackSocketOptions,
        BackpackCredentials,
        BackpackEnvironment
        >, IBackpackUserClientProvider
    {
        #region Properties

        /// <inheritdoc />
        public override string ExchangeName => BackpackExchange.ExchangeName;

        #endregion

        #region Constructors

        private BackpackUserClientProvider(BackpackOptions options)
            : this(null, null, Options.Create(options.Rest), Options.Create(options.Socket)) { }

        /// <summary>Creates a user-client provider with one resolved transport configuration.</summary>
        /// <param name="optionsDelegate">Options to use for created clients</param>
        public BackpackUserClientProvider(Action<BackpackOptions>? optionsDelegate = null)
            : this(BackpackOptions.Create(optionsDelegate))
        {
        }

        /// <summary>Creates a provider using dependency-injected HTTP, logging and transport options.</summary>
        public BackpackUserClientProvider(
            HttpClient? httpClient,
            ILoggerFactory? loggerFactory,
            IOptions<BackpackRestOptions> restOptions,
            IOptions<BackpackSocketOptions> socketOptions)
            : base(httpClient, loggerFactory, restOptions, socketOptions)
        {
        }

        #endregion

        #region Methods

        /// <inheritdoc />
        protected override IBackpackRestClient ConstructRestClient(HttpClient client, ILoggerFactory? loggerFactory, IOptions<BackpackRestOptions> options)
            => new BackpackRestClient(client, loggerFactory, options);
        /// <inheritdoc />
        protected override IBackpackSocketClient ConstructSocketClient(ILoggerFactory? loggerFactory, IOptions<BackpackSocketOptions> options)
            => new BackpackSocketClient(options, loggerFactory);

        #endregion
    }
}
