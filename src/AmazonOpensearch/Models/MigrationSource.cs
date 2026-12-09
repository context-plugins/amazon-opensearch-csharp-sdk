using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record MigrationSource
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the data source to migrate saved objects from.
    /// </summary>
    [JsonPropertyName("datasourceArn")]
    public required string DatasourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
