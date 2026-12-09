using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CancelledChangeProperty
{
    /// <summary>
    /// The name of the property whose change was cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PropertyName")]
    public string? PropertyName { get; init; }

    /// <summary>
    /// The pending value of the property that was cancelled. This would have been the eventual value of the property if the chance had not been cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancelledValue")]
    public string? CancelledValue { get; init; }

    /// <summary>
    /// The current value of the property, after the change was cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveValue")]
    public string? ActiveValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
