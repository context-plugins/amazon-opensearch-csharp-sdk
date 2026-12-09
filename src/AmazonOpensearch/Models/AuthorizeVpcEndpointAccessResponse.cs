using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record AuthorizeVpcEndpointAccessResponse
{
    [JsonPropertyName("AuthorizedPrincipal")]
    public required AuthorizedPrincipal AuthorizedPrincipal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
