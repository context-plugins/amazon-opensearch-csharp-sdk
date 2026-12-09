using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Indicates whether the domain has an elected master node. Available - The domain has an elected master node. UnAvailable - The master node hasn't yet been elected, and a quorum to elect a new master node hasn't been reached.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MasterNode>))]
public sealed class MasterNode : OpenStringEnum<MasterNode>
{
    private MasterNode(string value) : base(value)
    {
    }

    public static readonly MasterNode Available = new("Available");

    public static readonly MasterNode UnAvailable = new("UnAvailable");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onUnAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == UnAvailable => onUnAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onUnAvailable, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == UnAvailable) onUnAvailable();
        else otherwise(Value);
    }
}
