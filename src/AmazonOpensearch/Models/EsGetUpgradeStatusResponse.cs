using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsGetUpgradeStatusResponse
{
    /// <summary>
    /// Represents one of 3 steps that an Upgrade or Upgrade Eligibility Check does through: PreUpgradeCheck Snapshot Upgrade
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeStep")]
    public UpgradeStep? UpgradeStep { get; init; }

    /// <summary>
    /// One of 4 statuses that a step can go through returned as part of the GetUpgradeStatusResponse object. The status can take one of the following values: In Progress Succeeded Succeeded with Issues Failed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepStatus")]
    public StepStatus? StepStatus { get; init; }

    /// <summary>
    /// A string that describes the update briefly
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeName")]
    public string? UpgradeName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
