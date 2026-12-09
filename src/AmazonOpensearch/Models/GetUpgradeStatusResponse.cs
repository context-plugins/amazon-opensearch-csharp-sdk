using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record GetUpgradeStatusResponse
{
    /// <summary>
    /// One of three steps that an upgrade or upgrade eligibility check goes through.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeStep")]
    public UpgradeStepGetUpgradeStatusResponse? UpgradeStep { get; init; }

    /// <summary>
    /// The status of the current step that an upgrade is on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepStatus")]
    public StepStatusGetUpgradeStatusResponse? StepStatus { get; init; }

    /// <summary>
    /// A string that describes the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeName")]
    public string? UpgradeName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
