using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The connection mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionMode>))]
public sealed class ConnectionMode : OpenStringEnum<ConnectionMode>
{
    private ConnectionMode(string value) : base(value)
    {
    }

    public static readonly ConnectionMode Direct = new("DIRECT");

    public static readonly ConnectionMode VpcEndpoint = new("VPC_ENDPOINT");

    public TResult Match<TResult>(Func<TResult> onDirect,
        Func<TResult> onVpcEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Direct => onDirect(),
            _ when this == VpcEndpoint => onVpcEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirect, Action onVpcEndpoint, Action<string> otherwise)
    {
        if (this == Direct) onDirect();
        else if (this == VpcEndpoint) onVpcEndpoint();
        else otherwise(Value);
    }
}
