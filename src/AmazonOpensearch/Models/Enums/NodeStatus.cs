using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Indicates if the node is active or in standby.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NodeStatus>))]
public sealed class NodeStatus : OpenStringEnum<NodeStatus>
{
    private NodeStatus(string value) : base(value)
    {
    }

    public static readonly NodeStatus Active = new("Active");

    public static readonly NodeStatus StandBy = new("StandBy");

    public static readonly NodeStatus NotAvailable = new("NotAvailable");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onStandBy,
        Func<TResult> onNotAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == StandBy => onStandBy(),
            _ when this == NotAvailable => onNotAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onStandBy, Action onNotAvailable, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == StandBy) onStandBy();
        else if (this == NotAvailable) onNotAvailable();
        else otherwise(Value);
    }
}
