using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using Backpack.Net.Objects.Sockets;
using System.Text.Json;

namespace Backpack.Net.Clients.MessageHandlers
{
    /// <summary>
    /// Message handler for Backpack websocket frames. Every data envelope carries a <c>stream</c> field with the format
    /// <c>&lt;type&gt;.&lt;symbol&gt;</c>; the type identifier (e.g. <c>ticker</c>, <c>trade</c>) is the routing key,
    /// and the per-message topic filter is the symbol pulled from the inner data payload.
    /// </summary>
    internal class BackpackSocketMessageHandler : JsonSocketMessageHandler
    {
        public override JsonSerializerOptions Options { get; } = BackpackExchange._serializerContext;

        public BackpackSocketMessageHandler()
        {
            AddTopicMapping<BackpackTickerEnvelope>(x => x.Data.Symbol);
            AddTopicMapping<BackpackTradeEnvelope>(x => x.Data.Symbol);
        }

        protected override MessageTypeDefinition[] TypeEvaluators { get; } =
        [
            new MessageTypeDefinition
            {
                Fields = [new PropertyFieldReference("stream")],
                TypeIdentifierCallback = x =>
                {
                    var stream = x.FieldValue("stream");
                    if (string.IsNullOrEmpty(stream))
                        return string.Empty;

                    var separator = stream!.IndexOf('.');
                    return separator <= 0 ? stream : stream.Substring(0, separator);
                }
            }
        ];
    }
}
