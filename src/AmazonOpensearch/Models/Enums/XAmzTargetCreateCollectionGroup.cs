using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCollectionGroup>))]
public sealed class XAmzTargetCreateCollectionGroup : OpenStringEnum<XAmzTargetCreateCollectionGroup>
{
    private XAmzTargetCreateCollectionGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCollectionGroup OpenSearchServerlessCreateCollectionGroup = new(
        "OpenSearchServerless.CreateCollectionGroup");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateCollectionGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateCollectionGroup => onOpenSearchServerlessCreateCollectionGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateCollectionGroup, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateCollectionGroup) onOpenSearchServerlessCreateCollectionGroup();
        else otherwise(Value);
    }
}
