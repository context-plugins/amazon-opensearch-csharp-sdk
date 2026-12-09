using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record GetDirectQueryDataSourceResponse
{
    /// <summary>
    /// A unique, user-defined label to identify the data source within your OpenSearch Service environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceName")]
    public string? DataSourceName { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceType")]
    public DirectQueryDataSourceType? DataSourceType { get; init; }

    /// <summary>
    /// A description that provides additional context and details about the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of Amazon Resource Names (ARNs) for the OpenSearch collections that are associated with the direct query data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenSearchArns")]
    public IReadOnlyList<string>? OpenSearchArns { get; init; }

    /// <summary>
    /// The IAM access policy document that defines the permissions for accessing the direct query data source. Returns the current policy configuration in JSON format, or null if no custom policy is configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceAccessPolicy")]
    public string? DataSourceAccessPolicy { get; init; }

    /// <summary>
    /// The unique, system-generated identifier that represents the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceArn")]
    public string? DataSourceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDirectQueryDataSourceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSourceName.ValueEquals(other.DataSourceName)
            && DataSourceType.ValueEquals(other.DataSourceType)
            && Description.ValueEquals(other.Description)
            && OpenSearchArns.ValueEquals(other.OpenSearchArns)
            && DataSourceAccessPolicy.ValueEquals(other.DataSourceAccessPolicy)
            && DataSourceArn.ValueEquals(other.DataSourceArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSourceName);
        hash.AddValue(DataSourceType);
        hash.AddValue(Description);
        hash.AddValue(OpenSearchArns);
        hash.AddValue(DataSourceAccessPolicy);
        hash.AddValue(DataSourceArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
