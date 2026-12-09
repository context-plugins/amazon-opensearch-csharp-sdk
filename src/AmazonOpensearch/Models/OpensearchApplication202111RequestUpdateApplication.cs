using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchApplication202111RequestUpdateApplication
{
    /// <summary>
    /// The data sources to associate with the OpenSearch application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSources")]
    public IReadOnlyList<DataSource>? DataSources { get; init; }

    /// <summary>
    /// The configuration settings to modify for the OpenSearch application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appConfigs")]
    public IReadOnlyList<AppConfig>? AppConfigs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamIdentityCenterOptions")]
    public IamIdentityCenterOptionsInput? IamIdentityCenterOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchApplication202111RequestUpdateApplication? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSources.ValueEquals(other.DataSources)
            && AppConfigs.ValueEquals(other.AppConfigs)
            && IamIdentityCenterOptions.ValueEquals(other.IamIdentityCenterOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSources);
        hash.AddValue(AppConfigs);
        hash.AddValue(IamIdentityCenterOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
