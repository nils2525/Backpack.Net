using Backpack.Net;
using Backpack.Net.Clients;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Threading;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Extensions for DI
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Add services such as the IBackpackRestClient and IBackpackSocketClient. Configures the services based on the provided configuration.
        /// </summary>
        public static IServiceCollection AddBackpack(this IServiceCollection services, IConfiguration configuration)
        {
            var options = new BackpackOptions();
            options.Rest.Environment = null!;
            options.Socket.Environment = null!;
            try
            {
                configuration.Bind(options);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException("Invalid configuration provided", ex);
            }

            if (options.Rest == null || options.Socket == null)
                throw new ArgumentException("Options null");

            var restEnvName = options.Rest.Environment?.Name ?? options.Environment?.Name ?? BackpackEnvironment.Live.Name;
            var socketEnvName = options.Socket.Environment?.Name ?? options.Environment?.Name ?? BackpackEnvironment.Live.Name;
            options.Rest.Environment = BackpackEnvironment.GetEnvironmentByName(restEnvName) ?? options.Rest.Environment!;
            options.Rest.ApiCredentials = options.Rest.ApiCredentials ?? options.ApiCredentials;
            options.Socket.Environment = BackpackEnvironment.GetEnvironmentByName(socketEnvName) ?? options.Socket.Environment!;
            options.Socket.ApiCredentials = options.Socket.ApiCredentials ?? options.ApiCredentials;

            services.AddSingleton(x => Options.Options.Create(options.Rest));
            services.AddSingleton(x => Options.Options.Create(options.Socket));

            return AddBackpackCore(services, options.SocketClientLifeTime);
        }

        /// <summary>
        /// Add services such as the IBackpackRestClient and IBackpackSocketClient. Services will be configured based on the provided options.
        /// </summary>
        public static IServiceCollection AddBackpack(this IServiceCollection services, Action<BackpackOptions>? optionsDelegate = null)
        {
            var options = new BackpackOptions();
            options.Rest.Environment = null!;
            options.Socket.Environment = null!;
            optionsDelegate?.Invoke(options);
            if (options.Rest == null || options.Socket == null)
                throw new ArgumentException("Options null");

            options.Rest.Environment = options.Rest.Environment ?? options.Environment ?? BackpackEnvironment.Live;
            options.Rest.ApiCredentials = options.Rest.ApiCredentials ?? options.ApiCredentials;
            options.Socket.Environment = options.Socket.Environment ?? options.Environment ?? BackpackEnvironment.Live;
            options.Socket.ApiCredentials = options.Socket.ApiCredentials ?? options.ApiCredentials;

            services.AddSingleton(x => Options.Options.Create(options.Rest));
            services.AddSingleton(x => Options.Options.Create(options.Socket));

            return AddBackpackCore(services, options.SocketClientLifeTime);
        }

        private static IServiceCollection AddBackpackCore(this IServiceCollection services, ServiceLifetime? socketClientLifeTime = null)
        {
            services.AddHttpClient<IBackpackRestClient, BackpackRestClient>((client, serviceProvider) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<BackpackRestOptions>>().Value;
                client.Timeout = options.RequestTimeout;
                return new BackpackRestClient(client, serviceProvider.GetRequiredService<ILoggerFactory>(), serviceProvider.GetRequiredService<IOptions<BackpackRestOptions>>());
            }).ConfigurePrimaryHttpMessageHandler(serviceProvider =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<BackpackRestOptions>>().Value;
                return LibraryHelpers.CreateHttpClientMessageHandler(options);
            }).SetHandlerLifetime(Timeout.InfiniteTimeSpan);

            services.Add(new ServiceDescriptor(typeof(IBackpackSocketClient), x => new BackpackSocketClient(x.GetRequiredService<IOptions<BackpackSocketOptions>>(), x.GetRequiredService<ILoggerFactory>()), socketClientLifeTime ?? ServiceLifetime.Singleton));

            services.AddSingleton<IBackpackUserClientProvider, BackpackUserClientProvider>(x =>
                new BackpackUserClientProvider(
                    x.GetRequiredService<IHttpClientFactory>().CreateClient(typeof(IBackpackRestClient).Name),
                    x.GetRequiredService<ILoggerFactory>(),
                    x.GetRequiredService<IOptions<BackpackRestOptions>>(),
                    x.GetRequiredService<IOptions<BackpackSocketOptions>>()));

            return services;
        }
    }
}
