using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DeploymentStrategyOverrideOptions
{
    /// <summary>
    /// The deployment strategy to use for this operation. The only valid value is ClonedBlueGreen, which creates a cloned cluster on the target version next to the primary cluster so that you can validate it and shift traffic to it before you cut over.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("DeploymentStrategy")]
    public string DeploymentStrategy { get; private init; } = "ClonedBlueGreen";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClonedBlueGreenOptions")]
    public ClonedBlueGreenOptions? ClonedBlueGreenOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
