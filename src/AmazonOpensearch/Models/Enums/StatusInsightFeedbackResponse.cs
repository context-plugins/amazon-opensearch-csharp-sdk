using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the feedback submission. Possible values are SUCCESS and ERROR.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInsightFeedbackResponse>))]
public sealed class StatusInsightFeedbackResponse : OpenStringEnum<StatusInsightFeedbackResponse>
{
    private StatusInsightFeedbackResponse(string value) : base(value)
    {
    }

    public static readonly StatusInsightFeedbackResponse Success = new("SUCCESS");

    public static readonly StatusInsightFeedbackResponse Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onError, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
