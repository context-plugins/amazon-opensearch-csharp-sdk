using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// One of three steps that an upgrade or upgrade eligibility check goes through.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpgradeStepGetUpgradeStatusResponse>))]
public sealed class UpgradeStepGetUpgradeStatusResponse : OpenStringEnum<UpgradeStepGetUpgradeStatusResponse>
{
    private UpgradeStepGetUpgradeStatusResponse(string value) : base(value)
    {
    }

    public static readonly UpgradeStepGetUpgradeStatusResponse PreUpgradeCheck = new("PRE_UPGRADE_CHECK");

    public static readonly UpgradeStepGetUpgradeStatusResponse Snapshot = new("SNAPSHOT");

    public static readonly UpgradeStepGetUpgradeStatusResponse Upgrade = new("UPGRADE");

    public TResult Match<TResult>(Func<TResult> onPreUpgradeCheck,
        Func<TResult> onSnapshot,
        Func<TResult> onUpgrade,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreUpgradeCheck => onPreUpgradeCheck(),
            _ when this == Snapshot => onSnapshot(),
            _ when this == Upgrade => onUpgrade(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreUpgradeCheck, Action onSnapshot, Action onUpgrade, Action<string> otherwise)
    {
        if (this == PreUpgradeCheck) onPreUpgradeCheck();
        else if (this == Snapshot) onSnapshot();
        else if (this == Upgrade) onUpgrade();
        else otherwise(Value);
    }
}
