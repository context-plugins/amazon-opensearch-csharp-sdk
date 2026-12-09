using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record WindowStartTime
{
    /// <summary>
    /// The start hour of the window in Coordinated Universal Time (UTC), using 24-hour time. For example, 17 refers to 5:00 P.M. UTC.
    /// </summary>
    [JsonPropertyName("Hours")]
    public required int Hours { get; init; }

    /// <summary>
    /// The start minute of the window, in UTC.
    /// </summary>
    [JsonPropertyName("Minutes")]
    public required int Minutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
