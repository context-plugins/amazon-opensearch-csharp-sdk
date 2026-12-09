using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record ListPipelineBlueprintsResponse
{
    /// <summary>
    /// A list of available blueprints for Data Prepper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Blueprints")]
    public IReadOnlyList<PipelineBlueprintSummary>? Blueprints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListPipelineBlueprintsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Blueprints.ValueEquals(other.Blueprints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Blueprints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
