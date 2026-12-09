using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsSamlIdp
{
    /// <summary>
    /// The Metadata of the SAML application in xml format.
    /// </summary>
    [JsonPropertyName("MetadataContent")]
    public required string MetadataContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique Entity ID of the application in SAML Identity Provider.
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
