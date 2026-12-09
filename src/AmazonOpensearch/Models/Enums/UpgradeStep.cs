using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Represents one of 3 steps that an Upgrade or Upgrade Eligibility Check does through: PreUpgradeCheck Snapshot Upgrade
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpgradeStep>))]
public sealed class UpgradeStep : OpenStringEnum<UpgradeStep>
{
    private UpgradeStep(string value) : base(value)
    {
    }

    public static readonly UpgradeStep PreUpgradeCheck = new("PRE_UPGRADE_CHECK");

    public static readonly UpgradeStep Snapshot = new("SNAPSHOT");

    public static readonly UpgradeStep Upgrade = new("UPGRADE");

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
