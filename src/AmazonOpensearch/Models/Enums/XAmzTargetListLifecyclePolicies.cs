using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLifecyclePolicies>))]
public sealed class XAmzTargetListLifecyclePolicies : OpenStringEnum<XAmzTargetListLifecyclePolicies>
{
    private XAmzTargetListLifecyclePolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLifecyclePolicies OpenSearchServerlessListLifecyclePolicies = new(
        "OpenSearchServerless.ListLifecyclePolicies");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListLifecyclePolicies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListLifecyclePolicies => onOpenSearchServerlessListLifecyclePolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListLifecyclePolicies, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListLifecyclePolicies) onOpenSearchServerlessListLifecyclePolicies();
        else otherwise(Value);
    }
}
