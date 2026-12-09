using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record SoftwareUpdateOptions
{
    /// <summary>
    /// Whether automatic service software updates are enabled for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoSoftwareUpdateEnabled")]
    public bool? AutoSoftwareUpdateEnabled { get; init; }

    /// <summary>
    /// Whether the domain should use the latest service software version during a blue/green deployment. If enabled, the domain will automatically use the latest available service software when a blue/green deployment is triggered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseLatestServiceSoftwareForBlueGreen")]
    public bool? UseLatestServiceSoftwareForBlueGreen { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
