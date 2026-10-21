using System.Text.Json;
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using Backpack.Net.Enums;

namespace Backpack.Net.Objects.Models;

/// <summary>Backpack Token response.</summary>
public class BackpackToken
{
    /// <summary>[<c>displayName</c>] Venue display label.</summary>
    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>[<c>blockchain</c>] Venue network identifier.</summary>
    [JsonPropertyName("blockchain")]
    public string Blockchain { get; set; } = string.Empty;

    /// <summary>[<c>contractAddress</c>] Raw token identifier; native coins can use address-format prefixes.</summary>
    [JsonPropertyName("contractAddress")]
    public string? ContractAddress { get; set; }

    /// <summary>[<c>depositEnabled</c>] Whether deposits are enabled.</summary>
    [JsonPropertyName("depositEnabled")]
    public bool DepositEnabled { get; set; }

    /// <summary>[<c>minimumDeposit</c>] Smallest accepted deposit.</summary>
    [JsonPropertyName("minimumDeposit")]
    public decimal MinimumDeposit { get; set; }

    /// <summary>[<c>withdrawEnabled</c>] Whether withdrawals are enabled.</summary>
    [JsonPropertyName("withdrawEnabled")]
    public bool WithdrawEnabled { get; set; }

    /// <summary>[<c>minimumWithdrawal</c>] Smallest accepted withdrawal.</summary>
    [JsonPropertyName("minimumWithdrawal")]
    public decimal MinimumWithdrawal { get; set; }

    /// <summary>[<c>maximumWithdrawal</c>] Optional withdrawal ceiling.</summary>
    [JsonPropertyName("maximumWithdrawal")]
    public decimal? MaximumWithdrawal { get; set; }

    /// <summary>[<c>withdrawalFee</c>] Withdrawal charge in asset units.</summary>
    [JsonPropertyName("withdrawalFee")]
    public decimal WithdrawalFee { get; set; }

    /// <summary>[<c>nativeDecimals</c>] On-chain decimal scale.</summary>
    [JsonPropertyName("nativeDecimals")]
    public int? NativeDecimals { get; set; }
}
