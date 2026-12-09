using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsDomainAuthorizeVpcEndpointAccess201511Request
{
    /// <summary>
    /// The account ID to grant access to.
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
