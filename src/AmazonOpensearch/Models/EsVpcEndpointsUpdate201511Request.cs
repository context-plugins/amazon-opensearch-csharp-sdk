using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsVpcEndpointsUpdate201511Request
{
    /// <summary>
    /// Unique identifier of the VPC endpoint to be updated.
    /// </summary>
    [JsonPropertyName("VpcEndpointId")]
    public required string VpcEndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("VpcOptions")]
    public required EsVpcOptions VpcOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
