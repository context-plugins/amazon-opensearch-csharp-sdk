using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record SamlIdp
{
    /// <summary>
    /// The metadata of the SAML application, in XML format.
    /// </summary>
    [JsonPropertyName("MetadataContent")]
    public required string MetadataContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique entity ID of the application in the SAML identity provider.
    /// </summary>
    [JsonPropertyName("EntityId")]
    public required string EntityId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
