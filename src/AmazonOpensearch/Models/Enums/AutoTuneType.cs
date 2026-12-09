using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of Auto-Tune action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoTuneType>))]
public sealed class AutoTuneType : OpenStringEnum<AutoTuneType>
{
    private AutoTuneType(string value) : base(value)
    {
    }

    public static readonly AutoTuneType ScheduledAction = new("SCHEDULED_ACTION");

    public TResult Match<TResult>(Func<TResult> onScheduledAction, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ScheduledAction => onScheduledAction(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduledAction, Action<string> otherwise)
    {
        if (this == ScheduledAction) onScheduledAction();
        else otherwise(Value);
    }
}
