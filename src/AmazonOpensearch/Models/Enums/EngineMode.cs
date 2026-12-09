using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The engine mode for the domain. The engine mode can't be changed after the domain is created. For valid values, see EngineMode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EngineMode>))]
public sealed class EngineMode : OpenStringEnum<EngineMode>
{
    private EngineMode(string value) : base(value)
    {
    }

    public static readonly EngineMode General = new("GENERAL");

    public static readonly EngineMode Optimized = new("OPTIMIZED");

    public TResult Match<TResult>(Func<TResult> onGeneral,
        Func<TResult> onOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == General => onGeneral(),
            _ when this == Optimized => onOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onGeneral, Action onOptimized, Action<string> otherwise)
    {
        if (this == General) onGeneral();
        else if (this == Optimized) onOptimized();
        else otherwise(Value);
    }
}
