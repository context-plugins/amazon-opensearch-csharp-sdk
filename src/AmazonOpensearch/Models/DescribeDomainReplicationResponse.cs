using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record DescribeDomainReplicationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the domain described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainArn")]
    public string? DomainArn { get; init; }

    /// <summary>
    /// The domain's role in the arrangement, either PRIMARY or SECONDARY. Absent when the domain is not replicating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Role")]
    public Role? Role { get; init; }

    /// <summary>
    /// The domains that this domain replicates with. Each entry carries the state of that one relationship. Empty when the domain is not replicating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Peers")]
    public IReadOnlyList<ReplicationPeer>? Peers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDomainReplicationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainArn.ValueEquals(other.DomainArn)
            && Role.ValueEquals(other.Role)
            && Peers.ValueEquals(other.Peers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainArn);
        hash.AddValue(Role);
        hash.AddValue(Peers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
