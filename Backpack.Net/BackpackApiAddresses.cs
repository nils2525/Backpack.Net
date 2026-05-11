namespace Backpack.Net
{
    /// <summary>
    /// Backpack Exchange API addresses
    /// </summary>
    public class BackpackApiAddresses
    {
        /// <summary>
        /// The address used by the Backpack REST API
        /// </summary>
        public string RestClientSpotAddress { get; set; } = string.Empty;

        /// <summary>
        /// The address used by the Backpack WebSocket API
        /// </summary>
        public string SocketClientSpotAddress { get; set; } = string.Empty;

        /// <summary>
        /// The default addresses for the Backpack API
        /// </summary>
        public static BackpackApiAddresses Default { get; } = new BackpackApiAddresses
        {
            RestClientSpotAddress = "https://api.backpack.exchange",
            SocketClientSpotAddress = "wss://ws.backpack.exchange/"
        };
    }
}
