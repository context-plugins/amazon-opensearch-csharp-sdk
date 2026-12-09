using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the cutover.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCutoverOptions>))]
public sealed class StatusCutoverOptions : OpenStringEnum<StatusCutoverOptions>
{
    private StatusCutoverOptions(string value) : base(value)
    {
    }

    public static readonly StatusCutoverOptions InProgress = new("InProgress");

    public static readonly StatusCutoverOptions Completed = new("Completed");

    public static readonly StatusCutoverOptions Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
