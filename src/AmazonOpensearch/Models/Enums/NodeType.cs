using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Defines the type of node, such as coordinating nodes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NodeType>))]
public sealed class NodeType : OpenStringEnum<NodeType>
{
    private NodeType(string value) : base(value)
    {
    }

    public static readonly NodeType Coordinator = new("coordinator");

    public TResult Match<TResult>(Func<TResult> onCoordinator, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Coordinator => onCoordinator(),
            _ => otherwise(Value)
        };

    public void Match(Action onCoordinator, Action<string> otherwise)
    {
        if (this == Coordinator) onCoordinator();
        else otherwise(Value);
    }
}
