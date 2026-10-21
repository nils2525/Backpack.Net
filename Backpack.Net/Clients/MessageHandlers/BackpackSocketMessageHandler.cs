using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using System.Text.Json;

namespace Backpack.Net.Clients.MessageHandlers;

/// <summary>Routes stream envelopes by their exact native stream name and errors by their envelope.</summary>
internal sealed class BackpackSocketMessageHandler : JsonSocketMessageHandler
{
    /// <inheritdoc />
    public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(BackpackExchange.SerializerContext);
    /// <inheritdoc />
    protected override MessageTypeDefinition[] TypeEvaluators { get; } =
    [
        new() { Fields = [new PropertyFieldReference("error")], StaticIdentifier = "error" },
        new() { Fields = [new PropertyFieldReference("stream")], TypeIdentifierCallback = value => value.FieldValue("stream")! }
    ];
}
