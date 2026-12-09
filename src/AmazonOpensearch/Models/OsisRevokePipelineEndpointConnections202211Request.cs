using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OsisRevokePipelineEndpointConnections202211Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline from which to revoke endpoint connections.
    /// </summary>
    [JsonPropertyName("PipelineArn")]
    public required string PipelineArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of endpoint IDs for which to revoke access to the pipeline.
    /// </summary>
    [JsonPropertyName("EndpointIds")]
    public required IReadOnlyList<string> EndpointIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OsisRevokePipelineEndpointConnections202211Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineArn.ValueEquals(other.PipelineArn)
            && EndpointIds.ValueEquals(other.EndpointIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineArn);
        hash.AddValue(EndpointIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
