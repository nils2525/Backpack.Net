using Backpack.Net.Clients;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers native Backpack clients.</summary>
public static class BackpackServiceCollectionExtensions
{
    /// <summary>Registers configured Backpack REST, WebSocket and user-client transports.</summary>
    public static IServiceCollection AddBackpack(this IServiceCollection services, Action<BackpackOptions>? configure = null)
    {
        var options = BackpackOptions.Create(configure);
        services.AddSingleton(Options.Options.Create(options.Rest));
        services.AddSingleton(Options.Options.Create(options.Socket));
        services.AddSingleton(Options.Options.Create(options));
        services.AddHttpClient<IBackpackRestClient, BackpackRestClient>((client, provider) => new BackpackRestClient(client, provider.GetRequiredService<ILoggerFactory>(), provider.GetRequiredService<IOptions<BackpackRestOptions>>()))
            .ConfigurePrimaryHttpMessageHandler(provider => LibraryHelpers.CreateHttpClientMessageHandler(provider.GetRequiredService<IOptions<BackpackRestOptions>>().Value)).SetHandlerLifetime(Timeout.InfiniteTimeSpan);
        services.Add(new ServiceDescriptor(typeof(IBackpackSocketClient), provider => new BackpackSocketClient(provider.GetRequiredService<IOptions<BackpackSocketOptions>>(), provider.GetRequiredService<ILoggerFactory>()), options.SocketClientLifeTime ?? ServiceLifetime.Singleton));
        services.AddSingleton<IBackpackUserClientProvider>(provider => new BackpackUserClientProvider(provider.GetRequiredService<IHttpClientFactory>().CreateClient(typeof(IBackpackRestClient).Name), provider.GetRequiredService<ILoggerFactory>(), provider.GetRequiredService<IOptions<BackpackRestOptions>>(), provider.GetRequiredService<IOptions<BackpackSocketOptions>>()));
        return services;
    }
}
