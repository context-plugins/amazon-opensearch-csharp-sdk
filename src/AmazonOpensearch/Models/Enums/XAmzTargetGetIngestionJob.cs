using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetIngestionJob>))]
public sealed class XAmzTargetGetIngestionJob : OpenStringEnum<XAmzTargetGetIngestionJob>
{
    private XAmzTargetGetIngestionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetIngestionJob OpenSearchServerlessGetIngestionJob = new(
        "OpenSearchServerless.GetIngestionJob");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessGetIngestionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessGetIngestionJob => onOpenSearchServerlessGetIngestionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessGetIngestionJob, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessGetIngestionJob) onOpenSearchServerlessGetIngestionJob();
        else otherwise(Value);
    }
}
