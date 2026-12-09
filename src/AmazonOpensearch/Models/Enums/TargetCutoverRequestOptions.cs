using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The cluster to cut over to. ClonedCluster makes the cloned cluster serve the domain. PrimaryCluster keeps the primary cluster and ends the upgrade.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetCutoverRequestOptions>))]
public sealed class TargetCutoverRequestOptions : OpenStringEnum<TargetCutoverRequestOptions>
{
    private TargetCutoverRequestOptions(string value) : base(value)
    {
    }

    public static readonly TargetCutoverRequestOptions ClonedCluster = new("ClonedCluster");

    public static readonly TargetCutoverRequestOptions PrimaryCluster = new("PrimaryCluster");

    public TResult Match<TResult>(Func<TResult> onClonedCluster,
        Func<TResult> onPrimaryCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClonedCluster => onClonedCluster(),
            _ when this == PrimaryCluster => onPrimaryCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onClonedCluster, Action onPrimaryCluster, Action<string> otherwise)
    {
        if (this == ClonedCluster) onClonedCluster();
        else if (this == PrimaryCluster) onPrimaryCluster();
        else otherwise(Value);
    }
}
