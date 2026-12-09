using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetVpcEndpoint>))]
public sealed class XAmzTargetBatchGetVpcEndpoint : OpenStringEnum<XAmzTargetBatchGetVpcEndpoint>
{
    private XAmzTargetBatchGetVpcEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetVpcEndpoint OpenSearchServerlessBatchGetVpcEndpoint = new(
        "OpenSearchServerless.BatchGetVpcEndpoint");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessBatchGetVpcEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessBatchGetVpcEndpoint => onOpenSearchServerlessBatchGetVpcEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessBatchGetVpcEndpoint, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessBatchGetVpcEndpoint) onOpenSearchServerlessBatchGetVpcEndpoint();
        else otherwise(Value);
    }
}
