using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchDomainReplicationFailover202111Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the relationship's current primary. The request is rejected if this domain is no longer the peer of the domain you are calling.
    /// </summary>
    [JsonPropertyName("PeerDomainArn")]
    public required string PeerDomainArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Acknowledges that writes which had not yet replicated are lost. You must set this to true; the request is rejected otherwise.
    /// </summary>
    [JsonPropertyName("AllowDataLoss")]
    public required bool AllowDataLoss { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
