using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLifecyclePolicy>))]
public sealed class XAmzTargetDeleteLifecyclePolicy : OpenStringEnum<XAmzTargetDeleteLifecyclePolicy>
{
    private XAmzTargetDeleteLifecyclePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLifecyclePolicy OpenSearchServerlessDeleteLifecyclePolicy = new(
        "OpenSearchServerless.DeleteLifecyclePolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessDeleteLifecyclePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessDeleteLifecyclePolicy => onOpenSearchServerlessDeleteLifecyclePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessDeleteLifecyclePolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessDeleteLifecyclePolicy) onOpenSearchServerlessDeleteLifecyclePolicy();
        else otherwise(Value);
    }
}
