using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSecurityPolicies>))]
public sealed class XAmzTargetListSecurityPolicies : OpenStringEnum<XAmzTargetListSecurityPolicies>
{
    private XAmzTargetListSecurityPolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSecurityPolicies OpenSearchServerlessListSecurityPolicies = new(
        "OpenSearchServerless.ListSecurityPolicies");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListSecurityPolicies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListSecurityPolicies => onOpenSearchServerlessListSecurityPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListSecurityPolicies, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListSecurityPolicies) onOpenSearchServerlessListSecurityPolicies();
        else otherwise(Value);
    }
}
