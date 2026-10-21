using CryptoExchange.Net.Objects;

namespace Backpack.Net;

/// <summary>Backpack API environment.</summary>
public sealed class BackpackEnvironment : TradeEnvironment
{
    #region Properties
    /// <summary>REST address.</summary>
    public string RestClientAddress { get; }
    /// <summary>WebSocket address.</summary>
    public string SocketClientAddress { get; }
    /// <summary>Live Backpack endpoints.</summary>
    public static BackpackEnvironment Live { get; } = new("Live", "https://api.backpack.exchange", "wss://ws.backpack.exchange");
    /// <summary>Available environments.</summary>
    public static string[] All => [Live.Name];
    #endregion

    #region Constructors
    private BackpackEnvironment(string name, string rest, string socket) : base(name)
    {
        RestClientAddress = rest;
        SocketClientAddress = socket;
    }
    #endregion

    #region Methods
    /// <summary>Creates a custom environment, including local replay endpoints.</summary>
    public static BackpackEnvironment CreateCustom(string name, string restAddress, string socketAddress) => new(name, restAddress, socketAddress);
    #endregion
}
