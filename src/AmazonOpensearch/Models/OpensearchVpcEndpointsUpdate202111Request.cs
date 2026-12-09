using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchVpcEndpointsUpdate202111Request
{
    /// <summary>
    /// The unique identifier of the endpoint.
    /// </summary>
    [JsonPropertyName("VpcEndpointId")]
    public required string VpcEndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("VpcOptions")]
    public required VpcOptions VpcOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
