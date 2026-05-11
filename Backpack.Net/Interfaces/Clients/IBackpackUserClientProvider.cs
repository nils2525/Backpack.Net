namespace Backpack.Net.Interfaces.Clients
{
    /// <summary>
    /// Provider for clients with credentials for specific users
    /// </summary>
    public interface IBackpackUserClientProvider
    {
        /// <summary>
        /// Initialize clients for a user
        /// </summary>
        void InitializeUserClient(string userIdentifier, BackpackCredentials credentials, BackpackEnvironment? environment = null);

        /// <summary>
        /// Reset cached clients for a user
        /// </summary>
        void ClearUserClients(string userIdentifier);

        /// <summary>
        /// Get the REST client for a user
        /// </summary>
        IBackpackRestClient GetRestClient(string userIdentifier, BackpackCredentials? credentials = null, BackpackEnvironment? environment = null);

        /// <summary>
        /// Get the socket client for a user
        /// </summary>
        IBackpackSocketClient GetSocketClient(string userIdentifier, BackpackCredentials? credentials = null, BackpackEnvironment? environment = null);
    }
}
