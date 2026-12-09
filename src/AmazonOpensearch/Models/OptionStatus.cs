using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record OptionStatus
{
    /// <summary>
    /// The timestamp when the entity was created.
    /// </summary>
    [JsonPropertyName("CreationDate")]
    public required DateTimeOffset CreationDate { get; init; }

    /// <summary>
    /// The timestamp of the last time the entity was updated.
    /// </summary>
    [JsonPropertyName("UpdateDate")]
    public required DateTimeOffset UpdateDate { get; init; }

    /// <summary>
    /// The latest version of the entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateVersion")]
    public int? UpdateVersion { get; init; }

    /// <summary>
    /// The state of the entity.
    /// </summary>
    [JsonPropertyName("State")]
    public required State State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the entity is being deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingDeletion")]
    public bool? PendingDeletion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
