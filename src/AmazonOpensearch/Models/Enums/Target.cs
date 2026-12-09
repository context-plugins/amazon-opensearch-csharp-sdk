using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The cluster that the domain is cutting over to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Target>))]
public sealed class Target : OpenStringEnum<Target>
{
    private Target(string value) : base(value)
    {
    }

    public static readonly Target ClonedCluster = new("ClonedCluster");

    public static readonly Target PrimaryCluster = new("PrimaryCluster");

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
