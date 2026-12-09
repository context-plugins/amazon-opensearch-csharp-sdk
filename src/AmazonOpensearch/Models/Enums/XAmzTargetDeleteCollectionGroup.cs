using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCollectionGroup>))]
public sealed class XAmzTargetDeleteCollectionGroup : OpenStringEnum<XAmzTargetDeleteCollectionGroup>
{
    private XAmzTargetDeleteCollectionGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCollectionGroup OpenSearchServerlessDeleteCollectionGroup = new(
        "OpenSearchServerless.DeleteCollectionGroup");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessDeleteCollectionGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessDeleteCollectionGroup => onOpenSearchServerlessDeleteCollectionGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessDeleteCollectionGroup, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessDeleteCollectionGroup) onOpenSearchServerlessDeleteCollectionGroup();
        else otherwise(Value);
    }
}
