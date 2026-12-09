using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchDirectQueryDataSource202111Request
{
    /// <summary>
    /// A unique, user-defined label to identify the data source within your OpenSearch Service environment.
    /// </summary>
    [JsonPropertyName("DataSourceName")]
    public required string DataSourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("DataSourceType")]
    public required DirectQueryDataSourceType DataSourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional text field for providing additional context and details about the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// An optional list of Amazon Resource Names (ARNs) for the OpenSearch collections that are associated with the direct query data source. This field is required for CloudWatchLogs and SecurityLake datasource types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenSearchArns")]
    public IReadOnlyList<string>? OpenSearchArns { get; init; }

    /// <summary>
    /// An optional IAM access policy document that defines the permissions for accessing the data source. The policy document must be in valid JSON format and follow IAM policy syntax.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceAccessPolicy")]
    public string? DataSourceAccessPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchDirectQueryDataSource202111Request? other)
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
            && TagList.ValueEquals(other.TagList)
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
        hash.AddValue(TagList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
