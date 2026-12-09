using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of IP addresses supported by the endpoint for the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressTypeAmazonOpenSearchServiceOpenSearchApi>))]
public sealed class IpAddressTypeAmazonOpenSearchServiceOpenSearchApi : OpenStringEnum<IpAddressTypeAmazonOpenSearchServiceOpenSearchApi>
{
    private IpAddressTypeAmazonOpenSearchServiceOpenSearchApi(string value) : base(value)
    {
    }

    public static readonly IpAddressTypeAmazonOpenSearchServiceOpenSearchApi Ipv4 = new("ipv4");

    public static readonly IpAddressTypeAmazonOpenSearchServiceOpenSearchApi Dualstack = new("dualstack");

    public TResult Match<TResult>(Func<TResult> onIpv4, Func<TResult> onDualstack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Dualstack => onDualstack(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onDualstack, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Dualstack) onDualstack();
        else otherwise(Value);
    }
}
