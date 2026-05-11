using Backpack.Net.Clients.MessageHandlers;
using Backpack.Net.Interfaces.Clients.SpotApi;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.SpotApi
{
    /// <inheritdoc cref="IBackpackRestClientSpotApi" />
    internal partial class BackpackRestClientSpotApi : RestApiClient<BackpackEnvironment, BackpackAuthenticationProvider, BackpackCredentials>, IBackpackRestClientSpotApi
    {
        #region Fields
        protected override ErrorMapping ErrorMapping => BackpackErrors.Errors;

        /// <inheritdoc />
        protected override IRestMessageHandler MessageHandler { get; } = new BackpackRestMessageHandler(BackpackErrors.Errors);
        #endregion

        #region Properties
        /// <inheritdoc />
        public IBackpackRestClientSpotApiExchangeData ExchangeData { get; }

        /// <inheritdoc />
        public string ExchangeName => "Backpack";
        #endregion

        #region Constructors
        internal BackpackRestClientSpotApi(BackpackRestClient baseClient, ILogger logger, HttpClient? httpClient, BackpackRestOptions options)
            : base(logger, httpClient, options.Environment.RestClientSpotAddress, options, options.SpotOptions)
        {
            RequestBodyFormat = RequestBodyFormat.Json;
            RequestBodyEmptyContent = string.Empty;
            ExchangeData = new BackpackRestClientSpotApiExchangeData(this);

            StandardRequestHeaders = new Dictionary<string, string>
            {
                { "User-Agent", "CryptoExchange.Net/" + baseClient.CryptoExchangeLibVersion }
            };
        }
        #endregion

        #region Methods
        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer()
            => new SystemTextJsonMessageSerializer(BackpackExchange._serializerContext);

        /// <inheritdoc />
        protected override BackpackAuthenticationProvider CreateAuthenticationProvider(BackpackCredentials credentials)
            => new BackpackAuthenticationProvider(credentials);

        internal Task<WebCallResult<T>> SendAsync<T>(RequestDefinition definition, ParameterCollection? parameters, CancellationToken cancellationToken, int? weight = null)
            => base.SendAsync<T>(BaseAddress, definition, parameters, cancellationToken, null, weight);

        /// <inheritdoc />
        protected override Task<WebCallResult<DateTime>> GetServerTimestampAsync()
            => ExchangeData.GetServerTimeAsync();

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
            => BackpackExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);
        #endregion
    }
}
