using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the configuration change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigChangeStatus>))]
public sealed class ConfigChangeStatus : OpenStringEnum<ConfigChangeStatus>
{
    private ConfigChangeStatus(string value) : base(value)
    {
    }

    public static readonly ConfigChangeStatus Pending = new("Pending");

    public static readonly ConfigChangeStatus Initializing = new("Initializing");

    public static readonly ConfigChangeStatus Validating = new("Validating");

    public static readonly ConfigChangeStatus ValidationFailed = new("ValidationFailed");

    public static readonly ConfigChangeStatus ApplyingChanges = new("ApplyingChanges");

    public static readonly ConfigChangeStatus Completed = new("Completed");

    public static readonly ConfigChangeStatus PendingUserInput = new("PendingUserInput");

    public static readonly ConfigChangeStatus Cancelled = new("Cancelled");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInitializing,
        Func<TResult> onValidating,
        Func<TResult> onValidationFailed,
        Func<TResult> onApplyingChanges,
        Func<TResult> onCompleted,
        Func<TResult> onPendingUserInput,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Initializing => onInitializing(),
            _ when this == Validating => onValidating(),
            _ when this == ValidationFailed => onValidationFailed(),
            _ when this == ApplyingChanges => onApplyingChanges(),
            _ when this == Completed => onCompleted(),
            _ when this == PendingUserInput => onPendingUserInput(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInitializing,
        Action onValidating,
        Action onValidationFailed,
        Action onApplyingChanges,
        Action onCompleted,
        Action onPendingUserInput,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Initializing) onInitializing();
        else if (this == Validating) onValidating();
        else if (this == ValidationFailed) onValidationFailed();
        else if (this == ApplyingChanges) onApplyingChanges();
        else if (this == Completed) onCompleted();
        else if (this == PendingUserInput) onPendingUserInput();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
