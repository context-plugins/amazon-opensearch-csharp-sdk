using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the current step that an upgrade is on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StepStatusGetUpgradeStatusResponse>))]
public sealed class StepStatusGetUpgradeStatusResponse : OpenStringEnum<StepStatusGetUpgradeStatusResponse>
{
    private StepStatusGetUpgradeStatusResponse(string value) : base(value)
    {
    }

    public static readonly StepStatusGetUpgradeStatusResponse InProgress = new("IN_PROGRESS");

    public static readonly StepStatusGetUpgradeStatusResponse Succeeded = new("SUCCEEDED");

    public static readonly StepStatusGetUpgradeStatusResponse SucceededWithIssues = new("SUCCEEDED_WITH_ISSUES");

    public static readonly StepStatusGetUpgradeStatusResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onSucceededWithIssues,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == SucceededWithIssues => onSucceededWithIssues(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSucceeded,
        Action onSucceededWithIssues,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == SucceededWithIssues) onSucceededWithIssues();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
