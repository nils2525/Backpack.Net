using Backpack.Net.Objects.Internal;
using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Sockets;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Converters
{
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(string[]))]
    [JsonSerializable(typeof(int))]
    [JsonSerializable(typeof(int?))]
    [JsonSerializable(typeof(long))]
    [JsonSerializable(typeof(long?))]
    [JsonSerializable(typeof(decimal))]
    [JsonSerializable(typeof(decimal?))]
    [JsonSerializable(typeof(DateTime))]
    [JsonSerializable(typeof(DateTime?))]
    [JsonSerializable(typeof(BackpackServerTime))]
    [JsonSerializable(typeof(BackpackMarket))]
    [JsonSerializable(typeof(BackpackMarket[]))]
    [JsonSerializable(typeof(BackpackAsset))]
    [JsonSerializable(typeof(BackpackAsset[]))]
    [JsonSerializable(typeof(BackpackTicker))]
    [JsonSerializable(typeof(BackpackTicker[]))]
    [JsonSerializable(typeof(BackpackDepth))]
    [JsonSerializable(typeof(BackpackSubscriptionRequest))]
    [JsonSerializable(typeof(BackpackStreamEnvelope))]
    [JsonSerializable(typeof(BackpackTickerEnvelope))]
    [JsonSerializable(typeof(BackpackTradeEnvelope))]
    [JsonSerializable(typeof(BackpackTickerUpdate))]
    [JsonSerializable(typeof(BackpackTradeUpdate))]
    internal partial class BackpackSourceGenerationContext : JsonSerializerContext
    {
    }
}
