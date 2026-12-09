using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specify the TLS security policy that needs to be applied to the HTTPS endpoint of Elasticsearch domain. It can be one of the following values: Policy-Min-TLS-1-0-2019-07: TLS security policy that supports TLS version 1.0 to TLS version 1.2 Policy-Min-TLS-1-2-2019-07: TLS security policy that supports only TLS version 1.2 Policy-Min-TLS-1-2-PFS-2023-10: TLS security policy that supports TLS version 1.2 to TLS version 1.3 with perfect forward secrecy cipher suites Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08: TLS security policy that supports TLS version 1.3 with FIPS
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TlsSecurityPolicyEsDomainEndpointOptions>))]
public sealed class TlsSecurityPolicyEsDomainEndpointOptions : OpenStringEnum<TlsSecurityPolicyEsDomainEndpointOptions>
{
    private TlsSecurityPolicyEsDomainEndpointOptions(string value) : base(value)
    {
    }

    public static readonly TlsSecurityPolicyEsDomainEndpointOptions PolicyMinTls10201907 = new(
        "Policy-Min-TLS-1-0-2019-07");

    public static readonly TlsSecurityPolicyEsDomainEndpointOptions PolicyMinTls12201907 = new(
        "Policy-Min-TLS-1-2-2019-07");

    public static readonly TlsSecurityPolicyEsDomainEndpointOptions PolicyMinTls12Pfs202310 = new(
        "Policy-Min-TLS-1-2-PFS-2023-10");

    public static readonly TlsSecurityPolicyEsDomainEndpointOptions PolicyMinTls12Rfc9151Fips202408 = new(
        "Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08");

    public TResult Match<TResult>(Func<TResult> onPolicyMinTls10201907,
        Func<TResult> onPolicyMinTls12201907,
        Func<TResult> onPolicyMinTls12Pfs202310,
        Func<TResult> onPolicyMinTls12Rfc9151Fips202408,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PolicyMinTls10201907 => onPolicyMinTls10201907(),
            _ when this == PolicyMinTls12201907 => onPolicyMinTls12201907(),
            _ when this == PolicyMinTls12Pfs202310 => onPolicyMinTls12Pfs202310(),
            _ when this == PolicyMinTls12Rfc9151Fips202408 => onPolicyMinTls12Rfc9151Fips202408(),
            _ => otherwise(Value)
        };

    public void Match(Action onPolicyMinTls10201907,
        Action onPolicyMinTls12201907,
        Action onPolicyMinTls12Pfs202310,
        Action onPolicyMinTls12Rfc9151Fips202408,
        Action<string> otherwise)
    {
        if (this == PolicyMinTls10201907) onPolicyMinTls10201907();
        else if (this == PolicyMinTls12201907) onPolicyMinTls12201907();
        else if (this == PolicyMinTls12Pfs202310) onPolicyMinTls12Pfs202310();
        else if (this == PolicyMinTls12Rfc9151Fips202408) onPolicyMinTls12Rfc9151Fips202408();
        else otherwise(Value);
    }
}
