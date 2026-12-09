using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record CutoverOptions
{
    /// <summary>
    /// The cluster that the domain is cutting over to.
    /// </summary>
    [JsonPropertyName("Target")]
    public required Target Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the cutover.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusCutoverOptions Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
