using CryptoExchange.Net.Authentication;

namespace Backpack.Net;

/// <summary>Backpack Ed25519 credentials. Private keys are base64 encoded 32-byte seeds.</summary>
public sealed class BackpackCredentials : Ed25519Credential
{
    #region Constructors
    private BackpackCredentials(BackpackCredentials source) : base(source.Key, source.PrivateKey) { }

    /// <summary>Creates credentials from the public key and the private seed.</summary>
    public BackpackCredentials(string key, string secret) : base(key, EncodePrivateKey(secret)) { }

    #endregion

    #region Methods
    private static string EncodePrivateKey(string secret)
    {
        var seed = Convert.FromBase64String(secret);
        if (seed.Length != 32)
            throw new ArgumentException("Backpack requires a 32-byte Ed25519 seed.", nameof(secret));
        // RFC 8410 PKCS#8 wrapper; CEN's Ed25519 signer imports PKIX private keys.
        byte[] encoded = [0x30, 0x2e, 0x02, 0x01, 0x00, 0x30, 0x05, 0x06, 0x03, 0x2b, 0x65, 0x70, 0x04, 0x22, 0x04, 0x20, .. seed];
        return Convert.ToBase64String(encoded);
    }
    /// <inheritdoc />
    public override ApiCredentials Copy() => new BackpackCredentials(this);
    #endregion
}
