using CryptoExchange.Net.Objects;

namespace Backpack.Net
{
    /// <summary>
    /// Backpack environments
    /// </summary>
    public class BackpackEnvironment : TradeEnvironment
    {
        /// <summary>
        /// Rest Spot API address
        /// </summary>
        public string RestClientSpotAddress { get; }

        /// <summary>
        /// Socket Spot API address
        /// </summary>
        public string SocketClientSpotAddress { get; }

        internal BackpackEnvironment(string name, string restSpotAddress, string streamSpotAddress)
            : base(name)
        {
            RestClientSpotAddress = restSpotAddress;
            SocketClientSpotAddress = streamSpotAddress;
        }

#pragma warning disable CS8618
        /// <summary>
        /// ctor for DI, use <see cref="CreateCustom"/> for creating a custom environment
        /// </summary>
        public BackpackEnvironment() : base(TradeEnvironmentNames.Live)
        { }
#pragma warning restore CS8618

        /// <summary>
        /// Get the Backpack environment by name
        /// </summary>
        public static BackpackEnvironment? GetEnvironmentByName(string? name)
            => name switch
            {
                TradeEnvironmentNames.Live => Live,
                "" => Live,
                null => Live,
                _ => default
            };

        /// <summary>
        /// Available environment names
        /// </summary>
        public static string[] All => [Live.Name];

        /// <summary>
        /// Live environment
        /// </summary>
        public static BackpackEnvironment Live { get; } =
            new BackpackEnvironment(
                TradeEnvironmentNames.Live,
                BackpackApiAddresses.Default.RestClientSpotAddress,
                BackpackApiAddresses.Default.SocketClientSpotAddress);

        /// <summary>
        /// Create a custom environment
        /// </summary>
        public static BackpackEnvironment CreateCustom(string name, string spotRestAddress, string spotSocketStreamAddress)
            => new BackpackEnvironment(name, spotRestAddress, spotSocketStreamAddress);
    }
}
