using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects;
using System.IO;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.MessageHandlers
{
    /// <summary>
    /// REST message handler that parses the Backpack error envelope (<c>{"code":"...","message":"..."}</c>).
    /// </summary>
    internal class BackpackRestMessageHandler : JsonRestMessageHandler
    {
        private readonly ErrorMapping _errorMapping;

        public override JsonSerializerOptions Options { get; } = BackpackExchange._serializerContext;

        public BackpackRestMessageHandler(ErrorMapping errorMapping)
        {
            _errorMapping = errorMapping;
        }

        public override async ValueTask<Error> ParseErrorResponse(int httpStatusCode, HttpResponseHeaders responseHeaders, Stream responseStream)
        {
            var (error, document) = await GetJsonDocument(responseStream).ConfigureAwait(false);
            if (error != null)
                return error;

            var root = document!.RootElement;
            var code = root.TryGetProperty("code", out var codeProperty) ? codeProperty.ToString() : httpStatusCode.ToString();
            var message = root.TryGetProperty("message", out var messageProperty) ? messageProperty.GetString() : null;
            return new ServerError(code, _errorMapping.GetErrorInfo(code, message));
        }
    }
}
