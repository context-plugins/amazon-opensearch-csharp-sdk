using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsOptionStatus
{
    /// <summary>
    /// Timestamp which tells the creation date for the entity.
    /// </summary>
    [JsonPropertyName("CreationDate")]
    public required DateTimeOffset CreationDate { get; init; }

    /// <summary>
    /// Timestamp which tells the last updated time for the entity.
    /// </summary>
    [JsonPropertyName("UpdateDate")]
    public required DateTimeOffset UpdateDate { get; init; }

    /// <summary>
    /// Specifies the latest version for the entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateVersion")]
    public int? UpdateVersion { get; init; }

    /// <summary>
    /// Provides the OptionState for the Elasticsearch domain.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateEsOptionStatus State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the Elasticsearch domain is being deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingDeletion")]
    public bool? PendingDeletion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
