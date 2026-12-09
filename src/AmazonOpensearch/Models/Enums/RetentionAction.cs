using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Ends the retention period now. Valid only after cutover completes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RetentionAction>))]
public sealed class RetentionAction : OpenStringEnum<RetentionAction>
{
    private RetentionAction(string value) : base(value)
    {
    }

    public static readonly RetentionAction RollbackToPrimaryCluster = new("RollbackToPrimaryCluster");

    public static readonly RetentionAction DeletePrimaryCluster = new("DeletePrimaryCluster");

    public TResult Match<TResult>(Func<TResult> onRollbackToPrimaryCluster,
        Func<TResult> onDeletePrimaryCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RollbackToPrimaryCluster => onRollbackToPrimaryCluster(),
            _ when this == DeletePrimaryCluster => onDeletePrimaryCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onRollbackToPrimaryCluster, Action onDeletePrimaryCluster, Action<string> otherwise)
    {
        if (this == RollbackToPrimaryCluster) onRollbackToPrimaryCluster();
        else if (this == DeletePrimaryCluster) onDeletePrimaryCluster();
        else otherwise(Value);
    }
}
