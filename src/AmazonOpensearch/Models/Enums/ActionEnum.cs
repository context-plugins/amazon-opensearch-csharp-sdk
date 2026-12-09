using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The action that the service takes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum AutomaticCutoverToPrimaryCluster = new("AutomaticCutoverToPrimaryCluster");

    public static readonly ActionEnum DeletePrimaryCluster = new("DeletePrimaryCluster");

    public TResult Match<TResult>(Func<TResult> onAutomaticCutoverToPrimaryCluster,
        Func<TResult> onDeletePrimaryCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AutomaticCutoverToPrimaryCluster => onAutomaticCutoverToPrimaryCluster(),
            _ when this == DeletePrimaryCluster => onDeletePrimaryCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomaticCutoverToPrimaryCluster,
        Action onDeletePrimaryCluster,
        Action<string> otherwise)
    {
        if (this == AutomaticCutoverToPrimaryCluster) onAutomaticCutoverToPrimaryCluster();
        else if (this == DeletePrimaryCluster) onDeletePrimaryCluster();
        else otherwise(Value);
    }
}
