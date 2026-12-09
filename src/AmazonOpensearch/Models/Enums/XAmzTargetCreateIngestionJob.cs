using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateIngestionJob>))]
public sealed class XAmzTargetCreateIngestionJob : OpenStringEnum<XAmzTargetCreateIngestionJob>
{
    private XAmzTargetCreateIngestionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateIngestionJob OpenSearchServerlessCreateIngestionJob = new(
        "OpenSearchServerless.CreateIngestionJob");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateIngestionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateIngestionJob => onOpenSearchServerlessCreateIngestionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateIngestionJob, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateIngestionJob) onOpenSearchServerlessCreateIngestionJob();
        else otherwise(Value);
    }
}
