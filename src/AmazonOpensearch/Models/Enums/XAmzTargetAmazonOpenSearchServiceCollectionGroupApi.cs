using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceCollectionGroupApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceCollectionGroupApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceCollectionGroupApi>
{
    private XAmzTargetAmazonOpenSearchServiceCollectionGroupApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceCollectionGroupApi OpenSearchServerlessBatchGetCollectionGroup = new(
        "OpenSearchServerless.BatchGetCollectionGroup");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessBatchGetCollectionGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OpenSearchServerlessBatchGetCollectionGroup => onOpenSearchServerlessBatchGetCollectionGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessBatchGetCollectionGroup, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessBatchGetCollectionGroup) onOpenSearchServerlessBatchGetCollectionGroup();
        else otherwise(Value);
    }
}
