using CryptoExchange.Net.Objects.Options;

namespace Backpack.Net.Objects.Options;

/// <summary>Backpack Rest transport options.</summary>
public sealed class BackpackRestOptions : RestExchangeOptions<BackpackEnvironment, BackpackCredentials>
{
    #region Properties
    /// <summary>Default transport options.</summary>
    internal static BackpackRestOptions Default { get; set; } = new() { Environment = BackpackEnvironment.Live };
    /// <summary>Native exchange API options.</summary>
    public RestApiOptions ExchangeOptions { get; private set; } = new();
    #endregion

    #region Constructors
    /// <summary>Creates transport options.</summary>
    public BackpackRestOptions() { Default?.Set(this); }
    #endregion

    #region Methods
    /// <summary>Copies all options.</summary>
    internal BackpackRestOptions Set(BackpackRestOptions target)
    {
        base.Set(target);
        ExchangeOptions.Set(target.ExchangeOptions);
        return target;
    }
    #endregion
}
