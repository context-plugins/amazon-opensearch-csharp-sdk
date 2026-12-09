using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource OpenSearchServerlessTagResource = new(
        "OpenSearchServerless.TagResource");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessTagResource => onOpenSearchServerlessTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessTagResource, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessTagResource) onOpenSearchServerlessTagResource();
        else otherwise(Value);
    }
}
