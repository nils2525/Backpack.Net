using Backpack.Net.Objects.Sockets;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;

namespace Backpack.Net.Interfaces.Clients;

/// <summary>Native public Backpack WebSocket streams.</summary>
public interface IBackpackSocketClientExchangeApi : ISocketApiClient<BackpackCredentials>
{
    /// <summary>Subscribe to trade.&lt;symbol&gt; updates. <see href="https://docs.backpack.exchange/#tag/Streams/Public/Trade" /></summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTradeUpdate>> handler, CancellationToken ct = default);

    /// <summary>Subscribe to ticker.&lt;symbol&gt; updates. <see href="https://docs.backpack.exchange/#tag/Streams/Public/Ticker" /></summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTickerUpdate>> handler, CancellationToken ct = default);

    /// <summary>Subscribe to bookTicker.&lt;symbol&gt; updates. <see href="https://docs.backpack.exchange/#tag/Streams/Public/Book-ticker" /></summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackBookTickerUpdate>> handler, CancellationToken ct = default);

    /// <summary>Subscribe to markPrice.&lt;symbol&gt; updates. <see href="https://docs.backpack.exchange/#tag/Streams/Public/Mark-price" /></summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackMarkPriceUpdate>> handler, CancellationToken ct = default);

    /// <summary>Subscribe to kline.1m.&lt;symbol&gt; updates. <see href="https://docs.backpack.exchange/#tag/Streams/Public/K-Line" /></summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackKlineUpdate>> handler, CancellationToken ct = default);
}
