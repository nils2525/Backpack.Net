using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models
{
    /// <summary>
    /// A network/token entry for a Backpack asset.
    /// </summary>
    public record BackpackAssetToken
    {
        /// <summary>
        /// Token display name on the network.
        /// </summary>
        [JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Blockchain network name (e.g. <c>Solana</c>, <c>Ethereum</c>, <c>Bitcoin</c>).
        /// </summary>
        [JsonPropertyName("blockchain")]
        public string? Blockchain { get; set; }

        /// <summary>
        /// On-chain contract address (when applicable).
        /// </summary>
        [JsonPropertyName("contractAddress")]
        public string? ContractAddress { get; set; }

        /// <summary>
        /// Whether deposits are currently enabled for this network.
        /// </summary>
        [JsonPropertyName("depositEnabled")]
        public bool DepositEnabled { get; set; }

        /// <summary>
        /// Minimum deposit amount.
        /// </summary>
        [JsonPropertyName("minimumDeposit")]
        public decimal? MinimumDeposit { get; set; }

        /// <summary>
        /// Whether withdrawals are currently enabled for this network.
        /// </summary>
        [JsonPropertyName("withdrawEnabled")]
        public bool WithdrawEnabled { get; set; }

        /// <summary>
        /// Minimum withdrawal amount.
        /// </summary>
        [JsonPropertyName("minimumWithdrawal")]
        public decimal? MinimumWithdrawal { get; set; }

        /// <summary>
        /// Maximum withdrawal amount per request.
        /// </summary>
        [JsonPropertyName("maximumWithdrawal")]
        public decimal? MaximumWithdrawal { get; set; }

        /// <summary>
        /// Fixed withdrawal fee charged in the asset.
        /// </summary>
        [JsonPropertyName("withdrawalFee")]
        public decimal? WithdrawalFee { get; set; }
    }
}
