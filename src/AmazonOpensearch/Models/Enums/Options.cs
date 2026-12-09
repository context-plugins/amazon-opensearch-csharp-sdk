using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The IP address options for the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Options>))]
public sealed class Options : OpenStringEnum<Options>
{
    private Options(string value) : base(value)
    {
    }

    public static readonly Options Ipv4 = new("ipv4");

    public static readonly Options Dualstack = new("dualstack");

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
