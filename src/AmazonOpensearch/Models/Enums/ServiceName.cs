using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The name of the service for which a VPC endpoint was created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceName>))]
public sealed class ServiceName : OpenStringEnum<ServiceName>
{
    private ServiceName(string value) : base(value)
    {
    }

    public static readonly ServiceName OpensearchServerless = new("OPENSEARCH_SERVERLESS");

    public TResult Match<TResult>(Func<TResult> onOpensearchServerless, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpensearchServerless => onOpensearchServerless(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpensearchServerless, Action<string> otherwise)
    {
        if (this == OpensearchServerless) onOpensearchServerless();
        else otherwise(Value);
    }
}
