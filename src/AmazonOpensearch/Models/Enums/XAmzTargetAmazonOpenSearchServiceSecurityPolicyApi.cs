using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi>
{
    private XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi OpenSearchServerlessCreateSecurityPolicy = new(
        "OpenSearchServerless.CreateSecurityPolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateSecurityPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateSecurityPolicy => onOpenSearchServerlessCreateSecurityPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateSecurityPolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateSecurityPolicy) onOpenSearchServerlessCreateSecurityPolicy();
        else otherwise(Value);
    }
}
