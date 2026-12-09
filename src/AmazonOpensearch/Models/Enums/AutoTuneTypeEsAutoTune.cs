using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies Auto-Tune type. Valid value is SCHEDULED_ACTION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoTuneTypeEsAutoTune>))]
public sealed class AutoTuneTypeEsAutoTune : OpenStringEnum<AutoTuneTypeEsAutoTune>
{
    private AutoTuneTypeEsAutoTune(string value) : base(value)
    {
    }

    public static readonly AutoTuneTypeEsAutoTune ScheduledAction = new("SCHEDULED_ACTION");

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
