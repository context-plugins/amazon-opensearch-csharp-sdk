using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The desired state of the natural language query generation feature. Valid values are ENABLED and DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesiredState>))]
public sealed class DesiredState : OpenStringEnum<DesiredState>
{
    private DesiredState(string value) : base(value)
    {
    }

    public static readonly DesiredState Enabled = new("ENABLED");

    public static readonly DesiredState Disabled = new("DISABLED");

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
