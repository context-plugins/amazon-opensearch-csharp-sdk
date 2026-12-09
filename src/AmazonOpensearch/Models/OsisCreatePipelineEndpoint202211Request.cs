using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OsisCreatePipelineEndpoint202211Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline to create the endpoint for.
    /// </summary>
    [JsonPropertyName("PipelineArn")]
    public required string PipelineArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("VpcOptions")]
    public required PipelineEndpointVpcOptions VpcOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
