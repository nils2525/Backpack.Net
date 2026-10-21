using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Sockets;
using System.Text.Json.Serialization;

namespace Backpack.Net.Converters;

/// <summary>Serialization metadata for all implemented native public contracts.</summary>
[JsonSourceGenerationOptions(NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(BackpackTrade[]))]
[JsonSerializable(typeof(BackpackMarketAsset[]))]
[JsonSerializable(typeof(BackpackToken[]))]
[JsonSerializable(typeof(BackpackMarket[]))]
[JsonSerializable(typeof(BackpackOrderBookFilters[]))]
[JsonSerializable(typeof(BackpackPriceFilter[]))]
[JsonSerializable(typeof(BackpackPriceBandMarkPrice[]))]
[JsonSerializable(typeof(BackpackPriceBandMeanPremium[]))]
[JsonSerializable(typeof(BackpackPriceBandDiscoveryBound[]))]
[JsonSerializable(typeof(BackpackQuantityFilter[]))]
[JsonSerializable(typeof(BackpackPositionImfFunction[]))]
[JsonSerializable(typeof(BackpackDepth[]))]
[JsonSerializable(typeof(BackpackTicker[]))]
[JsonSerializable(typeof(BackpackStatusAndMessage[]))]
[JsonSerializable(typeof(BackpackStreamEnvelope<BackpackTradeUpdate>))]
[JsonSerializable(typeof(BackpackStreamEnvelope<BackpackTickerUpdate>))]
[JsonSerializable(typeof(BackpackStreamEnvelope<BackpackBookTickerUpdate>))]
[JsonSerializable(typeof(BackpackStreamEnvelope<BackpackMarkPriceUpdate>))]
[JsonSerializable(typeof(BackpackStreamEnvelope<BackpackKlineUpdate>))]
[JsonSerializable(typeof(BackpackSubscriptionRequest))]
[JsonSerializable(typeof(BackpackSocketErrorEnvelope))]
[JsonSerializable(typeof(object))]
internal partial class BackpackSourceGenerationContext : JsonSerializerContext;
