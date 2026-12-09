using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record CategoryDiffResult
{
    /// <summary>
    /// Whether the category was compared successfully. compared means the result is complete; error means the category could not be read.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusCategoryDiffResult? Status { get; init; }

    /// <summary>
    /// The number of items that are identical on both domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InSync")]
    public int? InSync { get; init; }

    /// <summary>
    /// The number of items that exist only on the source domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceOnly")]
    public int? SourceOnly { get; init; }

    /// <summary>
    /// The number of items that exist only on the target domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetOnly")]
    public int? TargetOnly { get; init; }

    /// <summary>
    /// The number of items that exist on both domains but differ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Diverged")]
    public int? Diverged { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Items")]
    public DiffItems? Items { get; init; }

    /// <summary>
    /// Whether Items omits some differences because the category contained more than the response can carry. The counts remain complete when this is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Truncated")]
    public bool? Truncated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
