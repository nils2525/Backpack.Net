using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Net.Http;

namespace Backpack.Net.Clients
{
    /// <inheritdoc />
    public class BackpackUserClientProvider : IBackpackUserClientProvider
    {
        private static readonly ConcurrentDictionary<string, IBackpackRestClient> _restClients = new ConcurrentDictionary<string, IBackpackRestClient>();
        private static readonly ConcurrentDictionary<string, IBackpackSocketClient> _socketClients = new ConcurrentDictionary<string, IBackpackSocketClient>();

        private readonly IOptions<BackpackRestOptions> _restOptions;
        private readonly IOptions<BackpackSocketOptions> _socketOptions;
        private readonly HttpClient _httpClient;
        private readonly ILoggerFactory? _loggerFactory;

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackUserClientProvider(Action<BackpackOptions>? optionsDelegate = null)
            : this(null, null, Options.Create(ApplyOptionsDelegate(optionsDelegate).Rest), Options.Create(ApplyOptionsDelegate(optionsDelegate).Socket))
        {
        }

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackUserClientProvider(HttpClient? httpClient, ILoggerFactory? loggerFactory, IOptions<BackpackRestOptions> restOptions, IOptions<BackpackSocketOptions> socketOptions)
        {
            _httpClient = httpClient ?? new HttpClient();
            _httpClient.Timeout = restOptions.Value.RequestTimeout;
            _loggerFactory = loggerFactory;
            _restOptions = restOptions;
            _socketOptions = socketOptions;
        }

        /// <inheritdoc />
        public void InitializeUserClient(string userIdentifier, BackpackCredentials credentials, BackpackEnvironment? environment = null)
        {
            CreateRestClient(userIdentifier, credentials, environment);
            CreateSocketClient(userIdentifier, credentials, environment);
        }

        /// <inheritdoc />
        public void ClearUserClients(string userIdentifier)
        {
            _restClients.TryRemove(userIdentifier, out _);
            _socketClients.TryRemove(userIdentifier, out _);
        }

        /// <inheritdoc />
        public IBackpackRestClient GetRestClient(string userIdentifier, BackpackCredentials? credentials = null, BackpackEnvironment? environment = null)
        {
            if (!_restClients.TryGetValue(userIdentifier, out var client) || client.Disposed)
                client = CreateRestClient(userIdentifier, credentials, environment);

            return client;
        }

        /// <inheritdoc />
        public IBackpackSocketClient GetSocketClient(string userIdentifier, BackpackCredentials? credentials = null, BackpackEnvironment? environment = null)
        {
            if (!_socketClients.TryGetValue(userIdentifier, out var client) || client.Disposed)
                client = CreateSocketClient(userIdentifier, credentials, environment);

            return client;
        }

        private IBackpackRestClient CreateRestClient(string userIdentifier, BackpackCredentials? credentials, BackpackEnvironment? environment)
        {
            var clientRestOptions = SetRestEnvironment(environment);
            var client = new BackpackRestClient(_httpClient, _loggerFactory, clientRestOptions);
            if (credentials != null)
            {
                client.SetApiCredentials(credentials);
                _restClients.TryAdd(userIdentifier, client);
            }
            return client;
        }

        private IBackpackSocketClient CreateSocketClient(string userIdentifier, BackpackCredentials? credentials, BackpackEnvironment? environment)
        {
            var clientSocketOptions = SetSocketEnvironment(environment);
            var client = new BackpackSocketClient(clientSocketOptions, _loggerFactory);
            if (credentials != null)
            {
                client.SetApiCredentials(credentials);
                _socketClients.TryAdd(userIdentifier, client);
            }
            return client;
        }

        private IOptions<BackpackRestOptions> SetRestEnvironment(BackpackEnvironment? environment)
        {
            if (environment == null)
                return _restOptions;

            var newRestClientOptions = new BackpackRestOptions();
            _restOptions.Value.Set(newRestClientOptions);
            newRestClientOptions.Environment = environment;
            return Options.Create(newRestClientOptions);
        }

        private IOptions<BackpackSocketOptions> SetSocketEnvironment(BackpackEnvironment? environment)
        {
            if (environment == null)
                return _socketOptions;

            var newSocketClientOptions = new BackpackSocketOptions();
            _socketOptions.Value.Set(newSocketClientOptions);
            newSocketClientOptions.Environment = environment;
            return Options.Create(newSocketClientOptions);
        }

        private static T ApplyOptionsDelegate<T>(Action<T>? del)
            where T : new()
        {
            var opts = new T();
            del?.Invoke(opts);
            return opts;
        }
    }
}
