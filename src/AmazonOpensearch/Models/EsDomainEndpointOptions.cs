using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsDomainEndpointOptions
{
    /// <summary>
    /// Specify if only HTTPS endpoint should be enabled for the Elasticsearch domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnforceHTTPS")]
    public bool? EnforceHttps { get; init; }

    /// <summary>
    /// Specify the TLS security policy that needs to be applied to the HTTPS endpoint of Elasticsearch domain. It can be one of the following values: Policy-Min-TLS-1-0-2019-07: TLS security policy that supports TLS version 1.0 to TLS version 1.2 Policy-Min-TLS-1-2-2019-07: TLS security policy that supports only TLS version 1.2 Policy-Min-TLS-1-2-PFS-2023-10: TLS security policy that supports TLS version 1.2 to TLS version 1.3 with perfect forward secrecy cipher suites Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08: TLS security policy that supports TLS version 1.3 with FIPS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TLSSecurityPolicy")]
    public TlsSecurityPolicyEsDomainEndpointOptions? TlsSecurityPolicy { get; init; }

    /// <summary>
    /// Specify if custom endpoint should be enabled for the Elasticsearch domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEndpointEnabled")]
    public bool? CustomEndpointEnabled { get; init; }

    /// <summary>
    /// Specify the fully qualified domain for your custom endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEndpoint")]
    public string? CustomEndpoint { get; init; }

    /// <summary>
    /// Specify ACM certificate ARN for your custom endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEndpointCertificateArn")]
    public string? CustomEndpointCertificateArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
