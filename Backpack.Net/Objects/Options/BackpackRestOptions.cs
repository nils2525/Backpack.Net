using CryptoExchange.Net.Objects.Options;

namespace Backpack.Net.Objects.Options
{
    /// <summary>
    /// Options for the BackpackRestClient
    /// </summary>
    public class BackpackRestOptions : RestExchangeOptions<BackpackEnvironment, BackpackCredentials>
    {
        /// <summary>
        /// Default options for new clients
        /// </summary>
        internal static BackpackRestOptions Default { get; set; } = new BackpackRestOptions
        {
            Environment = BackpackEnvironment.Live,
            AutoTimestamp = false
        };

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackRestOptions()
        {
            Default?.Set(this);
        }

        /// <summary>
        /// Spot API options
        /// </summary>
        public RestApiOptions SpotOptions { get; private set; } = new RestApiOptions();

        internal BackpackRestOptions Set(BackpackRestOptions targetOptions)
        {
            targetOptions = base.Set<BackpackRestOptions>(targetOptions);
            targetOptions.SpotOptions = SpotOptions.Set(targetOptions.SpotOptions);
            return targetOptions;
        }
    }
}
