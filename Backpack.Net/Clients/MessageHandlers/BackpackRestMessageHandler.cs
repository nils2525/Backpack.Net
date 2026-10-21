using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Backpack.Net.Clients.MessageHandlers;

/// <summary>Reads native Backpack REST responses and preserves unclassified errors.</summary>
internal sealed class BackpackRestMessageHandler : JsonRestMessageHandler
{
    #region Properties
    /// <inheritdoc />
    public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(BackpackExchange.SerializerContext);
    #endregion

    #region Methods
    /// <inheritdoc />
    public override async ValueTask<Error> ParseErrorResponse(int httpStatusCode, HttpResponseHeaders headers, Stream stream)
    {
        var (error, document) = await GetJsonDocument(stream).ConfigureAwait(false);
        if (error != null)
            return error;
        using (document)
        {
            var root = document!.RootElement;
            var code = root.TryGetProperty("code", out var c) ? c.ToString() : httpStatusCode.ToString();
            var message = root.TryGetProperty("message", out var m) ? m.GetString() : "Unknown Backpack error";
            return new ServerError(code, new ErrorInfo(ErrorType.Unknown, false, message!));
        }
    }
    #endregion
}
