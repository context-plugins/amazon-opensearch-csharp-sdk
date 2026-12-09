using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies the Auto-Tune desired state. Valid values are ENABLED, DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesiredStateEsAutoTuneOptions>))]
public sealed class DesiredStateEsAutoTuneOptions : OpenStringEnum<DesiredStateEsAutoTuneOptions>
{
    private DesiredStateEsAutoTuneOptions(string value) : base(value)
    {
    }

    public static readonly DesiredStateEsAutoTuneOptions Enabled = new("ENABLED");

    public static readonly DesiredStateEsAutoTuneOptions Disabled = new("DISABLED");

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
