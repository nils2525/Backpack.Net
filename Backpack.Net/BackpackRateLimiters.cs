using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Interfaces;

namespace Backpack.Net;

/// <summary>Backpack request budgets from https://support.backpack.exchange/exchange/api-and-developer-docs/faqs.</summary>
public sealed class BackpackRateLimiters
{
    #region Properties
    /// <summary>Conservative shared public request budget.</summary>
    internal IRateLimitGate Rest { get; } = new RateLimitGate("Backpack REST").AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, [], 2000, TimeSpan.FromMinutes(1), RateLimitWindowType.Sliding));
    #endregion

    #region Events
    /// <summary>Raised when a request must wait for a budget.</summary>
    public event Action<RateLimitEvent>? RateLimitTriggered;
    #endregion

    #region Constructors
    /// <summary>Initializes conservative public host budgets. Authenticated limits are per subaccount.</summary>
    public BackpackRateLimiters()
    {
        Rest.RateLimitTriggered += value => RateLimitTriggered?.Invoke(value);
    }
    #endregion
}
