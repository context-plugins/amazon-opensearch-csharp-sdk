using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current state of the natural language query generation feature, indicating completion, in progress, or failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentState>))]
public sealed class CurrentState : OpenStringEnum<CurrentState>
{
    private CurrentState(string value) : base(value)
    {
    }

    public static readonly CurrentState NotEnabled = new("NOT_ENABLED");

    public static readonly CurrentState EnableComplete = new("ENABLE_COMPLETE");

    public static readonly CurrentState EnableInProgress = new("ENABLE_IN_PROGRESS");

    public static readonly CurrentState EnableFailed = new("ENABLE_FAILED");

    public static readonly CurrentState DisableComplete = new("DISABLE_COMPLETE");

    public static readonly CurrentState DisableInProgress = new("DISABLE_IN_PROGRESS");

    public static readonly CurrentState DisableFailed = new("DISABLE_FAILED");

    public TResult Match<TResult>(Func<TResult> onNotEnabled,
        Func<TResult> onEnableComplete,
        Func<TResult> onEnableInProgress,
        Func<TResult> onEnableFailed,
        Func<TResult> onDisableComplete,
        Func<TResult> onDisableInProgress,
        Func<TResult> onDisableFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotEnabled => onNotEnabled(),
            _ when this == EnableComplete => onEnableComplete(),
            _ when this == EnableInProgress => onEnableInProgress(),
            _ when this == EnableFailed => onEnableFailed(),
            _ when this == DisableComplete => onDisableComplete(),
            _ when this == DisableInProgress => onDisableInProgress(),
            _ when this == DisableFailed => onDisableFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotEnabled,
        Action onEnableComplete,
        Action onEnableInProgress,
        Action onEnableFailed,
        Action onDisableComplete,
        Action onDisableInProgress,
        Action onDisableFailed,
        Action<string> otherwise)
    {
        if (this == NotEnabled) onNotEnabled();
        else if (this == EnableComplete) onEnableComplete();
        else if (this == EnableInProgress) onEnableInProgress();
        else if (this == EnableFailed) onEnableFailed();
        else if (this == DisableComplete) onDisableComplete();
        else if (this == DisableInProgress) onDisableInProgress();
        else if (this == DisableFailed) onDisableFailed();
        else otherwise(Value);
    }
}
