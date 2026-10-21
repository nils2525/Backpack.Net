using System.Threading.Channels;
using Backpack.Net.Clients;
using Backpack.Net.Objects.Sockets;
using CryptoExchange.Net.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace Backpack.Net.UnitTests;

[TestClass]
public sealed class BackpackSocketProtocolTests
{
    [TestMethod]
    public async Task Subscribe_TradeFrame_PreservesMatchingEngineMicroseconds_TestAsync()
    {
        // Synthetic price and quantity, using the official trade envelope and microsecond units:
        // https://docs.backpack.exchange/#tag/Streams/Public/Trade
        // Arrange
        using var client = new BackpackSocketClient();
        var socket = TestHelpers.ConfigureSocketClient(client, "wss://ws.backpack.exchange");
        var updates = Channel.CreateUnbounded<BackpackTradeUpdate>();
        var subscription = await client.ExchangeApi.SubscribeToTradeUpdatesAsync(["SOL_USDC", "BTC_USDC"], data => updates.Writer.TryWrite(data.Data));
        Assert.IsTrue(subscription.Success, "A public subscription has no success acknowledgement.");

        // Act
        socket.InvokeMessage("""{"stream":"trade.SOL_USDC","data":{"e":"trade","E":1694688638091123,"s":"SOL_USDC","p":"18.68","q":"0.122","b":"111063114377265150","a":"111063114585735170","t":12345,"T":1694688638089123,"m":true}}""");
        var trade = await updates.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.AreEqual(DateTime.UnixEpoch.AddTicks(16946886380891230), trade.EngineTime, "Engine timestamps must retain microsecond precision and must not use emission time.");
        Assert.AreEqual(DateTimeKind.Utc, trade.EngineTime.Kind, "Matching-engine timestamps must be UTC.");
        Assert.AreEqual(0.122m, trade.Quantity, "Quantities must retain native decimal base units.");
        Assert.IsTrue(trade.BuyerIsMaker, "The native maker flag must remain available for taker-side mapping.");
        await subscription.Data.CloseAsync();
    }

    [TestMethod]
    public async Task Subscribe_EmptyClosedCandleThenPrice_PreservesNullsAndContinuesDelivery_TestAsync()
    {
        // First frame captured from kline.1m.SOL_USDC on 2026-10-21; the following priced frame is synthetic.
        // Empty candle OHLC and volume were null despite the docs showing only decimal strings.
        // Arrange
        using var client = new BackpackSocketClient();
        var socket = TestHelpers.ConfigureSocketClient(client, "wss://ws.backpack.exchange");
        var updates = Channel.CreateUnbounded<BackpackKlineUpdate>();
        var subscription = await client.ExchangeApi.SubscribeToKlineUpdatesAsync(["SOL_USDC"], data => updates.Writer.TryWrite(data.Data));
        Assert.IsTrue(subscription.Success, "The in-memory public subscription must succeed.");

        // Act
        socket.InvokeMessage("""{"data":{"E":1792605660582043,"e":"kline","s":"SOL_USDC","T":"2026-10-21T18:01:00","X":true,"c":null,"h":null,"l":null,"n":0,"o":null,"t":"2026-10-21T18:00:00","v":null},"stream":"kline.1m.SOL_USDC"}""");
        var empty = await updates.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5));
        socket.InvokeMessage("""{"data":{"E":1792605661582043,"e":"kline","s":"SOL_USDC","T":"2026-10-21T18:02:00","X":false,"c":"108.5","h":"108.6","l":"108.4","n":3,"o":"108.4","t":"2026-10-21T18:01:00","v":"2.25"},"stream":"kline.1m.SOL_USDC"}""");
        var priced = await updates.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.IsNull(empty.OpenPrice, "An empty minute must preserve the absence of a price.");
        Assert.IsNull(empty.ClosePrice, "An empty close must not turn into zero.");
        Assert.IsNull(empty.BaseVolume, "An explicit null volume must remain null.");
        Assert.AreEqual(108.5m, priced.ClosePrice, "The next priced event must still reach the same subscription.");
        Assert.AreEqual(new DateTime(2026, 10, 21, 18, 1, 0, DateTimeKind.Utc), priced.StartTime, "ISO candle times differ from the microsecond emission timestamp.");
        await subscription.Data.CloseAsync();
    }

    [TestMethod]
    public async Task Subscribe_ErrorWithNullId_FailsInsteadOfAssumingSuccess_TestAsync()
    {
        // Observed rejection on 2026-10-21; Backpack does not echo a caller-supplied subscription id.
        // Arrange
        using var client = new BackpackSocketClient();
        var socket = TestHelpers.ConfigureSocketClient(client, "wss://ws.backpack.exchange");
        socket.OnMessageSend += _ => socket.InvokeMessage("""{"id":null,"error":{"code":4014,"message":"Invalid symbol"}}""");

        // Act
        var subscription = await client.ExchangeApi.SubscribeToTradeUpdatesAsync(["NONEXISTENT_USDC"], _ => Assert.Fail("A rejected stream must not deliver data."));

        // Assert
        Assert.IsFalse(subscription.Success, "The null-id error must complete the pending subscription with failure.");
        Assert.AreEqual("4014", subscription.Error!.ErrorCode, "Keep the observed native error code for the application mapper.");
    }
}
