using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record RecurringCharge
{
    /// <summary>
    /// The monetary amount of the recurring charge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringChargeAmount")]
    public double? RecurringChargeAmount { get; init; }

    /// <summary>
    /// The frequency of the recurring charge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringChargeFrequency")]
    public string? RecurringChargeFrequency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
