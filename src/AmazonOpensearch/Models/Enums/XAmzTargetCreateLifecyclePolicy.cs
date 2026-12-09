using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateLifecyclePolicy>))]
public sealed class XAmzTargetCreateLifecyclePolicy : OpenStringEnum<XAmzTargetCreateLifecyclePolicy>
{
    private XAmzTargetCreateLifecyclePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateLifecyclePolicy OpenSearchServerlessCreateLifecyclePolicy = new(
        "OpenSearchServerless.CreateLifecyclePolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateLifecyclePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateLifecyclePolicy => onOpenSearchServerlessCreateLifecyclePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateLifecyclePolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateLifecyclePolicy) onOpenSearchServerlessCreateLifecyclePolicy();
        else otherwise(Value);
    }
}
