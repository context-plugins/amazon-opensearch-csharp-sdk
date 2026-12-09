using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCollectionGroup>))]
public sealed class XAmzTargetUpdateCollectionGroup : OpenStringEnum<XAmzTargetUpdateCollectionGroup>
{
    private XAmzTargetUpdateCollectionGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCollectionGroup OpenSearchServerlessUpdateCollectionGroup = new(
        "OpenSearchServerless.UpdateCollectionGroup");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUpdateCollectionGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUpdateCollectionGroup => onOpenSearchServerlessUpdateCollectionGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUpdateCollectionGroup, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUpdateCollectionGroup) onOpenSearchServerlessUpdateCollectionGroup();
        else otherwise(Value);
    }
}
