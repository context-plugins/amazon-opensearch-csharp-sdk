using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PrometheusDirectQueryDataSource
{
    /// <summary>
    /// The unique identifier of the IAM role that grants OpenSearch Service permission to access the specified data source.
    /// </summary>
    [JsonPropertyName("RoleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the Amazon Managed Prometheus Workspace that is associated with the specified data source.
    /// </summary>
    [JsonPropertyName("WorkspaceArn")]
    public required string WorkspaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
