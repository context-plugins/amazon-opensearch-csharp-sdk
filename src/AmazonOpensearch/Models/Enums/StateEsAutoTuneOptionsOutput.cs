using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies the AutoTuneState for the Elasticsearch domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateEsAutoTuneOptionsOutput>))]
public sealed class StateEsAutoTuneOptionsOutput : OpenStringEnum<StateEsAutoTuneOptionsOutput>
{
    private StateEsAutoTuneOptionsOutput(string value) : base(value)
    {
    }

    public static readonly StateEsAutoTuneOptionsOutput Enabled = new("ENABLED");

    public static readonly StateEsAutoTuneOptionsOutput Disabled = new("DISABLED");

    public static readonly StateEsAutoTuneOptionsOutput EnableInProgress = new("ENABLE_IN_PROGRESS");

    public static readonly StateEsAutoTuneOptionsOutput DisableInProgress = new("DISABLE_IN_PROGRESS");

    public static readonly StateEsAutoTuneOptionsOutput DisabledAndRollbackScheduled = new(
        "DISABLED_AND_ROLLBACK_SCHEDULED");

    public static readonly StateEsAutoTuneOptionsOutput DisabledAndRollbackInProgress = new(
        "DISABLED_AND_ROLLBACK_IN_PROGRESS");

    public static readonly StateEsAutoTuneOptionsOutput DisabledAndRollbackComplete = new(
        "DISABLED_AND_ROLLBACK_COMPLETE");

    public static readonly StateEsAutoTuneOptionsOutput DisabledAndRollbackError = new("DISABLED_AND_ROLLBACK_ERROR");

    public static readonly StateEsAutoTuneOptionsOutput Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onEnableInProgress,
        Func<TResult> onDisableInProgress,
        Func<TResult> onDisabledAndRollbackScheduled,
        Func<TResult> onDisabledAndRollbackInProgress,
        Func<TResult> onDisabledAndRollbackComplete,
        Func<TResult> onDisabledAndRollbackError,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == EnableInProgress => onEnableInProgress(),
            _ when this == DisableInProgress => onDisableInProgress(),
            _ when this == DisabledAndRollbackScheduled => onDisabledAndRollbackScheduled(),
            _ when this == DisabledAndRollbackInProgress => onDisabledAndRollbackInProgress(),
            _ when this == DisabledAndRollbackComplete => onDisabledAndRollbackComplete(),
            _ when this == DisabledAndRollbackError => onDisabledAndRollbackError(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onDisabled,
        Action onEnableInProgress,
        Action onDisableInProgress,
        Action onDisabledAndRollbackScheduled,
        Action onDisabledAndRollbackInProgress,
        Action onDisabledAndRollbackComplete,
        Action onDisabledAndRollbackError,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == EnableInProgress) onEnableInProgress();
        else if (this == DisableInProgress) onDisableInProgress();
        else if (this == DisabledAndRollbackScheduled) onDisabledAndRollbackScheduled();
        else if (this == DisabledAndRollbackInProgress) onDisabledAndRollbackInProgress();
        else if (this == DisabledAndRollbackComplete) onDisabledAndRollbackComplete();
        else if (this == DisabledAndRollbackError) onDisabledAndRollbackError();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
