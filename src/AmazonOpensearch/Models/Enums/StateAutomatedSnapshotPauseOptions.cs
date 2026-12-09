using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current state of the automated snapshot pause. Valid values are Active, Completed, Scheduled, and Disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAutomatedSnapshotPauseOptions>))]
public sealed class StateAutomatedSnapshotPauseOptions : OpenStringEnum<StateAutomatedSnapshotPauseOptions>
{
    private StateAutomatedSnapshotPauseOptions(string value) : base(value)
    {
    }

    public static readonly StateAutomatedSnapshotPauseOptions Active = new("Active");

    public static readonly StateAutomatedSnapshotPauseOptions Completed = new("Completed");

    public static readonly StateAutomatedSnapshotPauseOptions Scheduled = new("Scheduled");

    public static readonly StateAutomatedSnapshotPauseOptions Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCompleted,
        Func<TResult> onScheduled,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Completed => onCompleted(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCompleted,
        Action onScheduled,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Completed) onCompleted();
        else if (this == Scheduled) onScheduled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
