using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsCcsOutboundConnection201511Request
{
    [JsonPropertyName("SourceDomainInfo")]
    public required DomainInformation SourceDomainInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DestinationDomainInfo")]
    public required DomainInformation DestinationDomainInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the connection alias that will be used by the customer for this connection.
    /// </summary>
    [JsonPropertyName("ConnectionAlias")]
    public required string ConnectionAlias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
