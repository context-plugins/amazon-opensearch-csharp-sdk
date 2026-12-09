using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current health status of your cluster. Red - At least one primary shard is not allocated to any node. Yellow - All primary shards are allocated to nodes, but some replicas aren’t. Green - All primary shards and their replicas are allocated to nodes. NotAvailable - Unable to retrieve cluster health.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClusterHealth>))]
public sealed class ClusterHealth : OpenStringEnum<ClusterHealth>
{
    private ClusterHealth(string value) : base(value)
    {
    }

    public static readonly ClusterHealth Red = new("Red");

    public static readonly ClusterHealth Yellow = new("Yellow");

    public static readonly ClusterHealth Green = new("Green");

    public static readonly ClusterHealth NotAvailable = new("NotAvailable");

    public TResult Match<TResult>(Func<TResult> onRed,
        Func<TResult> onYellow,
        Func<TResult> onGreen,
        Func<TResult> onNotAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Red => onRed(),
            _ when this == Yellow => onYellow(),
            _ when this == Green => onGreen(),
            _ when this == NotAvailable => onNotAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onRed, Action onYellow, Action onGreen, Action onNotAvailable, Action<string> otherwise)
    {
        if (this == Red) onRed();
        else if (this == Yellow) onYellow();
        else if (this == Green) onGreen();
        else if (this == NotAvailable) onNotAvailable();
        else otherwise(Value);
    }
}
