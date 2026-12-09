using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies the rollback state while disabling Auto-Tune for the domain. Valid values are NO_ROLLBACK, DEFAULT_ROLLBACK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RollbackOnDisableEsAutoTuneOptions>))]
public sealed class RollbackOnDisableEsAutoTuneOptions : OpenStringEnum<RollbackOnDisableEsAutoTuneOptions>
{
    private RollbackOnDisableEsAutoTuneOptions(string value) : base(value)
    {
    }

    public static readonly RollbackOnDisableEsAutoTuneOptions NoRollback = new("NO_ROLLBACK");

    public static readonly RollbackOnDisableEsAutoTuneOptions DefaultRollback = new("DEFAULT_ROLLBACK");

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
