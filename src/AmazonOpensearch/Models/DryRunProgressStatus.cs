using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DryRunProgressStatus
{
    /// <summary>
    /// The unique identifier of the dry run.
    /// </summary>
    [JsonPropertyName("DryRunId")]
    public required string DryRunId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the dry run.
    /// </summary>
    [JsonPropertyName("DryRunStatus")]
    public required string DryRunStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the dry run was initiated.
    /// </summary>
    [JsonPropertyName("CreationDate")]
    public required string CreationDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the dry run was last updated.
    /// </summary>
    [JsonPropertyName("UpdateDate")]
    public required string UpdateDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The validation failures that occurred as a result of the dry run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationFailures")]
    public IReadOnlyList<ValidationFailure>? ValidationFailures { get; init; }

    /// <summary>
    /// The list of advisory warning codes that were accepted for the configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptedWarnings")]
    public IReadOnlyList<string>? AcceptedWarnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DryRunProgressStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DryRunId.ValueEquals(other.DryRunId)
            && DryRunStatus.ValueEquals(other.DryRunStatus)
            && CreationDate.ValueEquals(other.CreationDate)
            && UpdateDate.ValueEquals(other.UpdateDate)
            && ValidationFailures.ValueEquals(other.ValidationFailures)
            && AcceptedWarnings.ValueEquals(other.AcceptedWarnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DryRunId);
        hash.AddValue(DryRunStatus);
        hash.AddValue(CreationDate);
        hash.AddValue(UpdateDate);
        hash.AddValue(ValidationFailures);
        hash.AddValue(AcceptedWarnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
