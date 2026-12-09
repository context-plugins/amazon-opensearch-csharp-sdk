using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies the deployment strategy for the domain. Valid values are Default and CapacityOptimized.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentStrategy>))]
public sealed class DeploymentStrategy : OpenStringEnum<DeploymentStrategy>
{
    private DeploymentStrategy(string value) : base(value)
    {
    }

    public static readonly DeploymentStrategy Default = new("Default");

    public static readonly DeploymentStrategy CapacityOptimized = new("CapacityOptimized");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onCapacityOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == CapacityOptimized => onCapacityOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onCapacityOptimized, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == CapacityOptimized) onCapacityOptimized();
        else otherwise(Value);
    }
}
