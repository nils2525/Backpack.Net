using CryptoExchange.Net.Objects.Options;

namespace Backpack.Net.Objects.Options;

/// <summary>Backpack Socket transport options.</summary>
public sealed class BackpackSocketOptions : SocketExchangeOptions<BackpackEnvironment, BackpackCredentials>
{
    #region Properties
    /// <summary>Default transport options.</summary>
    internal static BackpackSocketOptions Default { get; set; } = new() { Environment = BackpackEnvironment.Live, SocketSubscriptionsCombineTarget = 1, MaxConcurrentResubscriptionsPerSocket = 1 };
    /// <summary>Native exchange API options.</summary>
    public SocketApiOptions ExchangeOptions { get; private set; } = new();
    #endregion

    #region Constructors
    /// <summary>Creates transport options.</summary>
    public BackpackSocketOptions() { Default?.Set(this); }
    #endregion

    #region Methods
    /// <summary>Copies all options.</summary>
    internal BackpackSocketOptions Set(BackpackSocketOptions target)
    {
        base.Set(target);
        ExchangeOptions.Set(target.ExchangeOptions);
        return target;
    }
    #endregion
}
