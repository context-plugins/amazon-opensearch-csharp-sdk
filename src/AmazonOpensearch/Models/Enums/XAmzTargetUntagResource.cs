using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource OpenSearchServerlessUntagResource = new(
        "OpenSearchServerless.UntagResource");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUntagResource => onOpenSearchServerlessUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUntagResource, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUntagResource) onOpenSearchServerlessUntagResource();
        else otherwise(Value);
    }
}
