using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Indicates whether the nodes is a data, master, or UltraWarm node.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NodeTypeDomainNodesStatus>))]
public sealed class NodeTypeDomainNodesStatus : OpenStringEnum<NodeTypeDomainNodesStatus>
{
    private NodeTypeDomainNodesStatus(string value) : base(value)
    {
    }

    public static readonly NodeTypeDomainNodesStatus Data = new("Data");

    public static readonly NodeTypeDomainNodesStatus Ultrawarm = new("Ultrawarm");

    public static readonly NodeTypeDomainNodesStatus Master = new("Master");

    public static readonly NodeTypeDomainNodesStatus Warm = new("Warm");

    public TResult Match<TResult>(Func<TResult> onData,
        Func<TResult> onUltrawarm,
        Func<TResult> onMaster,
        Func<TResult> onWarm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Data => onData(),
            _ when this == Ultrawarm => onUltrawarm(),
            _ when this == Master => onMaster(),
            _ when this == Warm => onWarm(),
            _ => otherwise(Value)
        };

    public void Match(Action onData, Action onUltrawarm, Action onMaster, Action onWarm, Action<string> otherwise)
    {
        if (this == Data) onData();
        else if (this == Ultrawarm) onUltrawarm();
        else if (this == Master) onMaster();
        else if (this == Warm) onWarm();
        else otherwise(Value);
    }
}
