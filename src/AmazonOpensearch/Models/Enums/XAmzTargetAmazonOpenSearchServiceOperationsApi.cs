using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceOperationsApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceOperationsApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceOperationsApi>
{
    private XAmzTargetAmazonOpenSearchServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceOperationsApi OpenSearchServerlessBatchGetEffectiveLifecyclePolicy = new(
        "OpenSearchServerless.BatchGetEffectiveLifecyclePolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessBatchGetEffectiveLifecyclePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OpenSearchServerlessBatchGetEffectiveLifecyclePolicy => onOpenSearchServerlessBatchGetEffectiveLifecyclePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessBatchGetEffectiveLifecyclePolicy, Action<string> otherwise)
    {
        if (this ==
            OpenSearchServerlessBatchGetEffectiveLifecyclePolicy) onOpenSearchServerlessBatchGetEffectiveLifecyclePolicy();
        else otherwise(Value);
    }
}
