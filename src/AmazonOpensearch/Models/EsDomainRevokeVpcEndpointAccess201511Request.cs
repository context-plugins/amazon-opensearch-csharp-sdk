using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsDomainRevokeVpcEndpointAccess201511Request
{
    /// <summary>
    /// The account ID to revoke access from.
    /// </summary>
    [JsonPropertyName("Account")]
    public required string Account
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
