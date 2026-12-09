using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record InsightTimeRange
{
    /// <summary>
    /// The start of the time range, in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("From")]
    public required int From { get; init; }

    /// <summary>
    /// The end of the time range, in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("To")]
    public required int To { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
