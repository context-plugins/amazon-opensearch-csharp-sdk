using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record InsightFeedbackEntity
{
    /// <summary>
    /// The type of the entity. Possible values are DomainName.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("Type")]
    public string Type { get; private init; } = "DomainName";

    /// <summary>
    /// The value of the entity, such as a domain name.
    /// </summary>
    [JsonPropertyName("Value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
