using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DeleteDataSourceResponse
{
    /// <summary>
    /// A message associated with deletion of the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
