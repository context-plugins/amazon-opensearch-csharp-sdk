using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceTagsApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceTagsApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceTagsApi>
{
    private XAmzTargetAmazonOpenSearchServiceTagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceTagsApi OpenSearchServerlessListTagsForResource = new(
        "OpenSearchServerless.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListTagsForResource => onOpenSearchServerlessListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListTagsForResource, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListTagsForResource) onOpenSearchServerlessListTagsForResource();
        else otherwise(Value);
    }
}
