using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi>
{
    private XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi OpenSearchServerlessBatchGetLifecyclePolicy = new(
        "OpenSearchServerless.BatchGetLifecyclePolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessBatchGetLifecyclePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OpenSearchServerlessBatchGetLifecyclePolicy => onOpenSearchServerlessBatchGetLifecyclePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessBatchGetLifecyclePolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessBatchGetLifecyclePolicy) onOpenSearchServerlessBatchGetLifecyclePolicy();
        else otherwise(Value);
    }
}
