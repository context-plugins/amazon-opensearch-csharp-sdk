using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Whether Auto-Tune is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesiredStateAutoTuneOptionsInput>))]
public sealed class DesiredStateAutoTuneOptionsInput : OpenStringEnum<DesiredStateAutoTuneOptionsInput>
{
    private DesiredStateAutoTuneOptionsInput(string value) : base(value)
    {
    }

    public static readonly DesiredStateAutoTuneOptionsInput Enabled = new("ENABLED");

    public static readonly DesiredStateAutoTuneOptionsInput Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
