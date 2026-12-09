using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specify the TLS security policy to apply to the HTTPS endpoint of the domain. The policy can be one of the following values: Policy-Min-TLS-1-0-2019-07: TLS security policy that supports TLS version 1.0 to TLS version 1.2 Policy-Min-TLS-1-2-2019-07: TLS security policy that supports only TLS version 1.2 Policy-Min-TLS-1-2-PFS-2023-10: TLS security policy that supports TLS version 1.2 to TLS version 1.3 with perfect forward secrecy cipher suites Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08: TLS security policy that supports TLS version 1.3 with FIPS Policy-Min-TLS-1-2-FIPS-PQ-2026-10: TLS security p
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TlsSecurityPolicyDomainEndpointOptions>))]
public sealed class TlsSecurityPolicyDomainEndpointOptions : OpenStringEnum<TlsSecurityPolicyDomainEndpointOptions>
{
    private TlsSecurityPolicyDomainEndpointOptions(string value) : base(value)
    {
    }

    public static readonly TlsSecurityPolicyDomainEndpointOptions PolicyMinTls10201907 = new(
        "Policy-Min-TLS-1-0-2019-07");

    public static readonly TlsSecurityPolicyDomainEndpointOptions PolicyMinTls12201907 = new(
        "Policy-Min-TLS-1-2-2019-07");

    public static readonly TlsSecurityPolicyDomainEndpointOptions PolicyMinTls12Pfs202310 = new(
        "Policy-Min-TLS-1-2-PFS-2023-10");

    public static readonly TlsSecurityPolicyDomainEndpointOptions PolicyMinTls12Rfc9151Fips202408 = new(
        "Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08");

    public static readonly TlsSecurityPolicyDomainEndpointOptions PolicyMinTls12FipsPq202610 = new(
        "Policy-Min-TLS-1-2-FIPS-PQ-2026-10");

    public TResult Match<TResult>(Func<TResult> onPolicyMinTls10201907,
        Func<TResult> onPolicyMinTls12201907,
        Func<TResult> onPolicyMinTls12Pfs202310,
        Func<TResult> onPolicyMinTls12Rfc9151Fips202408,
        Func<TResult> onPolicyMinTls12FipsPq202610,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PolicyMinTls10201907 => onPolicyMinTls10201907(),
            _ when this == PolicyMinTls12201907 => onPolicyMinTls12201907(),
            _ when this == PolicyMinTls12Pfs202310 => onPolicyMinTls12Pfs202310(),
            _ when this == PolicyMinTls12Rfc9151Fips202408 => onPolicyMinTls12Rfc9151Fips202408(),
            _ when this == PolicyMinTls12FipsPq202610 => onPolicyMinTls12FipsPq202610(),
            _ => otherwise(Value)
        };

    public void Match(Action onPolicyMinTls10201907,
        Action onPolicyMinTls12201907,
        Action onPolicyMinTls12Pfs202310,
        Action onPolicyMinTls12Rfc9151Fips202408,
        Action onPolicyMinTls12FipsPq202610,
        Action<string> otherwise)
    {
        if (this == PolicyMinTls10201907) onPolicyMinTls10201907();
        else if (this == PolicyMinTls12201907) onPolicyMinTls12201907();
        else if (this == PolicyMinTls12Pfs202310) onPolicyMinTls12Pfs202310();
        else if (this == PolicyMinTls12Rfc9151Fips202408) onPolicyMinTls12Rfc9151Fips202408();
        else if (this == PolicyMinTls12FipsPq202610) onPolicyMinTls12FipsPq202610();
        else otherwise(Value);
    }
}
