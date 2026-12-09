using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceCollectionApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceCollectionApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceCollectionApi>
{
    private XAmzTargetAmazonOpenSearchServiceCollectionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceCollectionApi OpenSearchServerlessBatchGetCollection = new(
        "OpenSearchServerless.BatchGetCollection");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessBatchGetCollection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessBatchGetCollection => onOpenSearchServerlessBatchGetCollection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessBatchGetCollection, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessBatchGetCollection) onOpenSearchServerlessBatchGetCollection();
        else otherwise(Value);
    }
}
