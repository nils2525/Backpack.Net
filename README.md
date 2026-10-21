# Backpack.Net

Native Backpack Exchange market data clients built on CryptoExchange.Net 13.1.0.
Targets .NET 8, .NET 9, and .NET 10. The implementation is maintained in this
repository and follows the [official Backpack API documentation](https://docs.backpack.exchange/).
Client-provider construction follows the MIT-licensed [JKorf Toobit.Net](https://github.com/JKorf/Toobit.Net)
pattern; its attribution is retained in [LICENSE](LICENSE).

```csharp
using Backpack.Net.Clients;

using var rest = new BackpackRestClient();
var markets = await rest.ExchangeApi.GetMarketsAsync();
if (markets.Success)
    Console.WriteLine(markets.Data.Length);

using var socket = new BackpackSocketClient();
var result = await socket.ExchangeApi.SubscribeToTradeUpdatesAsync(
    ["SOL_USDC", "SOL_USDC_PERP"],
    data => Console.WriteLine($"{data.Symbol}: {data.Data.Price}"));
if (result.Success)
{
    await Task.Delay(TimeSpan.FromSeconds(10));
    await result.Data.CloseAsync();
}
```

REST supports public assets and networks, markets, tickers, recent trades, depth
snapshots, and system status. WebSockets support trades, tickers, best quotes, mark prices and
funding estimates, and one-minute candles. Market symbols are native identifiers
such as `SOL_USDC` and `SOL_USDC_PERP`. These public endpoints do not require keys.
Authenticated account and trading endpoints are outside this library's current scope.

Each WebSocket subscription accepts up to 50 explicit market identifiers. The
client uses one subscription batch per connection because Backpack sends error
responses without a correlatable request ID and does not acknowledge successful
subscriptions. CryptoExchange.Net handles reconnects and resubscription. The
transport answers the server's WebSocket Ping frames automatically.

Event and matching-engine timestamps retain microsecond precision. Candle start
and end times use UTC ISO timestamps. Empty candle intervals can have null OHLC
and volume fields; consumers must preserve the absence of a price observation.
Book ticker prices and quantities can be null when one side is empty. A trade's
`BuyerIsMaker` is true when the aggressive side is a sell.

The public REST budget uses the official default 2,000 requests per minute, with
a conservative host-scoped gate. Account-specific limits are described in
[Backpack's API FAQ](https://support.backpack.exchange/exchange/api-and-developer-docs/faqs).

```powershell
dotnet build Backpack.Net/Backpack.Net.csproj
dotnet test Backpack.Net.UnitTests/Backpack.Net.UnitTests.csproj
```
