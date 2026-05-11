using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

#if NET8_0_OR_GREATER
using NSec.Cryptography;
#endif

namespace Backpack.Net
{
    internal class BackpackAuthenticationProvider : AuthenticationProvider<BackpackCredentials, BackpackCredentials>
    {
        private const int DefaultWindowMs = 5000;
        private const string ApiKeyHeader = "X-API-Key";
        private const string TimestampHeader = "X-Timestamp";
        private const string WindowHeader = "X-Window";
        private const string SignatureHeader = "X-Signature";
        private const string InstructionHeader = "X-Instruction";

#if NET8_0_OR_GREATER
        private NSec.Cryptography.Key? _signKey;
#endif

        public BackpackAuthenticationProvider(BackpackCredentials credentials) : base(credentials, credentials)
        {
        }

        public override void ProcessRequest(RestApiClient apiClient, RestRequestConfiguration requestConfig)
        {
            if (!requestConfig.Authenticated)
                return;

            var timestamp = GetMillisecondTimestampLong(apiClient);
            var window = DefaultWindowMs;

            var instruction = TryGetInstruction(requestConfig);

            var parameters = new SortedDictionary<string, object>(StringComparer.Ordinal);
            AddAll(parameters, requestConfig.QueryParameters);
            AddAll(parameters, requestConfig.BodyParameters);

            var signingString = BuildSigningString(instruction, parameters, timestamp, window);
            var signature = SignBackpack(signingString);

            requestConfig.Headers ??= new Dictionary<string, string>();
            requestConfig.Headers[ApiKeyHeader] = Key;
            requestConfig.Headers[TimestampHeader] = timestamp.ToString(CultureInfo.InvariantCulture);
            requestConfig.Headers[WindowHeader] = window.ToString(CultureInfo.InvariantCulture);
            requestConfig.Headers[SignatureHeader] = signature;
        }

        /// <summary>
        /// Sign a websocket subscribe payload. The Backpack websocket auth signs the same canonical string format used by REST,
        /// using the <c>subscribe</c> instruction. The caller passes the timestamp/window used in the payload.
        /// </summary>
        internal string SignWebsocketSubscribe(long timestamp, int window)
        {
            var parameters = new SortedDictionary<string, object>(StringComparer.Ordinal);
            var signingString = BuildSigningString("subscribe", parameters, timestamp, window);
            return SignBackpack(signingString);
        }

        private static void AddAll(SortedDictionary<string, object> target, IDictionary<string, object>? source)
        {
            if (source == null)
                return;

            foreach (var pair in source)
            {
                if (pair.Key == null)
                    continue;

                target[pair.Key] = pair.Value;
            }
        }

        private static string? TryGetInstruction(RestRequestConfiguration requestConfig)
        {
            if (requestConfig.Headers == null)
                return null;

            if (requestConfig.Headers.TryGetValue(InstructionHeader, out var instruction))
            {
                requestConfig.Headers.Remove(InstructionHeader);
                return instruction;
            }

            return null;
        }

        private static string BuildSigningString(string? instruction, SortedDictionary<string, object> parameters, long timestamp, int window)
        {
            var builder = new StringBuilder();

            if (!string.IsNullOrEmpty(instruction))
            {
                builder.Append("instruction=").Append(instruction);
            }

            foreach (var param in parameters)
            {
                if (builder.Length > 0)
                    builder.Append('&');
                builder.Append(param.Key).Append('=').Append(FormatValue(param.Value));
            }

            if (builder.Length > 0)
                builder.Append('&');
            builder.Append("timestamp=").Append(timestamp.ToString(CultureInfo.InvariantCulture));
            builder.Append('&').Append("window=").Append(window.ToString(CultureInfo.InvariantCulture));

            return builder.ToString();
        }

        private static string FormatValue(object value)
        {
            return value switch
            {
                null => string.Empty,
                bool b => b ? "true" : "false",
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString() ?? string.Empty
            };
        }

        private string SignBackpack(string data)
        {
#if NET8_0_OR_GREATER
            var signingKey = GetSigningKey();
            var bytes = Encoding.UTF8.GetBytes(data);
            var signed = SignatureAlgorithm.Ed25519.Sign(signingKey, bytes);
            return Convert.ToBase64String(signed);
#else
            throw new PlatformNotSupportedException("Backpack Ed25519 authentication is not available on .NET Standard 2.0/2.1");
#endif
        }

#if NET8_0_OR_GREATER
        private NSec.Cryptography.Key GetSigningKey()
        {
            if (_signKey != null)
                return _signKey;

            if (string.IsNullOrWhiteSpace(Credential.Secret))
                throw new InvalidOperationException("Backpack private key (Secret) is not set on credentials");

            var trimmed = Credential.Secret.Trim();
            var rawBytes = Convert.FromBase64String(trimmed);

            // Backpack publishes raw 32-byte seeds. If a 64-byte expanded private key is supplied, the first 32 bytes are the seed.
            if (rawBytes.Length == 64)
                rawBytes = rawBytes.Take(32).ToArray();

            if (rawBytes.Length != 32)
                throw new InvalidOperationException($"Backpack private key must decode to 32 raw bytes (got {rawBytes.Length})");

            _signKey = NSec.Cryptography.Key.Import(SignatureAlgorithm.Ed25519, rawBytes, KeyBlobFormat.RawPrivateKey);
            return _signKey;
        }
#endif
    }
}
