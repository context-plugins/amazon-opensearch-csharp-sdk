using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceIngestionJobApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceIngestionJobApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceIngestionJobApi>
{
    private XAmzTargetAmazonOpenSearchServiceIngestionJobApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceIngestionJobApi OpenSearchServerlessCancelIngestionJob = new(
        "OpenSearchServerless.CancelIngestionJob");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCancelIngestionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCancelIngestionJob => onOpenSearchServerlessCancelIngestionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCancelIngestionJob, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCancelIngestionJob) onOpenSearchServerlessCancelIngestionJob();
        else otherwise(Value);
    }
}
