using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLifecyclePolicy>))]
public sealed class XAmzTargetUpdateLifecyclePolicy : OpenStringEnum<XAmzTargetUpdateLifecyclePolicy>
{
    private XAmzTargetUpdateLifecyclePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLifecyclePolicy OpenSearchServerlessUpdateLifecyclePolicy = new(
        "OpenSearchServerless.UpdateLifecyclePolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUpdateLifecyclePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUpdateLifecyclePolicy => onOpenSearchServerlessUpdateLifecyclePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUpdateLifecyclePolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUpdateLifecyclePolicy) onOpenSearchServerlessUpdateLifecyclePolicy();
        else otherwise(Value);
    }
}
