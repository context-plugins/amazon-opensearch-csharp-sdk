using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record DomainEndpointOptionsAmazonOpenSearchServiceEsApi
{
    /// <summary>
    /// True to require that all traffic to the domain arrive over HTTPS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnforceHTTPS")]
    public bool? EnforceHttps { get; init; }

    /// <summary>
    /// Specify the TLS security policy to apply to the HTTPS endpoint of the domain. The policy can be one of the following values: Policy-Min-TLS-1-0-2019-07: TLS security policy that supports TLS version 1.0 to TLS version 1.2 Policy-Min-TLS-1-2-2019-07: TLS security policy that supports only TLS version 1.2 Policy-Min-TLS-1-2-PFS-2023-10: TLS security policy that supports TLS version 1.2 to TLS version 1.3 with perfect forward secrecy cipher suites Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08: TLS security policy that supports TLS version 1.3 with FIPS Policy-Min-TLS-1-2-FIPS-PQ-2026-10: TLS security p
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TLSSecurityPolicy")]
    public TlsSecurityPolicyDomainEndpointOptions? TlsSecurityPolicy { get; init; }

    /// <summary>
    /// Whether to enable a custom endpoint for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEndpointEnabled")]
    public bool? CustomEndpointEnabled { get; init; }

    /// <summary>
    /// The fully qualified URL for the custom endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEndpoint")]
    public string? CustomEndpoint { get; init; }

    /// <summary>
    /// The ARN for your security certificate, managed in Amazon Web Services Certificate Manager (ACM).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEndpointCertificateArn")]
    public string? CustomEndpointCertificateArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
