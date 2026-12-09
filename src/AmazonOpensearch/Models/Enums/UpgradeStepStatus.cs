using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of a particular step during an upgrade. The status can take one of the following values: In Progress Succeeded Succeeded with Issues Failed
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpgradeStepStatus>))]
public sealed class UpgradeStepStatus : OpenStringEnum<UpgradeStepStatus>
{
    private UpgradeStepStatus(string value) : base(value)
    {
    }

    public static readonly UpgradeStepStatus InProgress = new("IN_PROGRESS");

    public static readonly UpgradeStepStatus Succeeded = new("SUCCEEDED");

    public static readonly UpgradeStepStatus SucceededWithIssues = new("SUCCEEDED_WITH_ISSUES");

    public static readonly UpgradeStepStatus Failed = new("FAILED");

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
