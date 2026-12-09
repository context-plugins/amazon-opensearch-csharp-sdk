using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DataSource
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSourceArn")]
    public string? DataSourceArn { get; init; }

    /// <summary>
    /// Detailed description of a data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSourceDescription")]
    public string? DataSourceDescription { get; init; }

    /// <summary>
    /// The ARN of the IAM role to be used for cross account/region data source association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamRoleForDataSourceArn")]
    public string? IamRoleForDataSourceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
