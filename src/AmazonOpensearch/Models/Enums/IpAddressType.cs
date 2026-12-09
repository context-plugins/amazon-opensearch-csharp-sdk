using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specify either dual stack or IPv4 as your IP address type. Dual stack allows you to share domain resources across IPv4 and IPv6 address types, and is the recommended option. If your IP address type is currently set to dual stack, you can't change it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressType>))]
public sealed class IpAddressType : OpenStringEnum<IpAddressType>
{
    private IpAddressType(string value) : base(value)
    {
    }

    public static readonly IpAddressType Ipv4 = new("ipv4");

    public static readonly IpAddressType Dualstack = new("dualstack");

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
