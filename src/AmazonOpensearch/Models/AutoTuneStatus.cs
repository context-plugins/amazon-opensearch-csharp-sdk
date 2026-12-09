using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record AutoTuneStatus
{
    /// <summary>
    /// Date and time when Auto-Tune was enabled for the domain.
    /// </summary>
    [JsonPropertyName("CreationDate")]
    public required DateTimeOffset CreationDate { get; init; }

    /// <summary>
    /// Date and time when the Auto-Tune options were last updated for the domain.
    /// </summary>
    [JsonPropertyName("UpdateDate")]
    public required DateTimeOffset UpdateDate { get; init; }

    /// <summary>
    /// The latest version of the Auto-Tune options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateVersion")]
    public int? UpdateVersion { get; init; }

    /// <summary>
    /// The current state of Auto-Tune on the domain.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateAutoTuneStatus State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Any errors that occurred while enabling or disabling Auto-Tune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Indicates whether the domain is being deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingDeletion")]
    public bool? PendingDeletion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
