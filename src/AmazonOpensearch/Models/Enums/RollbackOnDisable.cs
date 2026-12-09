using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// When disabling Auto-Tune, specify NO_ROLLBACK to retain all prior Auto-Tune settings or DEFAULT_ROLLBACK to revert to the OpenSearch Service defaults. If you specify DEFAULT_ROLLBACK, you must include a MaintenanceSchedule in the request. Otherwise, OpenSearch Service is unable to perform the rollback.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RollbackOnDisable>))]
public sealed class RollbackOnDisable : OpenStringEnum<RollbackOnDisable>
{
    private RollbackOnDisable(string value) : base(value)
    {
    }

    public static readonly RollbackOnDisable NoRollback = new("NO_ROLLBACK");

    public static readonly RollbackOnDisable DefaultRollback = new("DEFAULT_ROLLBACK");

    public TResult Match<TResult>(Func<TResult> onNoRollback,
        Func<TResult> onDefaultRollback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoRollback => onNoRollback(),
            _ when this == DefaultRollback => onDefaultRollback(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoRollback, Action onDefaultRollback, Action<string> otherwise)
    {
        if (this == NoRollback) onNoRollback();
        else if (this == DefaultRollback) onDefaultRollback();
        else otherwise(Value);
    }
}
