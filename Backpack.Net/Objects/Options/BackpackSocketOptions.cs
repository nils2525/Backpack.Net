using CryptoExchange.Net.Objects.Options;

namespace Backpack.Net.Objects.Options
{
    /// <summary>
    /// Options for the BackpackSocketClient
    /// </summary>
    public class BackpackSocketOptions : SocketExchangeOptions<BackpackEnvironment, BackpackCredentials>
    {
        /// <summary>
        /// Default options for new clients
        /// </summary>
        internal static BackpackSocketOptions Default { get; set; } = new BackpackSocketOptions
        {
            Environment = BackpackEnvironment.Live,
            MaxSocketConnections = 10,
            SocketSubscriptionsCombineTarget = 1,
            SocketIndividualSubscriptionCombineTarget = 1
        };

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackSocketOptions()
        {
            Default?.Set(this);
        }

        /// <summary>
        /// Spot API options
        /// </summary>
        public SocketApiOptions SpotOptions { get; private set; } = new SocketApiOptions();

        internal BackpackSocketOptions Set(BackpackSocketOptions targetOptions)
        {
            targetOptions = base.Set<BackpackSocketOptions>(targetOptions);
            targetOptions.SpotOptions = SpotOptions.Set(targetOptions.SpotOptions);
            return targetOptions;
        }
    }
}
