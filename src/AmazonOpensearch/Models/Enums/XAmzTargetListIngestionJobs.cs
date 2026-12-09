using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIngestionJobs>))]
public sealed class XAmzTargetListIngestionJobs : OpenStringEnum<XAmzTargetListIngestionJobs>
{
    private XAmzTargetListIngestionJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIngestionJobs OpenSearchServerlessListIngestionJobs = new(
        "OpenSearchServerless.ListIngestionJobs");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListIngestionJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListIngestionJobs => onOpenSearchServerlessListIngestionJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListIngestionJobs, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListIngestionJobs) onOpenSearchServerlessListIngestionJobs();
        else otherwise(Value);
    }
}
