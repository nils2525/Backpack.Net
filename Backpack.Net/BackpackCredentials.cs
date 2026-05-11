using CryptoExchange.Net.Authentication;
using System;

namespace Backpack.Net
{
    /// <summary>
    /// Backpack API credentials. Backpack uses ED25519 signature authentication.
    /// <para>
    /// The <c>Key</c> is the base64-encoded ED25519 public (verifying) key.<br />
    /// The <c>Secret</c> is the base64-encoded ED25519 private (signing) key.
    /// </para>
    /// </summary>
    public class BackpackCredentials : HMACCredential
    {
        /// <summary>
        /// Create new credentials
        /// </summary>
        public BackpackCredentials()
        { }

        /// <summary>
        /// Create new credentials
        /// </summary>
        public BackpackCredentials(string key, string secret) : base(key, secret)
        { }

        /// <summary>
        /// Create new credentials
        /// </summary>
        public BackpackCredentials(HMACCredential credential) : base(credential.Key, credential.Secret)
        { }

        /// <summary>
        /// Specify ED25519 credentials (base64 public key, base64 private key)
        /// </summary>
        public BackpackCredentials WithEd25519(string publicKey, string privateKey)
        {
            if (!string.IsNullOrEmpty(Key))
                throw new InvalidOperationException("Credentials already set");

            Key = publicKey;
            Secret = privateKey;
            return this;
        }

        /// <inheritdoc />
        public override ApiCredentials Copy() => new BackpackCredentials(this);
    }
}
