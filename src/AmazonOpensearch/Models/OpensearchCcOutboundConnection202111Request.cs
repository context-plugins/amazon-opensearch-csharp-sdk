using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record OpensearchCcOutboundConnection202111Request
{
    [JsonPropertyName("LocalDomainInfo")]
    public required DomainInformationContainer LocalDomainInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("RemoteDomainInfo")]
    public required DomainInformationContainer RemoteDomainInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the connection.
    /// </summary>
    [JsonPropertyName("ConnectionAlias")]
    public required string ConnectionAlias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The connection mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionMode")]
    public ConnectionMode? ConnectionMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionProperties")]
    public ConnectionProperties? ConnectionProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
