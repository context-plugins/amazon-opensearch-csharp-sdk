using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPoliciesStats>))]
public sealed class XAmzTargetGetPoliciesStats : OpenStringEnum<XAmzTargetGetPoliciesStats>
{
    private XAmzTargetGetPoliciesStats(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPoliciesStats OpenSearchServerlessGetPoliciesStats = new(
        "OpenSearchServerless.GetPoliciesStats");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessGetPoliciesStats,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessGetPoliciesStats => onOpenSearchServerlessGetPoliciesStats(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessGetPoliciesStats, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessGetPoliciesStats) onOpenSearchServerlessGetPoliciesStats();
        else otherwise(Value);
    }
}
