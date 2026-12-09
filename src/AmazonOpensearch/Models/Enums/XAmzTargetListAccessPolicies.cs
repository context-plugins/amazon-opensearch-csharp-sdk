using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccessPolicies>))]
public sealed class XAmzTargetListAccessPolicies : OpenStringEnum<XAmzTargetListAccessPolicies>
{
    private XAmzTargetListAccessPolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccessPolicies OpenSearchServerlessListAccessPolicies = new(
        "OpenSearchServerless.ListAccessPolicies");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListAccessPolicies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListAccessPolicies => onOpenSearchServerlessListAccessPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListAccessPolicies, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListAccessPolicies) onOpenSearchServerlessListAccessPolicies();
        else otherwise(Value);
    }
}
