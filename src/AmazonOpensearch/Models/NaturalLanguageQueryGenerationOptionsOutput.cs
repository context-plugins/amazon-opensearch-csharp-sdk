using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record NaturalLanguageQueryGenerationOptionsOutput
{
    /// <summary>
    /// The desired state of the natural language query generation feature. Valid values are ENABLED and DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredState")]
    public DesiredState? DesiredState { get; init; }

    /// <summary>
    /// The current state of the natural language query generation feature, indicating completion, in progress, or failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentState")]
    public CurrentState? CurrentState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
