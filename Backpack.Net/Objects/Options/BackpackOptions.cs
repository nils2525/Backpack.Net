using CryptoExchange.Net.Objects.Options;

namespace Backpack.Net.Objects.Options;

/// <summary>Backpack library configuration.</summary>
public sealed class BackpackOptions : LibraryOptions<BackpackRestOptions, BackpackSocketOptions, BackpackCredentials, BackpackEnvironment>
{
    /// <summary>Creates options, applying common settings unless a transport explicitly overrides them.</summary>
    public static BackpackOptions Create(Action<BackpackOptions>? configure = null)
    {
        var options = new BackpackOptions();
        options.Rest.Environment = null!;
        options.Socket.Environment = null!;
        configure?.Invoke(options);
        options.Rest.Environment ??= options.Environment ?? BackpackEnvironment.Live;
        options.Socket.Environment ??= options.Environment ?? BackpackEnvironment.Live;
        options.Rest.ApiCredentials ??= options.ApiCredentials;
        options.Socket.ApiCredentials ??= options.ApiCredentials;
        return options;
    }
}
