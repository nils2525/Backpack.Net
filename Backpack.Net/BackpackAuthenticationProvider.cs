using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;

namespace Backpack.Net;

/// <summary>Owns the Ed25519 credential lifetime for native Backpack clients.</summary>
internal sealed class BackpackAuthenticationProvider(BackpackCredentials credentials) : AuthenticationProvider<BackpackCredentials, BackpackCredentials>(credentials, credentials)
{
    /// <inheritdoc />
    public override void ProcessRequest(RestApiClient apiClient, RestRequestConfiguration requestConfig)
    {
        if (requestConfig.RequestDefinition.Authenticated)
            throw new NotSupportedException("This client exposes public Backpack market data endpoints only.");
    }
}
