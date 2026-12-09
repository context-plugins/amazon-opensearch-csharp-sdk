using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record ExportOptions
{
    /// <summary>
    /// A list of saved object types to include in the migration. Valid values include dashboard, visualization, index-pattern, search, and query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("types")]
    public IReadOnlyList<string>? Types { get; init; }

    /// <summary>
    /// A list of specific saved objects to include in the migration, identified by type and ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objects")]
    public IReadOnlyList<SavedObjectIdentifier>? Objects { get; init; }

    /// <summary>
    /// Specifies whether to include all objects referenced by the exported objects, recursively.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeReferencesDeep")]
    public bool? IncludeReferencesDeep { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Types.ValueEquals(other.Types)
            && Objects.ValueEquals(other.Objects)
            && IncludeReferencesDeep.ValueEquals(other.IncludeReferencesDeep)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Types);
        hash.AddValue(Objects);
        hash.AddValue(IncludeReferencesDeep);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
